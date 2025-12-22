CREATE  procedure [dbo].[spValidateReport] (@MainReportId int)
	as

	DECLARE @ValidateReports TABLE (
	MessageTypeName nvarchar(255),
	MessageText nvarchar(1000))

if object_id('tempdb..#temp') is not null drop table #temp
	select m.id,m.AppBudgetId MainReportAppBudgetId,m.[Start],m.[End],sr.id SubreportId, sr.Amount, 
	ap.id AppId, ap.Name AppName,ap.AgencyGroupId App_AgencyGroupId,ap.FundId, CurrencyId, absr.CcGrant, ap.FuneralExpenses,
	a.Id AgencyId , a.Name AgencyName, a.GroupId AgencyGroupId,s.id ServicesId, s.name ServicesName,s.ReportingMethodId,
	s.ExceptionalHomeCareHours, s.CoPGovHoursValidation, s.TypeId ServiceTypeId,
	absr.ServiceId AppBudgetServicesServiceID, absr.AppBudgetId AppBudgetServicesAppBudgetID
	into #temp
	from [dbo].[SubReports] sr
	inner join [dbo].[MainReports] m on sr.MainReportId = m.Id 
	inner join [dbo].[AppBudgetServices] absr on absr.id = sr.[AppBudgetServiceId]
	inner join [dbo].[AppBudgets] ab on absr.AppBudgetId = ab.Id
	inner join Apps ap on ab.AppId = ap.id
	inner join [dbo].[Services] s on absr.ServiceId = s.Id
	inner join Agencies a on absr.AgencyId = a.Id 
	where m.Id =@MainReportId  --69126


	--ValidateApp
	Insert into @ValidateReports
	select 'Appd Mismatch' as MessageTypeName,'Mismatch of main budget''s app and approved agency service''s app...' as MessageText
	from #temp t
	where AppBudgetServicesAppBudgetID <> MainReportAppBudgetId

	--ValidateAppServices
	Insert into @ValidateReports
	select 'Service is no longer available' as MessageTypeName,'The Service ' + t.ServicesName +' is no longer available for the ' + t.AppName as Message
	from #temp t
	where ServicesId <> AppBudgetServicesServiceID

		
	--ValidateAgencyServices
	Insert into @ValidateReports
	select 'Agency is no longer available for this Ser' as MessageTypeName,'Agency: ' + t.AgencyName as Message
	from #temp t
	where AgencyGroupId <> App_AgencyGroupId

	--ValidateAustrianEligible
	Insert into @ValidateReports
	select 'Client is no longer eligible (Austrian Eligibility)' as MessageTypeName, 'Client ' + cast(c.ID as nvarchar(50)) + '  can not appear in this report because he is not marked as Austrian Eligible' as Message
	from #temp t
	inner join funds f on t.FundId = f.Id
	inner join EmergencyReports er on er.SubreportId=t.SubreportId
    inner join Clients c on c.Id=er.ClientId
	where isnull(f.AustrianEligibleOnly, 0 ) <> 0 
          and isnull(c.AustrianEligible, 0) = 0

	--ValidateRomanianEligible
	Insert into @ValidateReports
	select 'Client is no longer eligible (Romanian Eligibility)' as MessageTypeName, 'Client ' + cast(c.ID as nvarchar(50)) + '  can not appear in this report because he is not marked as Romanian Eligible' as Message
	from #temp t
	inner join funds f on t.FundId = f.Id
	inner join EmergencyReports er on er.SubreportId=t.SubreportId
    inner join Clients c on c.Id=er.ClientId
	where isnull(f.RomanianEligibleOnly, 0 ) <> 0 
          and isnull(c.RomanianEligible, 0) = 0

	--ValidateRequiredFields
	Insert into @ValidateReports
	select 'Field is mandatory' as MessageTypeName, t.ServicesName + ' - Mandatory field not filled - The field "Matching Sum" is mandatory. Please fill in the missing data.' as Message
	from #temp t
	inner join  [dbo].[AgencyGroups] ag on t.AgencyGroupId = ag.id
	inner join [dbo].[SubReports] sr on t.SubreportId = sr.id
	where  [RequiredMatch] = 1 and [MatchingSum] is null

	--ValidateHospiceCareReports1
	declare @hospiceCareReportsCount int = 0,
			@hcReportsCount int = 0

	select @hospiceCareReportsCount =count(*)
	from #temp t
	where ServiceTypeId = 21 --HospiseCare

	select @hcReportsCount = count(*)
	from #temp
	where ServiceTypeId = 8 --Homecare
	and ReportingMethodId = 14

	if  @hospiceCareReportsCount> 0 and @hcReportsCount = 0
	begin
		Insert into @ValidateReports
		select 'Hospice Care criteria not met' as MessageTypeName, 'Hospice Care must be reported alongside other types of weekly home care. Please add a homecare service to this report with clients meeting their caps and re-submit.' as Message
		
	end

	if @hospiceCareReportsCount >1
	begin
		Insert into @ValidateReports
		select 'Hospice Care criteria not met' as MessageTypeName, 'A report may only contain a maximum of one hospice care service' as Message
		
	end
	

	--select * from ReportingMethods

	

	
	
	
	--prep for ValidateIncomeCriteriaComplied
	Declare @NeedIncomeVerification int = 0

	select @NeedIncomeVerification = count(t.id) 
	from #temp t, AgencyGroups ag,  Countries c
	where t.App_AgencyGroupId = ag.Id 
	and ag.CountryId = c.Id
	and [IncomeVerificationRequired] = 1
	and [SupportiveCommunities] = 0 and [DayCenter] = 0

	----prep for ValidateMhmCaps
	--Declare @MhmCaps
	--select 
	--MhmCaps = db.MhmCaps.Where(f => f.Active);


	--for client reports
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

	declare	@SubReportId int,
			@totalAmount decimal(38,6) = 0

	declare c cursor for
		select distinct SubreportId from #temp 
	open c;

	fetch next from c into @SubReportId
	while @@FETCH_STATUS = 0 
	begin
		INSERT INTO @ClientReports(SubReportId,ClientId,TypeId,TypeName,PurposeOfGrant,Quantity,Rate,ReportDate,Amount,Discretionary,TotalAmount)
		EXEC [dbo].[spClientReports] @SubReportId --134850--
		--print @SubReportId

		--select @totalAmount = sum(isnull(cr.Amount,0))
		--from @ClientReports cr

		--set @totalAmount = 0
		fetch next from c into @SubReportId
	end

	close c
	deallocate c
	
	
	--ValidateIncomeCriteriaComplied
	

	if @NeedIncomeVerification = 0
	begin
	
	Insert into @ValidateReports
	select  distinct 'Income criteria not met' as MessageTypeName, 'Client ' + c.FirstName + ' ' + c.LastName + ' (CCID: ' + cast(c.ID as nvarchar(50)) + ') \Income Criteria Complied\ is not checked.' as Message
	from @ClientReports cr
	inner join clients c on cr.ClientId = c.Id
	inner join FundStatuses fs on c.FundStatusId = fs.Id
	where c.IncomeVerificationRequired = 1 and c.IncomeCriteriaComplied = 0 and isnull(c.FundStatusId,0) <> 0 and fs.IncomeVerificationRequired = 1

	end 
	   
	--ValidateClientApprovalStatus
	Insert into @ValidateReports
	select  distinct 'Client is no longer eligible (Approval Status)' as MessageTypeName, 'Client ' + c.FirstName + ' ' + c.LastName + ' (CCID: ' + cast(c.ID as nvarchar(50)) + ') is no longer eligible (approval Status)' as Message
	from @ClientReports cr
	inner join clients c on cr.ClientId = c.Id
	where c.[ApprovalStatusId] not in(2,2048) and c.JoinDate >= '2018-01-01'

	--ValidateClientsRequiredFields
	Insert into @ValidateReports
	select  distinct 'DCC Client is missing required fields' as MessageTypeName, 
	'Client ' + c.FirstName + ' ' + c.LastName + ' (CCID: ' + cast(c.ID as nvarchar(50)) + ') can not be reported because he is either not marked as DCC client or he does not have a subside level or the visit cost was not entered' as Message
	from @ClientReports cr
	inner join clients c on cr.ClientId = c.Id
	inner join DaysCentersReports dcc on dcc.SubreportId = cr.SubReportId and cr.ClientId = dcc.ClientId
	where c.[DCC_Client] = 0 or c.DCC_Subside is null or c.DCC_VisitCost is null

	Insert into @ValidateReports
	select  distinct 'SC Client is missing required fields' as MessageTypeName, 
	'Client ' + c.FirstName + ' ' + c.LastName + ' (CCID: ' + cast(c.ID as nvarchar(50)) + ') can not be reported because he is either not marked as Sc client or the cc subsidy was not entered' as Message
	from @ClientReports cr
	inner join clients c on cr.ClientId = c.Id
	inner join [dbo].[SupportiveCommunitiesReports] ccr on ccr.SubReportId = cr.SubReportId and cr.ClientId = ccr.ClientId
	where c.SC_Client = 0 or c.SC_MonthlyCost is null 

	Insert into @ValidateReports
	select  distinct 'Income Criteria Complied' as MessageTypeName, 
	'Client ' + c.FirstName + ' ' + c.LastName + ' (CCID: ' + cast(c.ID as nvarchar(50)) + ') can not be reported because his income criteria complied is not checked' as Message
	from @ClientReports cr
	inner join clients c on cr.ClientId = c.Id
	inner join DaysCentersReports dcc on dcc.SubreportId = cr.SubReportId and cr.ClientId = dcc.ClientId
	where c.IncomeCriteriaComplied =0

	Insert into @ValidateReports
	select  distinct 'Income Criteria Complied' as MessageTypeName, 
	'Client ' + c.FirstName + ' ' + c.LastName + ' (CCID: ' + cast(c.ID as nvarchar(50)) + ') can not be reported because his income criteria complied is not checked' as Message
	from @ClientReports cr
	inner join clients c on cr.ClientId = c.Id
	inner join [dbo].[SupportiveCommunitiesReports] ccr on ccr.SubReportId = cr.SubReportId and cr.ClientId = ccr.ClientId
	where c.IncomeCriteriaComplied =0

	--ValidateFuneralExpensesCaps
	declare @FuneralExpensesCap int

	select @FuneralExpensesCap = a.[FuneralExpenses]
	from apps a, #temp t
	where a.id = t.AppId
	and a.FuneralExpenses is not null

	select @SubReportId = null

	declare c cursor for
		select 
		distinct sr.SubreportId
		--a1.Amount --Lena Kunisky 08.2024
		--ClientReportsCount,

		--sr.ServicesId as ServiceId
		from #temp as sr
		left outer join
		(
			select SubreportId, 
				sum(TotalAmount) as Amount,
				sum(Quantity) as Quantity,
				count(*) as ClientReportsCount
			from @ClientReports as t 
			group by t.SubReportId
	
		) as a1 on sr.SubreportId = a1.SubReportId
		where sr.ServicesId = 484 and ClientReportsCount > @FuneralExpensesCap --a1.Amount > @FuneralExpensesCap --ClientReportsCount > @FuneralExpensesCap -- a1.Amount > @FuneralExpensesCap Lena Kunisky 08.2024
	open c;

	fetch next from c into @SubReportId
	while @@FETCH_STATUS = 0 
	begin
		
		Insert into @ValidateReports
		select 'Funeral Expenses Cap Exceeded' as MessageTypeName, 'Cap for Funeral Expenses is ' +cast(@FuneralExpensesCap as nvarchar(50))  + '. Please adjust the report and re-submit. ' as Message

		fetch next from c into @SubReportId
	end

	close c
	deallocate c
			

	--ValidateHospiceCareClients
		Insert into @ValidateReports
		select 'Hospice Care' as MessageTypeName, 'Client ' + cr.FirstName + ' ' + cr.LastName + ' (CCID: ' + cast(cr.ClientId as nvarchar(50)) + ') is reported for Hospice Care but is not HAS 2 or 3 throughout the entire reporting period' as Message
		from(
			select 
			t.ClientId,
			c.FirstName,
			c.LastName 
			from #temp as sr
			inner join @ClientReports as t on t.SubReportId = sr.SubreportId
			inner join clients c on t.ClientId = c.Id
			inner join [dbo].[ClientHcStatuses] ch on ch.ClientId = t.ClientId
			inner join [dbo].[HcStatuses] hs on ch.HcStatusId = hs.Id
			where ch.StartDate <= sr.Start and hs.id in( 2, 3)
			and sr.ServicesId = 21 --Hospice Care
			union
			select 
			t.ClientId,
			c.FirstName,
			c.LastName 
			from #temp as sr
			inner join @ClientReports as t on t.SubReportId = sr.SubreportId
			inner join clients c on t.ClientId = c.Id
			inner join [dbo].[ClientHcStatuses] ch on ch.ClientId = t.ClientId
			inner join [dbo].[HcStatuses] hs on ch.HcStatusId = hs.Id
			where ch.StartDate > sr.Start and ch.StartDate < sr.[End]
			and hs.id in( 2, 3)
			and sr.ServicesId = 21 --Hospice Care
			) as cr

			
	----ValidateMhmCaps


	--ValidateJoinAndLeaveDates
	declare @countDCC int = 0
	select @countDCC = count(id)
	from [dbo].[DccMemberVisits] d
	inner join @ClientReports t on d.SubReportId = t.SubReportId and t.ClientId = d.ClientId

	select 
			cr.ClientId,
			c.FirstName,
			c.LastName ,
			sr.ServiceTypeId,
			sr.ServicesId,
			
			c.DeceasedDate,
			c.LeaveDate,
			LeaveReasonId,
			c.JoinDate,
			cr.PurposeOfGrant as Remarks,
			Isnull(UniqueCircumstances,'') as UniqueCircumstances,
			iif(((c.AustrianEligible = 1 or c.RomanianEligible = 1) and  sr.ServiceTypeId = 6  and ReportingMethodId =  13 --EmergencyAssistance and DayCenters 
			and @countDCC > 0  ), 1, 0) as SkipDodCheck,
			sr.ReportingMethodId,
			iif(isnull(cr.ReportDate,'') = '', sr.[Start] ,cr.ReportDate) as ReportStart,
			case when sr.ReportingMethodId = 5 then DATEADD(month,1,cr.ReportDate )  --Homecare
				 when sr.ReportingMethodId = 14	then DATEADD(day,28,iif(isnull(c.DeceasedDate,'') = '', cr.ReportDate, c.DeceasedDate) ) 	--HomecareWeekly
				 when sr.ReportingMethodId = 6 	then DATEADD(day,1, cr.ReportDate ) 	--Emergency
				 else sr.[end]
				 end as ReportEnd,
			DATEADD(day,28,iif(c.DeceasedDate is null, cr.ReportDate,c.DeceasedDate))  ReportEndHomecareDeceased ,
            sr.[End]  ReportEndDateNonHomeCare 
			into #tempJLDates
			from #temp as sr
			inner join @ClientReports as cr on cr.SubReportId = sr.SubreportId
			inner join clients c on cr.ClientId = c.Id
			left outer join EmergencyReports eap on  eap.SubreportId = cr.SubreportId and eap.ClientId = cr.ClientId and eap.ReportDate = cr.ReportDate
			
		
		--reps without report date - join date < mrend leave date > mrstart
		Insert into @ValidateReports
		select 'Client is no longer eligible' as MessageTypeName, 'Client ' + cr.FirstName + ' ' + cr.LastName + ' (CCID: ' + cast(cr.ClientId as nvarchar(50)) + ') can''t appear in the report because he has joined the agency after ' + convert(char,DATEADD(day,-1,cr.ReportEnd ) ,101)  as Message
		from(
		select ClientId,
		FirstName,
		LastName,
		ReportEnd
		from #tempJLDates t
		where t.JoinDate > t.ReportEnd
		) as cr

	
		--left before report date/mr start
		Insert into @ValidateReports
		select 'Client is no longer eligible (Leave Date)' as MessageTypeName, 'Client ' + cr.FirstName + ' ' + cr.LastName + ' (CCID: ' + cast(cr.ClientId as nvarchar(50)) + ') can''t appear in the report because his Leave Date is less than {1}' + convert(char,cr.ReportStart,101)  as Message
		from(
		select ClientId,
		FirstName,
		LastName,
		ReportStart
		from #tempJLDates t
		where isnull(t.DeceasedDate,'') <> '' and t.LeaveDate < t.ReportStart and  t.ServiceTypeId <> 6 and  
                                         t.LeaveReasonId = 8 and  t.ServiceTypeId = 8  and  t.ServicesId <> 442
			--nursing home dates elimiminates only Homecare Service(except Case Management), all others available)
		) as cr
		
		
		
		----have a deceased date and is before report date /mr start *Lena
		Insert into @ValidateReports
		select 'Client is no longer eligible (Leave Date)' as MessageTypeName, 'Client ' + cr.FirstName + ' ' + cr.LastName + ' (CCID: ' + cast(cr.ClientId as nvarchar(50)) + ') can''t appear in the report because his Leave Date is less than ' + convert(char,cr.ReportStart,101)  as Message
		from(
		select ClientId,
		FirstName,
		LastName,
		ReportStart
		from #tempJLDates t
		where isnull(t.DeceasedDate,'') <> '' and  t.SkipDodCheck = 0 and isnull(t.UniqueCircumstances, '') = '' and t.UniqueCircumstances  = null and
		DATEADD(day,iif(t.ServiceTypeId =6, 90,0), t.DeceasedDate) < t.ReportStart
		) as cr

		--all non home care clients except Emergency Assistance and SC and SK and MW and Day Centers require to have Unique Circumstances if deceased inside quarter
		Insert into @ValidateReports
		select 'Client is no longer eligible (DOD)' as MessageTypeName, 'Client ' + cr.FirstName + ' ' + cr.LastName + ' (CCID: ' + cast(cr.ClientId as nvarchar(50)) + ') needs to be specified with Unique Circumstances.'  as Message
		from(
		select ClientId,
		FirstName,
		LastName,
		ReportStart
		from #tempJLDates t
		where isnull(t.DeceasedDate,'') <> '' and (t.DeceasedDate > t.ReportStart and t.DeceasedDate <ReportEndDateNonHomeCare) 
			and t.ServiceTypeId not in( 8,6,16,17,19) --Homecare,Emergency Assistance,Supportive Communities,Day Centers,IL Food Programs
			and isnull(t.Remarks,'') = ''
		) as cr

		 --home care Case Management Personnel clients require to have Unique Circumstances if deceased inside quarter per Teddy's request Diamond-204
		 Insert into @ValidateReports
		select 'Client is no longer eligible (DOD)' as MessageTypeName, 'Client ' + cr.FirstName + ' ' + cr.LastName + ' (CCID: ' + cast(cr.ClientId as nvarchar(50)) + ') needs to be specified with Unique Circumstances.'  as Message
		from(
		select ClientId,
		FirstName,
		LastName,
		ReportStart
		from #tempJLDates t
		where isnull(t.DeceasedDate,'') <> '' and (t.DeceasedDate > t.ReportStart and t.DeceasedDate <ReportEndDateNonHomeCare) 
			and t.ServiceTypeId = 8 and t.ServicesId = 442 --Homecare, Case Personnel Management
			and isnull(t.Remarks,'') = ''
		) as cr
		 
	--end  ValidateJoinAndLeaveDates

	--ValidateAnnualHcAssessment

	select 
			cr.ClientId,
			c.FirstName,
			c.LastName,
			sr.ServicesId,
			sr.ServicesName,
			sr.AgencyName,
			year(sr.Start) ReportYear
			into #tempAnnualHCAsses
			from #temp as sr
			inner join @ClientReports as cr on cr.SubReportId = sr.SubreportId
			inner join clients c on cr.ClientId = c.Id
			inner join Services ser on ser.id = sr.ServicesId
			where [SingleClientPerYearAgency] = 1
			group by cr.ClientId,c.FirstName,c.LastName,sr.ServicesId,sr.ServicesName,sr.AgencyName,year(sr.Start) 
			having count(clientId)>1

		Insert into @ValidateReports
		select 'Annual assessment more than 1 time' as MessageTypeName, 'Client ' + cr.FirstName + ' ' + cr.LastName + ' (CCID: ' + cast(cr.ClientId as nvarchar(50)) + ') may only appear in ' + ServicesName +
			'service line once per year ' + cast(cr.ReportYear as nvarchar(50)) +' /per agency ' + cr.AgencyName   as Message
		from(
		select ClientId,
			FirstName,
			LastName,
			ServicesId,
			ServicesName,
			AgencyName,
			ReportYear
		from #tempAnnualHCAsses t 
		) as cr

	--End ValidateAnnualHcAssessment

	
	--for subreport amounts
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
		into #SubreportsAmount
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
		where sr.MainReportId = @MainReportId

		--ValidateCcGrants

		select t.ServicesName, st.Name ServiceTypeName, t.AgencyName, sum(sa.Amount) TotalAmount, CCGrant
		into #tempCCGrants
		from #temp t
		inner join #SubreportsAmount sa on sa.Id = t.SubreportId
		inner join [dbo].[ServiceTypes] st on t.ServiceTypeId = st.Id
		group by AppBudgetServiceId,t.ServicesName, st.Name , t.AgencyName, CCGrant

		Insert into @ValidateReports
		select 'CC Grant exceeded' as MessageTypeName, 
		'Amount reported (Agency: ' + AgencyName + ', Service: ' + ServiceTypeName + 
						' - ' + ServicesName + ', Amount: ' + cast(TotalAmount as nvarchar(50)) + ') exceeded CC Grant as specified on the budget (' + cast(CCGrant as nvarchar(50)) + ').'  as Message
		from(
		select ServicesName, ServiceTypeName, AgencyName, TotalAmount, CCGrant
		from #tempCCGrants
		where ROUND(TotalAmount, 0) - ROUND(CCGrant, 0) > 0
		) as cr

		--end Validate CC Grants

	

	
	--to delete:
	--exec [dbo].[spValidateAgencyServices] 33
	--exec [dbo].[spValidateAppServices] 33
	--exec [dbo].[spValidateAustrianEligible] 33
	--exec [dbo].[spValidateRomanianEligible] 33

	--need
	-- EXEC [dbo].[spClientReports] @SubReportId 
	-- EXEC [dbo].[spSubreportAmounts] 33


	--to delete from code
	--05/17/2024
	--	foreach (var r in ValidateApp(mainReport.Id)) { yield return r; }
	--	foreach (var r in ValidateAppServices(mainReport)) { yield return r; }
	--	foreach (var r in ValidateAgencyServices(mainReport)) { yield return r; }
	--05/23/2024
	--	foreach (var r in ValidateAustrianEligible(mainReport)) { yield return r; }
	--	foreach (var r in ValidateRomanianEligible(mainReport)) { yield return r; }
	--	foreach (var r in ValidateIncomeCriteriaComplied(mainReport)) { yield return r; }
	--	foreach (var r in ValidateClientApprovalStatus(mainReport)) { yield return r; }
	--	foreach (var r in ValidateRequiredFileds(mainReport.Id)) { yield return r; }
	--	foreach (var r in ValidateClientsReuiredFields(mainReport)) { yield return r; }
	--05/31/2024
	--  foreach (var r in ValidateFuneralExpensesCaps(mainReport)) { yield return r; }
	--  foreach (var r in ValidateHospiceCareReports1(mainReport)) { yield return r; }
	--  foreach (var r in ValidateHospiceCare2(mainReport)) { yield return r; }
	--06/07/2024
	--  foreach (var r in ValidateJoinAndLeaveDates(mainReport.Id)) { yield return r; }
	--06/17/2024
	--	foreach (var r in ValidateCcGrants(mainReport)) { yield return r; }
	--  foreach (var r in ValidateAnnualHcAssessment(mainReport)) { yield return r; }


	select * from @ValidateReports

return 0

		
GO


