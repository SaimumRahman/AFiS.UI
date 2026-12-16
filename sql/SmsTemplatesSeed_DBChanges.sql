-- Seeds the six SMS templates from the October requirement mockup
-- ("October new Requirement Reports\SMS Settings.html", SMS Templates section).
-- Idempotent: inserts only TemplateCodes that do not exist yet; never overwrites
-- an existing template's text or enabled flag. Safe to run before/after deploy.
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

DECLARE @Now datetime = GETDATE();

DECLARE @PosSale nvarchar(max) = N'Dear Sir,
Thank you for purchasing from Asia Fashion, {BranchName}.
Inv: {InvoiceNo}.
Total {Bill}, Discount {discAmt}, Net Paid: {bKash-amt} {Cash-amt} {BankPOS-amt}.

Asia Fashion
Call - {BranchNumber}';

DECLARE @Booking nvarchar(max) = N'Dear Sir,
Your booking {BookingNo} is confirmed at Asia Fashion, {BranchName}.
Total: {Bill}, Advance: {AdvanceAmt}, Due: {DueAmt}.
Est. Delivery: {DeliveryDate}.

Asia Fashion
Call - {BranchNumber}';

DECLARE @Payment nvarchar(max) = N'Dear Sir,
We have received your payment of {PaidAmt} for {RefNo} at Asia Fashion, {BranchName}.
Current Due: {DueAmt}.

Asia Fashion
Call - {BranchNumber}';

DECLARE @TailorOrder nvarchar(max) = N'Dear Sir,
Your tailor order {OrderNo} is placed at Asia Fashion, {BranchName}.
Total: {Bill}, Advance: {AdvanceAmt}, Due: {DueAmt}.
Est. Delivery: {DeliveryDate}.

Asia Fashion
Call - {BranchNumber}';

DECLARE @TailorReady nvarchar(max) = N'Dear Sir,
Your tailor order {OrderNo} is ready for delivery at Asia Fashion, {BranchName}.
Please clear the due amount: {DueAmt} upon collection.

Asia Fashion
Call - {BranchNumber}';

DECLARE @TailorNotReady nvarchar(max) = N'Dear Sir,
We apologize, but your tailor order {OrderNo} at Asia Fashion, {BranchName} requires a little more time. 
Revised Delivery: {DeliveryDate}.

Asia Fashion
Call - {BranchNumber}';

BEGIN TRANSACTION;

INSERT dbo.SmsTemplates (TemplateCode, TemplateName, IsEnabled, TemplateText, DefaultText, AvailableTags, ModifiedDate)
SELECT v.TemplateCode, v.TemplateName, v.IsEnabled, v.TemplateText, v.TemplateText, v.AvailableTags, @Now
FROM (VALUES
    (N'PosSale',             N'POS Sale SMS',                                  1, @PosSale,
     N'{InvoiceNo},{BranchName},{Bill},{discAmt},{bKash-amt},{Cash-amt},{BankPOS-amt},{BranchNumber}'),
    (N'Booking',             N'Booking SMS',                                   1, @Booking,
     N'{BookingNo},{BranchName},{Bill},{AdvanceAmt},{DueAmt},{DeliveryDate},{BranchNumber}'),
    (N'PaymentNotification', N'Payment Notification SMS',                      1, @Payment,
     N'{RefNo},{BranchName},{PaidAmt},{DueAmt},{BranchNumber}'),
    (N'TailorOrder',         N'Tailor Order SMS',                              1, @TailorOrder,
     N'{OrderNo},{BranchName},{Bill},{AdvanceAmt},{DueAmt},{DeliveryDate},{BranchNumber}'),
    (N'TailorReady',         N'Tailor Product Ready SMS',                      1, @TailorReady,
     N'{OrderNo},{BranchName},{DueAmt},{BranchNumber}'),
    (N'TailorNotReady',      N'Tailor Product Not Ready SMS (Delay Notice)',  0, @TailorNotReady,
     N'{OrderNo},{BranchName},{DeliveryDate},{BranchNumber}')
) AS v (TemplateCode, TemplateName, IsEnabled, TemplateText, AvailableTags)
WHERE NOT EXISTS (SELECT 1 FROM dbo.SmsTemplates t WHERE t.TemplateCode = v.TemplateCode);

COMMIT TRANSACTION;

SELECT Id, TemplateCode, TemplateName, IsEnabled, LEN(TemplateText) AS TextLen, AvailableTags
FROM dbo.SmsTemplates ORDER BY Id;
GO
