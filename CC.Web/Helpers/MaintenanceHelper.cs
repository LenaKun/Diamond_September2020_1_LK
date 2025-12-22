using CC.Data;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace CC.Web.Helpers
{
    public class MaintenanceHelper
    {
        public static bool IsMaintenanceMode()
        {
            using (var db = new ccEntities())
            {
                var maintenanceRecord = db.Maintenance.FirstOrDefault();
                return maintenanceRecord?.MaintenanceStatus ?? false; // Default to false if no record found
            }
        }

        public static void SetMaintenanceMode(bool? isEnabled)
        {
            using (var db = new ccEntities())
            {
                var maintenanceRecord = db.Maintenance.FirstOrDefault(); // Get the single record

                if (maintenanceRecord == null)
                {
                    // Insert new record if none exists
                    maintenanceRecord = new Maintenance
                    {
                        MaintenanceStatus = isEnabled ?? false,
                        MaintenanceDisabledTime = isEnabled == false ? DateTime.UtcNow : (DateTime?)null
                    };

                    db.Maintenance.AddObject(maintenanceRecord);
                }
                else
                {
                    // Update existing record
                    maintenanceRecord.MaintenanceStatus = isEnabled ?? false;
                    if (!(isEnabled ?? false))
                    {
                        maintenanceRecord.MaintenanceDisabledTime = DateTime.UtcNow;
                    }
                }

                db.SaveChanges();
            }
        }


        public static DateTime? GetMaintenanceDisabledTime()
        {
            using (var db = new ccEntities())
            {
                var maintenanceRecord = db.Maintenance.FirstOrDefault();
                return maintenanceRecord?.MaintenanceDisabledTime;
            }
        }
    }
}
