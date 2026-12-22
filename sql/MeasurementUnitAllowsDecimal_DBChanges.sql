/*
    MesurementUnits.AllowsDecimal
    -----------------------------
    Per-unit switch that decides whether a quantity input may accept a
    fractional value. The UI (UomRules) reads this flag instead of a
    hard-coded unit-name whitelist.

    Seed: only Meter / Yards style units start with decimals enabled -
    exactly the behaviour the old hard-coded rule had. PCS stays whole by
    default but an admin can turn it on from the Measurement Units page.

    Idempotent: the column is added and seeded only when it is missing.
*/
SET XACT_ABORT ON;

BEGIN TRAN;

IF COL_LENGTH('dbo.MesurementUnits', 'AllowsDecimal') IS NULL
BEGIN
    ALTER TABLE dbo.MesurementUnits
        ADD AllowsDecimal BIT NOT NULL
            CONSTRAINT DF_MesurementUnits_AllowsDecimal DEFAULT (0);

    -- Dynamic SQL: the column was created in this same batch, so a direct
    -- reference would fail at compile time.
    EXEC(N'
        UPDATE dbo.MesurementUnits
           SET AllowsDecimal = 1
         WHERE UPPER(LTRIM(RTRIM(Name))) IN
               (''MTR'', ''METER'', ''METERS'', ''METRE'', ''METRES'',
                ''YDS'', ''YD'', ''YARD'', ''YARDS'');');

    PRINT 'MesurementUnits.AllowsDecimal added and seeded.';
END
ELSE
    PRINT 'MesurementUnits.AllowsDecimal already exists - nothing to do.';

COMMIT;

-- Review
EXEC(N'SELECT Id, Name, AllowsDecimal FROM dbo.MesurementUnits ORDER BY Id;');
