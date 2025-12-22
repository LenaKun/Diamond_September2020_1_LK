CREATE PROCEDURE [dbo].[spValidateCCGrants]
	(@MainReportId int)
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
		select Id from subreports where mainreportid = @mainreportid
	open c;

	fetch next from c into @SubReportId
	while @@FETCH_STATUS = 0 
	begin
		INSERT INTO @ClientReports(SubReportId,ClientId,TypeId,TypeName,PurposeOfGrant,Quantity,Rate,ReportDate,Amount,Discretionary,TotalAmount)
		EXEC [dbo].[spClientReports] @SubReportId
		--print @SubReportId
		fetch next from c into @SubReportId
	end

	close c
	deallocate c

declare @totalAmount decimal(38,6)

select @totalAmount = sum(cr.Amount)
from @ClientReports cr
--print @totalAmount


	select sr.id as SubReportId, s.name as ServiceName, s.id,st.Name as ServiceTypeName, st.Id as ServiceTypeId, a.Name as AgencyName, absr.AgencyId ,@totalAmount as TotalAmount, ap.[CcGrant] as CCGrant, s.ReportingMethodId 
	from [dbo].[SubReports] sr
	inner join [dbo].[MainReports] m on sr.MainReportId = m.Id 
	inner join [dbo].[AppBudgetServices] absr on absr.id = sr.[AppBudgetServiceId]
	inner join [dbo].[AppBudgets] ab on absr.AppBudgetId = ab.Id
	inner join Apps ap on ab.AppId = ap.id
	inner join [dbo].[Services] s on absr.ServiceId = s.Id
	inner join [dbo].[ServiceTypes] st on s.[TypeId] = st.id
	inner join Agencies a on absr.AgencyId = a.Id 
	where m.Id = @MainReportId  --
	and m.statusid in(2,8,32,128) --CurrentOrSubmitted
	/*2-Approved 
	8-AwaitingProgramOfficerApproval
	32-AwaitingProgramAssistantApproval
	128-AwaitingAgencyResponse */
	and (@totalAmount - ap.CcGrant) > 0
	and  s.Id <> absr.[ServiceId]


RETURN 0
