CREATE FUNCTION [dbo].[HcCapsTableWithoutCarry_2024]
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
		Sum(datediff(DAY, StartDate,EndDate) * HcCap / 7) as HcCap,
		Sum(datediff(DAY, StartDate,EndDate) * GovHcHours / 7) as GovHcCap
	from
	( 
		select distinct AgencyGroupId, clientid, HcCap, GovHcHours,
		(select max(mStart.st) from (select StartDate as st union
										select @checkPeriodStart
									) as mStart) as StartDate,
		(select min(mEnd.et) from	(select EndDate as et union
										select @checkPeriodEnd
									) as mEnd) as EndDate
		
		from 
		
		dbo.fnHcCapsTableRaw_2024(@checkPeriodStart, @checkPeriodEnd)
		where (EndDate is null or EndDate > @checkPeriodStart) and StartDate < @checkPeriodEnd
	) as t
	group by 
		AgencyGroupId,
		ClientId
)

GO


