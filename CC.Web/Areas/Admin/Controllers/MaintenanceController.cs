using CC.Web.Areas.Admin.Models;
using CC.Web.Helpers;
using CC.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CC.Web.Areas.Admin.Controllers
{
    [CcAuthorize(CC.Data.FixedRoles.Admin, CC.Data.FixedRoles.SuperUser)]
    public class MaintenanceController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.MaintenanceMode = MaintenanceHelper.IsMaintenanceMode();
            return View();
        }

        [HttpPost]
        public ActionResult ToggleMaintenance(bool? enableMaintenance)
        {
            bool maintenanceEnabled = enableMaintenance ?? false;

            MaintenanceHelper.SetMaintenanceMode(maintenanceEnabled);
            TempData["Message"] = "Maintenance mode has been updated.";
            return RedirectToAction("Index");
        }
    }
}

