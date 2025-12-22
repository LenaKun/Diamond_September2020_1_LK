using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CC.Data;
using CC.Data.Services;
using System.ComponentModel.DataAnnotations;

namespace CC.Web.Models
{
    public class ReportingCheckModel 
    {
        //
        // GET: /ReportingCheck/

        public static IQueryable<ReportingCheckRow> ReportingCheckDetailedData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, int id)
      //  public static IEnumerable<ReportingCheckRow> ReportingCheckDetailedData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, int id)
        {
            var reportedClients_PersonalNursingCareM = from cr in db.ClientReports
                                                       join sr in db.SubReports on cr.SubReportId equals sr.Id
                                                       where sr.MainReportId == id && (sr.AppBudgetService.ServiceId == 349)  //Personal/Nursing Care M
                                                       join c in db.Clients on cr.ClientId equals c.Id
                                                       select new
                                                       {
                                                           ClientId = c.Id
                                                       };
            var reportedClients_MOFHomecare = from cr in db.ClientReports
                                              join sr in db.SubReports on cr.SubReportId equals sr.Id
                                              join r in reportedClients_PersonalNursingCareM on cr.ClientId equals r.ClientId
                                              where sr.MainReportId == id && sr.AppBudgetService.ServiceId == 1506 //MOF Homecare
                                              join c in db.Clients on cr.ClientId equals c.Id
                                              select new
                                              {
                                                  ClientId = c.Id,
                                                  Result = "Was reported for both services"
                                              };
            //foreach (var c in reportedClients_MOFHomecare)
            //{
            //    yield return new ReportingCheckRow
            //    {
            //        ClientId = c.ClientId,
            //        Result = "Was reported for both services"
            //    };
                var source = from r1 in reportedClients_MOFHomecare

                             select new ReportingCheckRow
                             {
                                 ClientId = r1.ClientId,
                                 Result = r1.Result ?? null
                             };
            return source;
        }
        }
    //}
    public class ReportingCheckRow
    {
       

        public int ClientId { get; set; }

        public string Result { get; set; }

        
    }
}
