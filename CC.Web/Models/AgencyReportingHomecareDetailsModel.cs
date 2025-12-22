using CC.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Web;

namespace CC.Web.Models
{
	public class AgencyReportingHomecareDetailsModel : jQueryDataTableParamModel
	{
		[Required]
		[Display(Name = "CUR")]
		public string CurId { get; set; }
		[Display(Name = "Start Date")]
		[DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
		public DateTime? StartDate { get; set; }
		[Display(Name = "End Date")]
		[DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
		public DateTime? EndDate { get; set; }
		[Display(Name = "Agency")]
		public int? AgencyId { get; set; }
		[Display(Name = "Region")]
		public int? RegionId { get; set; }
		[Display(Name = "Service Type")]
		public int? ServiceTypeId { get; set; }
		[Display(Name = "Service")]
		public int? ServiceId { get; set; }
		[Display(Name = "Master Fund")]
		public int? MasterFundId { get; set; }
		[Display(Name = "Fund")]
		public int? FundId { get; set; }
		[Display(Name = "App")]
		public int? AppId { get; set; }
		[Display(Name = "Show only clients with amounts applicable")]
		public bool HideEstimatedAmounts { get; set; }
		[Display(Name = "Include not submitted reports")]
		public bool IncludeNotSubmittedReports { get; set; }
		[Display(Name = "CC ID")]
		new public int? ClientId { get; set; }
		[Display(Name = "Country")]
		public int? CountryId { get; set; }
		[Display(Name = "State")]
		public int? StateId { get; set; }

		public IQueryable<AgencyReportingHomecareDetailsRow> GetAgencyReportingData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions)
		{
			db.CommandTimeout = 600;
			var source = db.spAgencyReportingHomecareDetails(this.CurId, this.StartDate, this.EndDate
				, !this.IncludeNotSubmittedReports
				, this.AgencyId
				, this.RegionId
				, this.CountryId
				, this.StateId
				, this.ServiceId
				, this.MasterFundId
				, this.FundId
				, this.AppId
				, this.ClientId
				, this.sSearch
				, this.sSortCol_0
				, this.sSortDir_0 == "asc"
				, this.iDisplayLength == int.MaxValue ? int.MaxValue : this.iDisplayLength + 1
				, this.iDisplayStart
				, permissions.User.Id).ToList();

			DateTimeFormatInfo dfi = DateTimeFormatInfo.CurrentInfo;
			Calendar cal = dfi.Calendar;

			var q = from item in source
					select new AgencyReportingHomecareDetailsRow
					{
						AgencyId = item.AgencyId,
						Cur = this.CurId,
						ClientId = item.ClientId,
						FundName = item.FundName,
						AppName = item.AppName,
						ServiceName = item.ServiceName,
						Quantity = item.Quantity,
						Rate = item.Rate,
						Amount = item.Amount,
						Date = item.ReportDate,
						IsWeekly = item.IsWeekly.Value,
						WeekNumber = "W" + (item.IsWeekly.Value ? (cal.GetWeekOfYear(item.ReportDate, dfi.CalendarWeekRule, item.SelectedDayOfWeek != null ? (DayOfWeek)item.SelectedDayOfWeek : item.MrStart.DayOfWeek)).ToString() : item.ReportDate.Month.ToString())
					};
			return q.AsQueryable();
		}

        public int GetTotalCount(CC.Data.ccEntities db)
        {
            var filtered =
                from mr in db.MainReports
                join sr in db.SubReports on mr.Id equals sr.MainReportId
                join cr in db.ClientReports on sr.Id equals cr.SubReportId
                join cra in db.ClientAmountReports on cr.Id equals cra.ClientReportId
                join appbs in db.AppBudgetServices on sr.AppBudgetServiceId equals appbs.Id
                join appb in db.AppBudgets on appbs.AppBudgetId equals appb.Id
                join app in db.Apps on appb.AppId equals app.Id
                join fund in db.Funds on app.FundId equals fund.Id
                join mfund in db.MasterFunds on fund.MasterFundId equals mfund.Id
                join s in db.Services on appbs.ServiceId equals s.Id
                join st in db.ServiceTypes on s.TypeId equals st.Id
                join a in db.Agencies on appbs.AgencyId equals a.Id
                join ag in db.AgencyGroups on a.GroupId equals ag.Id
                join c in db.Countries on ag.CountryId equals c.Id
                where ag.ExcludeFromReports == false
                        && s.TypeId == 8
                        && (s.ReportingMethodId == 5 || s.ReportingMethodId == 14)
                        && (app.CurrencyId != null)
                        && (this.IncludeNotSubmittedReports || new[] { 2, 8, 32, 128 }.Contains(mr.StatusId))
                select cr.ClientId;

            return filtered.Count();
        }

        public int GetFilteredCount(CC.Data.ccEntities db)
        {
            var filtered =
                from mr in db.MainReports
                join sr in db.SubReports on mr.Id equals sr.MainReportId
                join cr in db.ClientReports on sr.Id equals cr.SubReportId
                join cra in db.ClientAmountReports on cr.Id equals cra.ClientReportId
                join appbs in db.AppBudgetServices on sr.AppBudgetServiceId equals appbs.Id
                join appb in db.AppBudgets on appbs.AppBudgetId equals appb.Id
                join app in db.Apps on appb.AppId equals app.Id
                join fund in db.Funds on app.FundId equals fund.Id
                join mfund in db.MasterFunds on fund.MasterFundId equals mfund.Id
                join s in db.Services on appbs.ServiceId equals s.Id
                join st in db.ServiceTypes on s.TypeId equals st.Id
                join a in db.Agencies on appbs.AgencyId equals a.Id
                join ag in db.AgencyGroups on a.GroupId equals ag.Id
                join c in db.Countries on ag.CountryId equals c.Id
                where ag.ExcludeFromReports == false &&
                      s.TypeId == 8 &&
                      (s.ReportingMethodId == 5 || s.ReportingMethodId == 14) &&
                      (this.StartDate == null || mr.Start >= this.StartDate) &&
                      (this.EndDate == null || mr.Start < this.EndDate) &&
                      (this.RegionId == null ||
                       (this.RegionId == 1 ? new int[] { 3, 4, 5, 6, 7 }.Contains(c.RegionId) : c.RegionId == this.RegionId)) &&
                      (this.CountryId == null || c.Id == this.CountryId) &&
                      (this.StateId == null || ag.StateId == this.StateId) &&
                      (this.AgencyId == null || appbs.AgencyId == this.AgencyId) &&
                      (this.ServiceId == null || s.Id == this.ServiceId) &&
                      (this.MasterFundId == null || mfund.Id == this.MasterFundId) &&
                      (this.FundId == null || fund.Id == this.FundId) &&
                      (this.AppId == null || app.Id == this.AppId) &&
                      (
                        (this.RegionId == null || this.RegionId == 1)
                          ? app.CurrencyId == this.CurId
                          : (app.CurrencyId == this.CurId ||
                             db.AppExchangeRates.Any(aex => aex.AppId == app.Id && aex.CurId == this.CurId) ||
                             (from f in db.Funds
                              join fex in db.FundExchangeRates on f.Id equals fex.FundId
                              join fexx in db.FundExchangeRates on f.Id equals fexx.FundId
                              where f.Id == app.FundId &&
                                    fex.CurId == app.CurrencyId &&
                                    fexx.CurId == this.CurId &&
                                    fex.Value != 0
                              select (decimal?)(fexx.Value / fex.Value)).Any())
                      ) &&
                      (this.ClientId == null || cr.ClientId == this.ClientId) &&
                      (string.IsNullOrEmpty(this.sSearch) ||
                       app.Name.Contains(this.sSearch) ||
                       fund.Name.Contains(this.sSearch) ||
                       s.Name.Contains(this.sSearch)) &&
                      (this.IncludeNotSubmittedReports || new[] { 2, 8, 32, 128 }.Contains(mr.StatusId))
                select cr.ClientId;

            return filtered.Count();
        }

    }

    public class AgencyReportingHomecareDetailsRow
	{
		[System.ComponentModel.DataAnnotations.ScaffoldColumn(false)]
		public DateTime? Date { get; set; }

		[System.ComponentModel.DataAnnotations.ScaffoldColumn(false)]
		public bool IsWeekly { get; set; }

		[Display(Name = "Org ID")]
		public int AgencyId { get; set; }

		[Display(Name = "Fund")]
		public string FundName { get; set; }

		[Display(Name = "App")]
		public string AppName { get; set; }

		[Display(Name = "CC ID")]
		public int ClientId { get; set; }

		[Display(Name = "Service")]
		public string ServiceName { get; set; }

		[Display(Name = "Month Yr")]
		public virtual string DateName { get { return Date.HasValue ? Date.Value.ToMonthString() : null; } }

		[Display(Name = "Week #")]
		public string WeekNumber { get; set; }

		[Display(Name = "Quantity")]
		public decimal Quantity { get; set; }

		[Display(Name = "Rate")]
		public decimal? Rate { get; set; }

		[Display(Name = "Amount")]
		public decimal? Amount { get; set; }

		[Display(Name = "Currency")]
		public string Cur { get; set; }
	}
}