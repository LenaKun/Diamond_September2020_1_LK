CREATE FUNCTION [dbo].[fnHcCapsTableRaw_Transitional]
(
	
	@checkPeriodStart date,
	@checkPeriodEnd date,
	@NursingStartDate date
)
RETURNS table
AS
return
(
	select *
    from HcCapsTableRaw_2024 as t where EndDate >= @NursingStartDate --@NursingStartDate'2024-12-15'  --and ClientId = 371--(EndDate is null or StartDate < EndDate) and (EndDate is null or EndDate > @checkPeriodStart) and StartDate < @checkPeriodEnd
)

GO
