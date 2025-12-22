using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CC.Data;
using System.Data.Objects.SqlClient;
using CC.Web.Helpers;
using DocumentFormat.OpenXml.Office.CustomUI;
using System.Web.Services.Description;
using DocumentFormat.OpenXml.Drawing.Charts;
using OpenXmlPowerTools;

namespace CC.Web.Models.Import.ClientReports
{

	class CriHcImportHelper : ImportHelperBase<CriHc, CriHcPreview>, IClientReportImportHelper
	{


		public CriHcImportHelper(CC.Data.Services.IPermissionsBase permissions)
			: base(permissions)
		{
			this.columns = new List<jQueryDataTableColumn>()
			{
				new jQueryDataTableColumn()	{sName= "RowIndex", sTitle= "Row Index"}, 
				new jQueryDataTableColumn()	{sName= "ClientId", sTitle= "CC ID"}, 
				new jQueryDataTableColumn() {sName= "ClientName", sTitle = "Client Name"},
				new jQueryDataTableColumn() {sName= "Date", sTitle="Date", sType="date", format="MMM yyyy"},
				new jQueryDataTableColumn() {sName= "Rate", sTitle="Rate"},
				new jQueryDataTableColumn() {sName= "Quantity", sTitle="Quantity"},
				new jQueryDataTableColumn() {sName= "Remarks", sTitle="Remarks"},
				new jQueryDataTableColumn() {sName= "Errors", sTitle="Errors"} 
			};
		}

		protected override System.Linq.Expressions.Expression<Func<CriHcPreview, bool>> GetSearchFilter(string s)
		{
			return base.GetSearchFilter(s);
		}

