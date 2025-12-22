CREATE FUNCTION [dbo].[HcCapLeaveDate_Transitional]
(
		-- Add the parameters for the function here
	@clientId int,
	@checkPeriodStart datetime,
	@checkPeriodEnd datetime,
	@nursingStartDate datetime
)
RETURNS decimal(19,4) 
AS 
begin
	declare @result decimal(19,4), @prevRes decimal(19,4), @start datetime

	--declare @result int, @prevRes decimal(19,4), @start datetime

	set @start = @checkPeriodStart
	set @result = 0
	set @prevRes = 0
	while @start <=  @checkPeriodEnd
	begin
		declare @curr decimal(19,4)
		
		--select @result = (select max (HcCap) from dbo.HcCapsTableWithoutCarry('2021-01-03', '2021-01-09') where ClientId  = 323786 group by HcCap)
--)
		--set @curr = (select top 1 HcCap from dbo.HcCapsTableWithoutCarry_2024(@start, DATEADD(DAY, 1, @start)) where ClientId = @clientId)
		set @curr = (select top 1 TemporaryTransitionalCareCap  from dbo.HcCapsTableWithoutCarryTransitional(@start, DATEADD(DAY, 1, @start), @nursingStartDate) where ClientId = @clientId)

		if(@curr is not null) set @prevRes = @curr
		--set @prevRes = @curr
		if(@prevRes > @result) set @result = @prevRes
		set @start = DATEADD(DAY, 1, @start)
		
	end

	return @result
end
GO

