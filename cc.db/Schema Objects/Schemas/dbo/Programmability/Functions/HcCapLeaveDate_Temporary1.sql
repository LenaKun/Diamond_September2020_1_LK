CREATE FUNCTION [dbo].[HcCapLeaveDate_Temporary1]
(
	-- Add the parameters for the function here
	@clientId int,
	@checkPeriodStart datetime,
	@checkPeriodEnd datetime
	--@nursingStartDate datetime
)
--RETURNS decimal(19,4) 
RETURNS TABLE
as

RETURN
(

    WITH DateSeries AS (
        SELECT @checkPeriodStart AS StartDate
        UNION ALL
        SELECT DATEADD(DAY, 1, StartDate)
        FROM DateSeries
        WHERE StartDate < @checkPeriodEnd
    ),
    Caps AS (
        SELECT d.StartDate, hc.ClientId, hc.TemporaryTransitionalCareCap
        FROM DateSeries d
        OUTER APPLY (
            SELECT TOP 1 TemporaryTransitionalCareCap, ClientId
            FROM dbo.HcCapsTableWithoutCarryTemporary(d.StartDate, DATEADD(DAY, 1, d.StartDate))
            WHERE ClientId = @clientId
        ) hc
    )
    SELECT MAX(TemporaryTransitionalCareCap) AS MaxCap
    FROM Caps
)