		protected override void SetMapping(CsvHelper.Configuration.CsvConfiguration conf)
		{
			conf.ClassMapping<CriHcCsvMap>();
		}
		protected override IQueryable<CriHcPreview> PreviewQuery(Guid id, ccEntities _db)
		{
	
			var objectSet = _db.CriBases.OfType<CriHc>();
			var Clients = this.GetClients(_db);
			var SubReports = this.GetSubReports(_db);
            var ClientReports = this.GetClientReports(_db);
			var ViewClientReports = this.GetViewClientReports(_db);
			var ClientAmountReports = this.GetClientAmountReports(_db);
            var subReportId = _db.Imports.Where(f => f.Id == id).Select(f=>f.TargetId).FirstOrDefault();
			var details = (from sr in _db.SubReports
						  where sr.Id == subReportId
						  select new
						  {
							  MrStart = sr.MainReport.Start,
							  MrEnd = sr.MainReport.End,
							  AgencyId = sr.AppBudgetService.AgencyId,
							  AppId = sr.AppBudgetService.AppBudget.AppId,
							  AgencyGroupId = sr.AppBudgetService.Agency.GroupId,
							  sr.AppBudgetService.Service.ReportingMethodId
						  }).SingleOrDefault();

			var startingWeek = details.MrStart;
			DayOfWeek selectedDOW = startingWeek.DayOfWeek;
			int? selectedDowDb = GlobalHelper.GetWeekStartDay(details.AgencyGroupId, details.AppId);
			if (selectedDowDb.HasValue)
			{
				selectedDOW = (DayOfWeek)selectedDowDb.Value;
				if (startingWeek.Month > 1)
				{
					var diff = selectedDowDb.Value - (int)startingWeek.DayOfWeek;
					startingWeek = startingWeek.AddDays((double)(diff));
					if (startingWeek > details.MrStart)
					{
						startingWeek = startingWeek.AddDays(-7);
					}
				}
			}
			var weekToSubstruct = new DateTime(startingWeek.Year, 1, 1);
			weekToSubstruct = weekToSubstruct.AddDays(Math.Abs((int)selectedDOW - (int)weekToSubstruct.DayOfWeek));
			var mrStartDate = details.MrStart;
			if (details.ReportingMethodId == (int)CC.Data.Service.ReportingMethods.HomecareWeekly)
			{
				mrStartDate = startingWeek;
			}
			DateTime JoinDateToCompare = new DateTime(2018, 1, 1);
			var clientReportId = _db.ClientReports.Where(f => f.SubReportId == subReportId).Select(f => f.Id).FirstOrDefault();
            var cal = System.Globalization.DateTimeFormatInfo.CurrentInfo.Calendar;
            var digits = CCDecimals.GetDecimalDigits();

            //if (clientReportId != 0) // there is data in ClientReports for this subreportId
            //{
            //    var weeksreported = (from cr in _db.ClientReports//from vcr in db.ViewClientReports
            //                         where cr.ClientId == clientReportId//where vcr.ClientId == clientreport.ClientId
            //                         from car in db.ClientAmountReports //cl in db.Clients
            //                         where cr.Id == car.ClientReportId
            //                         where car.ReportDate >= finalNursingDate//cl.NursingStartDate
            //                                                                 //where !vcr.SubReport.AppBudgetService.Service.ExceptionalHomeCareHours
            //                                                                 // where cr.SubReport.AppBudgetService.Service.TypeId != (int)Service.ServiceTypes.HospiseCare
            //                                                                 //from sr in db.SubReports
            //                                                                 //  where vcr.SubReportId == sr.Id
            //                                                                 //  where sr.MainReportId == subReport.MainReportId
            //                         select cr.ClientId).Count();

            //                     }
            //var clientReportIdList = _db.ClientReports.Where(f => f.SubReportId == subReportId).Select(f => f.Id).ToList();
            //var clientReportClientId = _db.ClientReports.Where(f => f.SubReportId == subReportId &&  f.ClientId == Item.).Select(f => f.Id).FirstOrDefault();
            if (clientReportId != 0) // there is data in ClientReports for this subreportId
			{

               

                var source = (from item in objectSet
							  where item.ImportId == id
							  join client in Clients on item.ClientId equals client.Id into clientsGroup
							  from client in clientsGroup.DefaultIfEmpty()
							  join subReport in SubReports on item.SubReportId equals subReport.Id into srg
							  from subReport in srg.DefaultIfEmpty()
                                  //where srg.AppBudgetService.Service.TypeId == (int)Service.ServiceTypes.Homecare && subReport.AppBudgetService.Service.Id == 439 && subReport.AppBudgetService.Service.Id == 441 && subReport.AppBudgetService.Service.Id == 440 && subReport.AppBudgetService.Service.Id == 349   //per Teddy's request ITHD-64695 HC Entitled required only for Chore/Housekeeper W, Skilled Nursing W, Personal/Nursing W, Personal Nursing M
                                  //from cr in sr.ClientReports.Distinct()
                                  // join clientReport in ClientReports on item.SubReportId equals clientReport.SubReportId   into clientReportGroup
                                  //join clientReport in ClientReports on clientReportId equals clientReport.Id into clientReportGroup//.Where(f => f.Id == clientReportId).DefaultIfEmpty() into clientReportGroup
                                  //  join clientReport in ClientReports on  item.SubReportId  equals   clientReport.SubReportId Item.C   into clientReportGroup
                              join clientReport in ClientReports on item.SubReportId equals clientReport.SubReportId into clientReportGroup
                              from clientReport in clientReportGroup.Where(f => f.ClientId == item.ClientId).DefaultIfEmpty()
                              //join clientAmountreport 
							 // join viewClientReport in ViewClientReports on item.SubReportId equals viewClientReport.SubReportId into viewClientReportGroup
							  //from viewClientReport in viewClientReportGroup.Where(f => f.ClientId == item.ClientId).DefaultIfEmpty()
                                  // where clientReport.ClientId == item.ClientId //client.Id

                                  //join clientReport in ClientReports on item.ClientId equals clientReport.ClientId

                                  //let ldx = System.Data.Objects.EntityFunctions.AddDays(client.LeaveDate, client.DeceasedDate == null ? 0 : 90)
                              let ldx = System.Data.Objects.EntityFunctions.AddDays(client.LeaveDate, client.DeceasedDate == null ?  0 : 90)//
                              let start = item.Date ?? subReport.MainReport.Start
							  let mrStart = subReport.MainReport.Start
							  let end = subReport.MainReport.End

							 // let reportDate = viewClientReport.ReportDate
                              let serviceId = subReport.AppBudgetService.Service.Id

                              let leavedatema = System.Data.Objects.EntityFunctions.AddDays(client.LeaveDate, client.DeceasedDate == null ? client.LeaveReasonId == 1 ? 30 : 90 : 0)
                              let diff = SqlFunctions.DateDiff("day", weekToSubstruct, item.Date)
							  let diseaseddifweek = client.DeceasedDate != null ?  SqlFunctions.DateDiff("week", client.DeceasedDate, item.Date) : null
                              let nursingdifweek = client.NursingStartDate.HasValue ? SqlFunctions.DateDiff("week", client.NursingStartDate, item.Date) : client.LeaveReasonId == 8 ? SqlFunctions.DateDiff("week", client.LeaveDate, item.Date) : null

                              // let cr = clientReport.Client.Id
                              let ClientHomeCareEntitledPeriod = clientReport.Client.HomeCareEntitledPeriods.Any(h => h.StartDate < DateTime.Now && (h.EndDate == null || DateTime.Now < h.EndDate))
							  let ClientGovHours = clientReport.Client.GovHcHours1.Where(f => f.ClientId == clientReport.ClientId).Where(f => f.StartDate <= DateTime.Now).OrderByDescending(f => f.StartDate).Select(f => (decimal?)f.Value).FirstOrDefault()
							  let ClientCareRecievedVia = clientReport.Client.CareReceivedId


							  let clientJoinDateYear = clientReport.Client.JoinDate.Year
							  let clientJoinDateMonth = clientReport.Client.JoinDate.Month

							  let clientCreateDateYear = clientReport.Client.CreatedAt.Year
							  let clientCreateDateMonth = clientReport.Client.CreatedAt.Month

							  //if (clientJoinDateYear == 2024 && clientJoinDateMonth >= 8))  // new clients should have Care Via
							  //{ClientHomeCareEntitledPeriod == true && ClientGovHours != null && ClientCareRecievedVia != null }
							  //else //existing clients not nessesary should have Care Via
							  //{ ClientHomeCareEntitledPeriod == true && ClientGovHours != null }

							  // let ClientHomeCareEligibleCareRecieved = = (clientCreateDateYear == 2024 && clientCreateDateMonth >= 8) ? (ClientHomeCareEntitledPeriod == true && ClientGovHours != null && ClientCareRecievedVia != null)
							  let ClientHomeCareEligible = (client.CreatedAt.Year == 2024 && client.CreatedAt.Month >= 8) ? (ClientHomeCareEntitledPeriod == true && ClientGovHours != null && ClientCareRecievedVia != null) : (ClientHomeCareEntitledPeriod == true && ClientGovHours != null)
							  // let ClientHomeCareEligible =  (ClientHomeCareEntitledPeriod == true && ClientGovHours != null) ? true : false
							  
							  let ClientHomeCareEligibleCheck = (ClientHomeCareEligible == false) ? 0 : 1
							  let ClientId = item.ClientId
                              let clientNursingStartDate = client.NursingStartDate
                              let clientMursingLeaveDateTransitional = clientNursingStartDate //?? clientLeaveReason == 8 ? clientLeaveDate   //clientNursingStartDate != null ? clientNursingStartDate : clientLeaveReason == 8 ? clientLeaveDate : null
                              let clientLeaveDateNursing = client.LeaveReasonId == 8 ? client.LeaveDate : null
                              let clientNursingLeaveDateTransitional = clientMursingLeaveDateTransitional ?? clientLeaveDateNursing
                              let hcapTemp = (startingWeek.Month == 1 && (int)startingWeek.DayOfWeek != 0 && startingWeek == item.Date) ? ccEntitiesExtensions.HcCapLeaveDate_Temporary((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, (7 - ((int)startingWeek.DayOfWeek) - 1))) : ccEntitiesExtensions.HcCapLeaveDate_Temporary((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, 7)) //Working version 4.1.3

                             // let hcapTemp = (startingWeek.Month == 1 && (int)startingWeek.DayOfWeek != 0 && startingWeek == item.Date) ? ccEntitiesExtensions.HcCapLeaveDate_Temporary1((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, (7 - ((int)startingWeek.DayOfWeek) - 1))) : ccEntitiesExtensions.HcCapLeaveDate_Temporary1((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, 7))


                          //    let hcapTrans = (startingWeek.Month == 1 && (int)startingWeek.DayOfWeek != 0 && startingWeek == item.Date) ? ccEntitiesExtensions.HcCapLeaveDate_Transitional((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, (7 - ((int)startingWeek.DayOfWeek) - 1)), clientNursingLeaveDateTransitional) : ccEntitiesExtensions.HcCapLeaveDate_Transitional((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, 7), clientNursingLeaveDateTransitional)

                              //let clientNursingStartDate = db.Clients.FirstOrDefault(f => f.Id == a.ClientId).NursingStartDate
                              let clientNursingLeaveDate = serviceId == 1509 ? client.LeaveReasonId == 8 ? client.LeaveDate : clientNursingStartDate : DateTime.MinValue
                              let finalNursingDate = clientNursingStartDate != null ? clientNursingStartDate : clientNursingLeaveDate
                              let weeksreported = (from cr in _db.ClientReports//from vcr in db.ViewClientReports
                                                   where cr.ClientId == clientReport.ClientId//where vcr.ClientId == clientreport.ClientId
                                                   from car in _db.ClientAmountReports //cl in db.Clients
                                                   where cr.Id == car.ClientReportId
                                                   where car.ReportDate >= finalNursingDate//cl.NursingStartDate
                                                                                           //where !vcr.SubReport.AppBudgetService.Service.ExceptionalHomeCareHours
                                                                                           // where cr.SubReport.AppBudgetService.Service.TypeId != (int)Service.ServiceTypes.HospiseCare
                                                                                           //from sr in db.SubReports
                                                                                           //  where vcr.SubReportId == sr.Id
                                                                                           //  where sr.MainReportId == subReport.MainReportId
                                                   select cr.ClientId).Count()
                                let weeksreportedfromImport = (from item in objectSet
                              where item.ImportId == id

                              join client in Clients on item.ClientId equals client.Id into clientsGroup
                              from client in clientsGroup.DefaultIfEmpty()

                              join subReport in SubReports on item.SubReportId equals subReport.Id into srg
                              from subReport in srg.DefaultIfEmpty()
                                  //where srg.AppBudgetService.Service.TypeId == (int)Service.ServiceTypes.Homecare && subReport.AppBudgetService.Service.Id == 439 && subReport.AppBudgetService.Service.Id == 441 && subReport.AppBudgetService.Service.Id == 440 && subReport.AppBudgetService.Service.Id == 349   //per Teddy's request ITHD-64695 HC Entitled required only for Chore/Housekeeper W, Skilled Nursing W, Personal/Nursing W, Personal Nursing M
                                  //from cr in sr.ClientReports.Distinct()
                                  // join clientReport in ClientReports on item.SubReportId equals clientReport.SubReportId   into clientReportGroup
                                  //join clientReport in ClientReports on clientReportId equals clientReport.Id into clientReportGroup//.Where(f => f.Id == clientReportId).DefaultIfEmpty() into clientReportGroup
                                  //  join clientReport in ClientReports on  item.SubReportId  equals   clientReport.SubReportId Item.C   into clientReportGroup
                              join clientReport in ClientReports on item.SubReportId equals clientReport.SubReportId into clientReportGroup
                              from clientReport in clientReportGroup.Where(f => f.ClientId == item.ClientId).DefaultIfEmpty()
                                                              select item.ClientId).Count()
      let totalweekreported = weeksreported + weeksreportedfromImport
                              let ReportDate = clientReport.ClientAmountReports.Where(cr => cr.ClientReportId == clientReport.Id).Select(f => (DateTime?)f.ReportDate).FirstOrDefault()
                              // let hcapRounded = hcap != null ? Math.Round((decimal)hcap, digits) : 0
                              // let hcapRounded2021 = hcap2021 != null ? Math.Round((decimal)hcap2021, digits) : 0
                              // let quantityRounded = subReport.mrStartDate.Month > 1 && startingWeek < subReport.MainReportStart && a.ReportDate == subReport.MainReportStart ? Math.Round(a.Quantity + (q ?? 0), digits) : Math.Round((q ?? 0), digits)
                              select new CriHcPreview
                {
                    RowIndex = item.RowIndex,
                    ClientId = item.ClientId,
                    ClientName = client.AgencyId != subReport.AppBudgetService.AgencyId ? "" : client.FirstName + " " + client.LastName,
                    Date = item.Date,
								  Week = "W" + SqlFunctions.StringConvert((decimal?)(diff / 7 + (SqlFunctions.DatePart("day", weekToSubstruct) == 1 || diff < 0 ? 1 : 2))),
								  Rate = item.Rate,
								  Quantity = item.Quantity,
								  Remarks = item.Remarks,


								  Errors = (item.Errors ?? "") +
								  (
									  ((client == null) ? "Invalid ClientId. " : "") +
									  ((client.AgencyId != subReport.AppBudgetService.AgencyId) ? "Invalid Agency. " : "") +
									  ((item.Rate == null || item.Rate <= 0) ? "Rate must be greater than 0. " : "") +
									  ((item.Quantity == null || item.Quantity < 0) ? "Quantity must be greater or equal to 0. " : "") +
									  (client.JoinDate > end ? "Client has joined after report end date" : "") +
									  (client.DeceasedDate == null && client.LeaveDate < mrStart && (serviceId !=439 && serviceId != 1509) ? "Client has left before report start date" : "") + // not for Chore/Housekeeper W
                                     // (client.DeceasedDate == null && client.LeaveDate < mrStart && serviceId != 439 ? "Client has left before report start date" : "") +
                                      (client.DeceasedDate != null && client.DeceasedDate < mrStart ? "Client has DOD before report start date" : "") +
									  ((item.Date < mrStartDate || item.Date >= subReport.MainReport.End) ? "Invalid Date (report date is outside of the report period)" : "") +
									  ((client.AgencyId != subReport.AppBudgetService.AgencyId) ? "Invalid Agency. " : "") +
									  ((client.JoinDate > subReport.MainReport.End) ? "Client cant be reported because of Join Date. " : "") +
									  ((serviceId != 439 && serviceId != 1509) && ldx < start ? "The Client has left the agency." : "") +
										(
											(serviceId != 1510 && client.LeaveDate < start && ldx >= start && (item.Remarks == null || item.Remarks.Trim().Length == 0)) ?
												"Deceased Client needs to be specified with Unique Circumstances." : ""
										) +
									  //Moved Away leave reason(and other Leave Reasons allow client to be reported for Chore/Housekeeper W with Unique Circumstances after Leave Date/Per Adam Diamond 268 )
									  ((serviceId == 439 && item.Date > client.LeaveDate) && item.Date <= leavedatema && (item.Remarks == null || item.Remarks.Trim().Length == 0) ? "The client can't appear in the report because client with a moved away leave reason is eligible to recieve Chore/Housekeeper W service after Leave Date + 30 days, only when Unique Circumstances entered." : "") +
                                      ((serviceId == 439 && item.Date > leavedatema) ? "The client can't appear in the report after Leave Date + 30 days." : "") +
                                      // (( serviceId== 1510 || serviceId == 1509 && client.DeceasedDate != null && (diseaseddifweek == 0 || diseaseddifweek == null) && (item.Remarks == null || item.Remarks.Trim().Length == 0)) ? "Deceased Client needs to be specified with Unique Circumstances4." : diseaseddifweek > 0 ? "Deceased Client can't be reported later then deceased week." : "") + // temporary care deceased clients reported in the deceased week requires UC
                                      // ((( serviceId== 1510 || serviceId == 1509) && client.DeceasedDate != null && (diseaseddifweek == 0 || diseaseddifweek == null) && (item.Remarks == null || item.Remarks.Trim().Length == 0)) ? "Deceased Client needs to be specified with Unique Circumstances." : diseaseddifweek > 0 ? "Deceased Client can't be reported later then deceased week." : "") + // temporary ca
                                      (((serviceId == 1510 || serviceId == 1509) && diseaseddifweek == 1 && (item.Remarks == null || item.Remarks.Trim().Length == 0)) ? "Deceased Client reported in deceased week needs to be specified with Unique Circumstances." : "") + // temporary care deceased clients reported in the deceased week requires UC
                                      (((serviceId == 1510 || serviceId == 1509) && diseaseddifweek > 1) ? "Deceased Client can't be reported later then deceased week." : "") +
                                      ((serviceId == 1509 && nursingdifweek < 0 ) ? "Clients not in Nursing Home/Old Age Home are not eligible for transitional care services." : "") + // transitional care clients can't be reported before Nursing start date
                                      ( (serviceId == 1510  && item.Quantity > hcapTemp) ? "Please check quantity for the week, it exceeds hccap" : "")+
                                      ((serviceId == 1509 && weeksreported > 12 && ReportDate >= finalNursingDate) ? "Clients can only be reported on for Transitional Care for 12 weeks over one 26-week period." : "") +
                                      ((serviceId == 1509 && totalweekreported > 12 && ReportDate >= finalNursingDate) ? "Clients can only be reported on for Transitional Care for 12 weeks over one 26-week period." : "") +
                                     // ((serviceId == 1509 && item.Quantity > hcapTrans) ? "Please check quantity for the week, it exceeds hccap" : "") +   //client is not marked as complied but the verification is required
                                      ((
										!client.IncomeCriteriaComplied &&
										client.Agency.AgencyGroup.Country.IncomeVerificationRequired &&
										(client.FundStatusId == null || client.FundStatus.IncomeVerificationRequired)) ?
										"Income verification required. " : "") +
									  //!ClientHomeCareEligible ?? "Client not eligible for HomeCare. "  +
									  ((ClientHomeCareEligible == false) && (client.LeaveDate < start && ldx >= start && (item.Remarks == null || item.Remarks.Trim().Length == 0)) ? "Client not eligible for HomeCare. " : "") +
									  //client.CreatedAt.Year
									  // ((ClientHomeCareEligibleCheck == 0) ? clientCreateDateY : "") +
									  // (!ClientHomeCareEligible ?? ClientHomeCareEntitledPeriod : "") +
									  (!(client.ExceptionalHours > 0 || client.GrandfatherHours.Any(f => f.StartDate < subReport.MainReport.End) || client.FunctionalityScores.Any(f => f.StartDate < subReport.MainReport.End)) ? "Insufficient Home Care Hours limit. " : "") +
									  (!(client.HomeCareEntitledPeriods.Any(f => f.StartDate < subReport.MainReport.End && (f.EndDate == null || f.EndDate > subReport.MainReport.Start))) ? "Eligibility period does not permit reporting. " : "") +
									  (!(client.FunctionalityScores.Any(f => f.StartDate < subReport.MainReport.End)) ? "Functionality Scores period does not permit reporting. " : "") +
									  ((client.CareReceivedId == 9) ? "Please update the Care Received Via field to accurately reflect the method of homecare." : "")
								  )


                              });
				return source.OrderByDescending(f => f.Errors);
			}

			else
			{

                var source = (from item in objectSet
                              where item.ImportId == id
                              join client in Clients on item.ClientId equals client.Id into clientsGroup
                              from client in clientsGroup.DefaultIfEmpty()
                              join subReport in SubReports on item.SubReportId equals subReport.Id into srg
                              from subReport in srg.DefaultIfEmpty()
                                  //where srg.AppBudgetService.Service.TypeId == (int)Service.ServiceTypes.Homecare && subReport.AppBudgetService.Service.Id == 439 && subReport.AppBudgetService.Service.Id == 441 && subReport.AppBudgetService.Service.Id == 440 && subReport.AppBudgetService.Service.Id == 349   //per Teddy's request ITHD-64695 HC Entitled required only for Chore/Housekeeper W, Skilled Nursing W, Personal/Nursing W, Personal Nursing M
                                  //from cr in sr.ClientReports.Distinct()
                             // join clientReport in ClientReports on item.SubReportId equals clientReport.SubReportId into clientReportGroup
                             // from clientReport in clientReportGroup.DefaultIfEmpty()
                             // where clientReport.ClientId == client.Id

                              //join clientReport in ClientReports on item.ClientId equals clientReport.ClientId

                              let ldx = System.Data.Objects.EntityFunctions.AddDays(client.LeaveDate, client.DeceasedDate == null ? 0 : 90)
                              let serviceId = subReport.AppBudgetService.Service.Id

                              let leavedatema = System.Data.Objects.EntityFunctions.AddDays(client.LeaveDate, client.DeceasedDate == null ? client.LeaveReasonId == 1 ? 30 : 90 : 0)
                              let start = item.Date ?? subReport.MainReport.Start
                              let mrStart = subReport.MainReport.Start
                              let end = subReport.MainReport.End
                              let diff = SqlFunctions.DateDiff("day", weekToSubstruct, item.Date)

                              let diseaseddifweek = client.DeceasedDate.HasValue ? SqlFunctions.DateDiff("week", client.DeceasedDate, item.Date) : null
                             
                              let nursingdifweek = client.NursingStartDate.HasValue ? SqlFunctions.DateDiff("week", client.NursingStartDate, item.Date) : client.LeaveReasonId == 8 ? SqlFunctions.DateDiff("week", client.LeaveDate, item.Date) : null
                              // let cr = clientReport.Client.Id
                              let ClientHomeCareEntitledPeriod = client.HomeCareEntitledPeriods.Any(h => h.StartDate < DateTime.Now && (h.EndDate == null || DateTime.Now < h.EndDate))
                              let ClientGovHours = client.GovHcHours1.Where(f => f.ClientId == client.Id).Where(f => f.StartDate <= DateTime.Now).OrderByDescending(f => f.StartDate).Select(f => (decimal?)f.Value).FirstOrDefault()
                              let ClientCareRecievedVia = client.CareReceivedId


                              let clientJoinDateYear = client.JoinDate.Year
                              let clientJoinDateMonth = client.JoinDate.Month

                              let clientCreateDateYear = client.CreatedAt.Year
                              let clientCreateDateMonth = client.CreatedAt.Month

                              //if (clientJoinDateYear == 2024 && clientJoinDateMonth >= 8))  // new clients should have Care Via
                              //{ClientHomeCareEntitledPeriod == true && ClientGovHours != null && ClientCareRecievedVia != null }
                              //else //existing clients not nessesary should have Care Via
                              //{ ClientHomeCareEntitledPeriod == true && ClientGovHours != null }

                              // let ClientHomeCareEligibleCareRecieved = = (clientCreateDateYear == 2024 && clientCreateDateMonth >= 8) ? (ClientHomeCareEntitledPeriod == true && ClientGovHours != null && ClientCareRecievedVia != null)
                              let ClientHomeCareEligible = (client.CreatedAt.Year == 2024 && client.CreatedAt.Month >= 8) ? (ClientHomeCareEntitledPeriod == true && ClientGovHours != null && ClientCareRecievedVia != null) : (ClientHomeCareEntitledPeriod == true && ClientGovHours != null)
                              // let ClientHomeCareEligible =  (ClientHomeCareEntitledPeriod == true && ClientGovHours != null) ? true : false
                              let ClientHomeCareEligibleCheck = (ClientHomeCareEligible == false) ? 0 : 1
                              let ClientId = item.ClientId
                              let clientNursingStartDate = client.NursingStartDate
                              let clientMursingLeaveDateTransitional = clientNursingStartDate //?? clientLeaveReason == 8 ? clientLeaveDate   //clientNursingStartDate != null ? clientNursingStartDate : clientLeaveReason == 8 ? clientLeaveDate : null
                              let clientLeaveDateNursing = client.LeaveReasonId == 8 ? client.LeaveDate : null
                              let clientNursingLeaveDateTransitional = clientMursingLeaveDateTransitional ?? clientLeaveDateNursing
                              let hcapTemp = (startingWeek.Month == 1 && (int)startingWeek.DayOfWeek != 0 && startingWeek == item.Date) ? ccEntitiesExtensions.HcCapLeaveDate_Temporary((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, (7 - ((int)startingWeek.DayOfWeek) - 1))) : ccEntitiesExtensions.HcCapLeaveDate_Temporary((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, 7)) //working version 4.1.3

                             // let hcapTemp = (startingWeek.Month == 1 && (int)startingWeek.DayOfWeek != 0 && startingWeek == item.Date) ? ccEntitiesExtensions.HcCapLeaveDate_Temporary1((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, (7 - ((int)startingWeek.DayOfWeek) - 1))) : ccEntitiesExtensions.HcCapLeaveDate_Temporary1((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, 7))
                              let hcapTrans = (startingWeek.Month == 1 && (int)startingWeek.DayOfWeek != 0 && startingWeek == item.Date) ? ccEntitiesExtensions.HcCapLeaveDate_Transitional((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, (7 - ((int)startingWeek.DayOfWeek) - 1)), clientNursingLeaveDateTransitional) : ccEntitiesExtensions.HcCapLeaveDate_Transitional((int)ClientId, item.Date, ccEntitiesExtensions.AddDays(item.Date, 7), clientNursingLeaveDateTransitional)

                              select new CriHcPreview
                              {
                                  RowIndex = item.RowIndex,
                                  ClientId = item.ClientId,
                                  ClientName = client.AgencyId != subReport.AppBudgetService.AgencyId ? "" : client.FirstName + " " + client.LastName,
                                  Date = item.Date,
                                  Week = "W" + SqlFunctions.StringConvert((decimal?)(diff / 7 + (SqlFunctions.DatePart("day", weekToSubstruct) == 1 || diff < 0 ? 1 : 2))),
                                  Rate = item.Rate,
                                  Quantity = item.Quantity,
                                  Remarks = item.Remarks,


                                  Errors = (item.Errors ?? "") +
                                  (
                                      ((client == null) ? "Invalid ClientId. " : "") +
                                      ((client.AgencyId != subReport.AppBudgetService.AgencyId) ? "Invalid Agency. " : "") +
                                      ((item.Rate == null || item.Rate <= 0) ? "Rate must be greater than 0. " : "") +
                                      ((item.Quantity == null || item.Quantity < 0) ? "Quantity must be greater or equal to 0. " : "") +
                                      (client.JoinDate > end ? "Client has joined after report end date" : "") +
                                     (client.DeceasedDate == null && client.LeaveDate < mrStart && (serviceId != 439 && serviceId != 1509) ? "Client has left before report start date" : "") + // not for Chore/Housekeeper W
                                      (client.DeceasedDate != null && client.DeceasedDate < mrStart ? "Client has DOD before report start date" : "") +
                                      ((item.Date < mrStartDate || item.Date >= subReport.MainReport.End) ? "Invalid Date (report date is outside of the report period)" : "") +
                                      ((client.AgencyId != subReport.AppBudgetService.AgencyId) ? "Invalid Agency. " : "") +
                                      ((client.JoinDate > subReport.MainReport.End) ? "Client cant be reported because of Join Date. " : "") +
                                       ((serviceId != 439 && serviceId != 1509) && ldx < start ? "The Client has left the agency." : "") +
                                        (
                                            (client.LeaveDate < start && ldx >= start && (item.Remarks == null || item.Remarks.Trim().Length == 0)) ?
                                                "Deceased Client needs to be specified with Unique Circumstances." : ""
                                        ) +
                                  //Moved Away leave reason(and other Leave Reasons allow client to be reported for Chore/Housekeeper W with Unique Circumstances after Leave Date/Per Adam Diamond 268 )
                                      ((serviceId == 439 && item.Date > client.LeaveDate) && item.Date <= leavedatema && (item.Remarks == null || item.Remarks.Trim().Length == 0) ? "The client can't appear in the report because client with a moved away leave reason is eligible to recieve Chore/Housekeeper W service after Leave Date + 30 days, only when Unique Circumstances entered." : "") +
                                      ((serviceId == 439 && item.Date > leavedatema) ? "The client can't appear in the report after Leave Date + 30 days." : "") +
                                     //client is not marked as complied but the verification is required
                                     // ((serviceId == 1510 || serviceId == 1509 && diseaseddifweek == 1 && (item.Remarks == null || item.Remarks.Trim().Length == 0)) ? "Deceased Client needs to be specified with Unique Circumstances." : diseaseddifweek > 0 ? "Deceased Client can't be reported later then deceased week." : "") + // temporary care deceased clients reported in the deceased week requires UC
                                     (((serviceId == 1510 || serviceId == 1509) && diseaseddifweek == 1 && (item.Remarks == null || item.Remarks.Trim().Length == 0)) ? "Deceased Client reported in deceased week needs to be specified with Unique Circumstances." : "") + // temporary care deceased clients reported in the deceased week requires UC
                                     (((serviceId == 1510 || serviceId == 1509) && diseaseddifweek > 1) ? "Deceased Client can't be reported later then deceased week." : "") +
                                     ((serviceId == 1509 && nursingdifweek < 0) ? "Clients not in Nursing Home/Old Age Home are not eligible for transitional care services." : "") + // transitional care clients can't be reported before Nursing start date
                                     ((serviceId == 1510 && item.Quantity > hcapTemp) ? "Please check quantity for the week, it exceeds hccap" : "") +
                                      ((serviceId == 1509 && item.Quantity > hcapTrans) ? "Please check quantity for the week, it exceeds hccap" : "") +
                                     ((
                                        !client.IncomeCriteriaComplied &&
                                        client.Agency.AgencyGroup.Country.IncomeVerificationRequired &&
                                        (client.FundStatusId == null || client.FundStatus.IncomeVerificationRequired)) ?
                                        "Income verification required. " : "") +
                                      //!ClientHomeCareEligible ?? "Client not eligible for HomeCare. "  +
                                      ((ClientHomeCareEligible == false) && (client.LeaveDate < start && ldx >= start && (item.Remarks == null || item.Remarks.Trim().Length == 0)) ? "Client not eligible for HomeCare. " : "") +
                                      //client.CreatedAt.Year
                                      // ((ClientHomeCareEligibleCheck == 0) ? clientCreateDateY : "") +
                                      // (!ClientHomeCareEligible ?? ClientHomeCareEntitledPeriod : "") +
                                      (!(client.ExceptionalHours > 0 || client.GrandfatherHours.Any(f => f.StartDate < subReport.MainReport.End) || client.FunctionalityScores.Any(f => f.StartDate < subReport.MainReport.End)) ? "Insufficient Home Care Hours limit. " : "") +
                                      (!(client.HomeCareEntitledPeriods.Any(f => f.StartDate < subReport.MainReport.End && (f.EndDate == null || f.EndDate > subReport.MainReport.Start))) ? "Eligibility period does not permit reporting. " : "") +
                                      (!(client.FunctionalityScores.Any(f => f.StartDate < subReport.MainReport.End)) ? "Functionality Scores period does not permit reporting. " : "") +
                                      ((client.CareReceivedId == 9) ? "Please update the Care Received Via field to accurately reflect the method of homecare." : "")
                                  )


                              });
                return source.OrderByDescending(f => f.Errors);

            }
        }
		public override void Import(Guid importId)
		{
			using (var db = getDbContext())
			{
				try
				{
					db.CommandTimeout = 300;
					var res = db.CriHcImport(importId);
				}
				catch (System.Data.UpdateException ex)
				{
					_log.Fatal("failed to import", ex);
					throw new Exception(ex.InnerException.Message);
				}
			}
		}
	}

	public class CriHcPreview : CriHc, ICriPreview
	{
		public string ClientName { get; set; }
		public string Week { get; set; }
	}
	public class CriHcCsvMap : CsvHelper.Configuration.CsvClassMap<CC.Data.CriHc>
	{
		public CriHcCsvMap()
		{
			Map(f => f.ClientId).Name("CC_ID", "CCID", "CC ID", "ClientID");
			Map(m => m.Date).Name("Date").TypeConverter<InvariantMonthTypeConverter>();
			Map(f => f.Rate).Name("Rate");
			Map(f => f.Quantity).Name("Quantity");
			Map(f => f.Remarks).Name("Remarks");
		}
	}
}
