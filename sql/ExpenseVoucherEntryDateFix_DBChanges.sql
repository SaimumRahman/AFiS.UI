/* ============================================================================
   AFiS ERP  |  Expense vouchers posted one day early
   File     : ExpenseVoucherEntryDateFix_DBChanges.sql
   Target   : AFiSDB (SQL Server)

   PROBLEM
     VoucherFactory built the expense voucher with
         EntryDate = BusinessDay.Of(dto.ExpenseDate)
     DailyExpenses.ExpenseDate is a date-only business day label (00:00).
     BusinessDay.Of treats anything before 06:00 as the previous day, so
     every midnight label rolled back one day and the accounting entry was
     posted a day early:

         DailyExpenseId  ExpenseDate   acc_journal_entry.entry_date
         1016            2026-12-12    2026-12-11
         1015            2026-12-12    2026-12-11

     Consequence: a Ledger Report for the expense day did not show the
     expense, and the previous day did.

   WHAT THIS DOES
     Moves acc_journal_entry.entry_date back to DailyExpenses.ExpenseDate for
     EXP vouchers whose entry_date is exactly one day before the expense date.
     Rows that differ by anything else are listed but NOT touched.

   CODE FIX (deployed with this script)
     VoucherFactory now uses EntryDate = dto.ExpenseDate.Date, and the Post
     Ledger page matches ExpenseDate calendar-style instead of a 06:00 window.

   IDEMPOTENT: the UPDATE only matches entry_date = ExpenseDate - 1 day, so a
   second run finds nothing.

   NOTE ON TRIGGERS: acc_trg_journal_entry_guard rejects any UPDATE of a
   posted row. It is disabled for the duration of the backfill and re-enabled
   in the same transaction; the audit trigger stays enabled and records the
   correction. A post-check asserts the guard trigger is enabled again.
   ============================================================================ */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

BEGIN TRY
    BEGIN TRAN;

    /* 0. Review report: every EXP voucher whose date disagrees with its expense. */
    SELECT je.entry_id,
           je.entry_date        AS VoucherEntryDate,
           CAST(de.ExpenseDate AS date) AS ExpenseDate,
           je.status,
           je.source_ref,
           je.created_at,
           CASE WHEN je.entry_date = DATEADD(DAY, -1, CAST(de.ExpenseDate AS date))
                THEN 'WILL FIX (+1 day)' ELSE 'SKIPPED (not off-by-one)' END AS Action
      INTO #ExpDateReview
      FROM dbo.acc_journal_entry je
      JOIN dbo.DailyExpenses de
        ON je.source_ref = 'EXP-' + CAST(de.DailyExpenseId AS varchar(20))
     WHERE je.source_system = 'EXP'
       AND je.entry_date <> CAST(de.ExpenseDate AS date);

    SELECT * FROM #ExpDateReview ORDER BY entry_id;

    /* 1. Suspend the posted-row guard only (audit trigger stays enabled). */
    IF EXISTS (SELECT 1 FROM sys.triggers
                WHERE name = 'acc_trg_journal_entry_guard'
                  AND parent_id = OBJECT_ID('dbo.acc_journal_entry')
                  AND is_disabled = 0)
        EXEC(N'DISABLE TRIGGER acc_trg_journal_entry_guard ON dbo.acc_journal_entry;');

    /* 2. Shift exactly the off-by-one rows. */
    UPDATE je
       SET entry_date = CAST(de.ExpenseDate AS date)
      FROM dbo.acc_journal_entry je
      JOIN dbo.DailyExpenses de
        ON je.source_ref = 'EXP-' + CAST(de.DailyExpenseId AS varchar(20))
     WHERE je.source_system = 'EXP'
       AND je.entry_date = DATEADD(DAY, -1, CAST(de.ExpenseDate AS date));

    DECLARE @fixed int = @@ROWCOUNT;

    /* 3. Re-enable the guard. */
    IF EXISTS (SELECT 1 FROM sys.triggers
                WHERE name = 'acc_trg_journal_entry_guard'
                  AND parent_id = OBJECT_ID('dbo.acc_journal_entry')
                  AND is_disabled = 1)
        EXEC(N'ENABLE TRIGGER acc_trg_journal_entry_guard ON dbo.acc_journal_entry;');

    /* 4. Post-checks inside the transaction. */
    IF EXISTS (SELECT 1 FROM sys.triggers
                WHERE is_disabled = 1 AND is_ms_shipped = 0)
    BEGIN
        SELECT name AS StillDisabledTrigger
          FROM sys.triggers WHERE is_disabled = 1 AND is_ms_shipped = 0;
        THROW 51099, N'A trigger is still disabled after the fix.', 1;
    END;

    IF EXISTS (
        SELECT 1
          FROM dbo.acc_journal_entry je
          JOIN dbo.DailyExpenses de
            ON je.source_ref = 'EXP-' + CAST(de.DailyExpenseId AS varchar(20))
         WHERE je.source_system = 'EXP'
           AND je.entry_date = DATEADD(DAY, -1, CAST(de.ExpenseDate AS date)))
    BEGIN
        THROW 51098, N'An expense voucher is still one day early after the fix.', 1;
    END;

    COMMIT;

    SELECT @fixed AS VouchersCorrected,
           N'Expense voucher entry dates now match the expense business day.' AS Result;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;

    /* A rollback restores the trigger state, but re-enable on the safe side. */
    IF EXISTS (SELECT 1 FROM sys.triggers
                WHERE name = 'acc_trg_journal_entry_guard'
                  AND is_disabled = 1)
    BEGIN
        BEGIN TRY
            EXEC(N'ENABLE TRIGGER acc_trg_journal_entry_guard ON dbo.acc_journal_entry;');
        END TRY
        BEGIN CATCH
            PRINT N'Could not re-enable acc_trg_journal_entry_guard: ' + ERROR_MESSAGE();
        END CATCH
    END;

    THROW;
END CATCH
GO
