using System;
using System.Web;
using System.Web.Mvc;

namespace CC.Web.Helpers.Filters
{
    public class MaintenanceModeFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Get the requested URL
            var requestUrl = filterContext.HttpContext.Request.Url.AbsolutePath.ToLower();

            // Exclude admin pages and the maintenance page
            if (requestUrl.StartsWith("/undermaintenance") || requestUrl.StartsWith("/admin") || requestUrl.StartsWith("/account"))
            {
                return;
            }

            // Check if maintenance mode is active
            if (MaintenanceHelper.IsMaintenanceMode())
            {
                var user = filterContext.HttpContext.User;
                if (user == null || !user.IsInRole("Admin"))
                {
                    filterContext.Result = new RedirectResult("~/UnderMaintenance/Index");
                    return;
                }
            }
            else
            {
                // Check for the 30-minute admin-only access window
                var maintenanceDisabledTime = MaintenanceHelper.GetMaintenanceDisabledTime();
                if (maintenanceDisabledTime.HasValue)
                {
                    var now = DateTime.UtcNow;
                    var thirtyMinutesAfter = maintenanceDisabledTime.Value.AddMinutes(30);

                    if (now < thirtyMinutesAfter)
                    {
                        var user = filterContext.HttpContext.User;

                        // Allow only admins during the 30-minute period
                        if (user == null || !user.IsInRole("Admin") && !user.IsInRole("SuperUser"))
                        {
                            filterContext.Result = new RedirectResult("~/UnderMaintenance/Index");
                            return;
                        }
                    }
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}

