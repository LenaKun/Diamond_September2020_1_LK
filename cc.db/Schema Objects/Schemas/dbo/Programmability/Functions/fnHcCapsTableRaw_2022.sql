CREATE FUNCTION [dbo].[fnHcCapsTableRaw_2022]
(
	@checkPeriodStart date,
	@checkPeriodEnd date
)
RETURNS table
AS
return
(
	select *
    from HcCapsTableRaw_2022 as t where (EndDate is null or StartDate < EndDate) and (EndDate is null or EndDate > @checkPeriodStart) and StartDate < @checkPeriodEnd
)

GO

