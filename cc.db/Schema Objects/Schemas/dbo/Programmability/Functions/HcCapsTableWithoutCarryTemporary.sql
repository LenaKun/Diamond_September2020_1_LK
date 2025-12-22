CREATE FUNCTION [dbo].[HcCapsTableWithoutCarryTemporary]
(	
	-- Add the parameters for the function here
	@checkPeriodStart date,
	@checkPeriodEnd date
	
)

RETURNS TABLE 
AS
RETURN 

(

	select 
		ClientId,  
		AgencyGroupId,
		--EndDate,
	   -- Sum(datediff(DAY, StartDate,EndDate) * HcCap / 7) as HcCap,
	   -- Sum(datediff(DAY, StartDate,EndDate) * GovHcHours / 7) as GovHcCap
		--Sum(datediff(DAY, StartDate,EndDate) * TemporaryTransitionalCareCap / 7) as TemporaryTransitionalCareCap
		TemporaryTransitionalCareCap
	from
	( 
		select distinct AgencyGroupId, clientid, TemporaryTransitionalCareCap,
		(select max(mStart.st) from (select StartDate as st union
										select @checkPeriodStart
									) as mStart) as StartDate,
		(select min(mEnd.et) from	(select EndDate as et union
										select @checkPeriodEnd
									) as mEnd) as EndDate
		
		from 
		
		dbo.fnHcCapsTableRaw_2024(@checkPeriodStart, @checkPeriodEnd)
		where (EndDate is null or EndDate > @checkPeriodStart) and StartDate < @checkPeriodEnd
		--where (EndDate is null or EndDate > @checkPeriodStart) and StartDate < @checkPeriodEnd
		--where (EndDate <= DATEADD(week, 26, '2024-12-15') ) and StartDate >= '2024-12-15' and StartDate <= DATEADD(week, 26, '2024-12-15')
		--where EndDate >='2024-12-15'
	) as t
	group by 
		AgencyGroupId,
		ClientId,
		TemporaryTransitionalCareCap
)

GO


