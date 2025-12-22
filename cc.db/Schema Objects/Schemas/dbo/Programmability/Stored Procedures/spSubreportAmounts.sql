CREATE PROCEDURE [dbo].[spSubreportAmounts]
	@mainreportid int
AS
	DECLARE @ClientReports TABLE (
	SubReportId int,
	ClientId int,
	TypeId int,
	TypeName nvarchar(255),
	PurposeOfGrant nvarchar(255),
	Quantity decimal(38,6),
    Rate decimal(38,6),
	ReportDate Date,
    Amount decimal(38,6),
    Discretionary decimal(38,6) ,
    TotalAmount decimal(38,6)) 

	declare	@SubReportId int

	declare c cursor for
		select Id from subreports where mainreportid =@mainreportid
	open c;
	fetch next from c into @SubReportId
	while @@FETCH_STATUS = 0 
	begin
		INSERT INTO @ClientReports(SubReportId,ClientId,TypeId,TypeName,PurposeOfGrant,Quantity,Rate,ReportDate,Amount,Discretionary,TotalAmount)
		EXEC [dbo].[spClientReports] @SubReportId
		fetch next from c into @SubReportId
	end

	close c
	deallocate c

--	select * from @ClientReports


		select 
		sr.id,
		sr.MainReportId as MainReportId,
		sr.AppBudgetServiceId as AppBudgetServiceId,
		sr.MatchingSum as MatchingSum,
		sr.AgencyContribution as AgencyContribution,
		case 
			when s.ReportingMethodId in (2,3,8,15)  and s.Name <> 'Funeral Expenses'  then isnull(sr.amount,0)
			else isnull(a1.amount,0)
		end as Amount,
		a1.Quantity,
		ClientReportsCount,
		case when ClientReportsCount = 0 then null else isnull(sr.amount,0) / ClientReportsCount end as EstAmountPerClient,
		bs.ServiceId as ServiceId
	from SubReports as sr
	left outer join
	(
		select SubreportId, 
			sum(TotalAmount) as Amount,
			sum(Quantity) as Quantity,
			count(*) as ClientReportsCount
		from @ClientReports as t 
		group by t.SubReportId
	
	) as a1 on sr.id = a1.SubReportId
	join AppBudgetServices as bs on sr.AppBudgetServiceId = bs.Id
	join services as s on bs.ServiceId = s.Id
	where sr.MainReportId = @mainreportid

	return 0
RETURN 0
