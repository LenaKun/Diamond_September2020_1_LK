using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Web;
using System.Web.Mvc;
using MvcContrib.ActionResults;
using CC.Data;
using System.ComponentModel.DataAnnotations;

namespace CC.Web.Areas.Admin.Controllers
{
    [CcAuthorize(CC.Data.FixedRoles.Admin, CC.Data.FixedRoles.CfsAdmin, CC.Data.FixedRoles.SuperUser, CC.Data.FixedRoles.RegionOfficer, CC.Data.FixedRoles.RegionAssistant, CC.Data.FixedRoles.GlobalOfficer,
        CC.Data.FixedRoles.BMF, CC.Data.FixedRoles.GlobalReadOnly, CC.Data.FixedRoles.RegionReadOnly, CC.Data.FixedRoles.AuditorReadOnly, CC.Data.FixedRoles.DafEvaluator, CC.Data.FixedRoles.DafReviewer, CC.Data.FixedRoles.AgencyUserAndReviewer,
        CC.Data.FixedRoles.SerAndReviewer)]
    public class CfsAmountsController : AdminControllerBase
    {
        private readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(EmergencyCapsController));


        [HttpGet]
        public ActionResult Index()
        {
            //var q = from cfsamount in db.CfsAmounts
            //        select cfsamount;

            //return View(q);

            //Ryan's changes_______________________________________
            var list = (
               from c in db.CfsAmounts
               join g in db.AgencyGroups on c.GroupId equals g.Id into gj
               from g in gj.DefaultIfEmpty()
               join co in db.Countries on c.CountryId equals co.Id into coj
               from co in coj.DefaultIfEmpty()
               select new CfsAmountIndexRow
               {
                   Cfs = c,
                   GroupName = g != null ? g.Name : "",
                   CountryName = co != null ? co.Name : ""
               }
           ).ToList();

            return View(list);
        }

        [CcAuthorize(CC.Data.FixedRoles.Admin, CC.Data.FixedRoles.SuperUser)]
        [HttpGet]
        public ActionResult Create()
        {
            var cfsamount = new CfsAmount();

            FetchRelationships(cfsamount);

            return View("Edit", cfsamount);
        }

        [CcAuthorize(CC.Data.FixedRoles.Admin, CC.Data.FixedRoles.SuperUser)]
        [HttpPost]
        public ActionResult Create(CfsAmount cfsamount, IEnumerable<int> cIds)
        {
            //__________________________________________________________
            //if (ModelState.IsValid)
            //{
            //	try
            //	{
            //		db.CfsAmounts.AddObject(cfsamount);
            //                 foreach (var country in cfsamount.Countries)
            //                 {
            //                     db.ObjectStateManager.ChangeObjectState(country, System.Data.EntityState.Unchanged);
            //                 }
            //                 db.SaveChanges();
            //		return this.RedirectToAction("Index");
            //	}
            //	catch (Exception ex)
            //	{
            //		_log.Error(ex, ex);
            //		var msg = ex.Message;
            //		if(ex.InnerException != null)
            //		{
            //			var inner = ex.InnerException;
            //			while(inner.InnerException != null)
            //			{
            //				inner = inner.InnerException;
            //			}
            //			msg = inner.Message;
            //		}
            //		if (msg.Contains("Violation of UNIQUE KEY"))
            //		{
            //			msg = "There is a duplicate CFS amount for this Year, CUR and Level";
            //		}
            //		ModelState.AddModelError("", msg);
            //	}

            //}
            //FetchRelationships(cfsamount);
            //return View("Edit", cfsamount);
            //____________________________________________________________________________________

            //Ryan's version 2025/09_________________________________________________________
            if (!cfsamount.GroupId.HasValue)
            {
                ModelState.AddModelError("GroupId", "Please select a SER.");
            }
            else
            {
                var ag = db.AgencyGroups.FirstOrDefault(a => a.Id == cfsamount.GroupId.Value);
                if (ag == null)
                {
                    ModelState.AddModelError("GroupId", "Selected SER was not found.");
                }
                else
                {
                    ModelState.Remove("CountryId");
                    cfsamount.CountryId = ag.CountryId;
                }
            }

            if (!ModelState.IsValid)
            {
                FetchRelationships(cfsamount);
                return View("Edit", cfsamount);
            }

            try
            {
                var entity = new CfsAmount
                {
                    Year = cfsamount.Year,
                    CurrencyId = cfsamount.CurrencyId,
                    Level = cfsamount.Level,
                    Amount = cfsamount.Amount,
                    GroupId = cfsamount.GroupId,
                    CountryId = cfsamount.CountryId
                };

                db.CfsAmounts.AddObject(entity);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _log.Error(ex, ex);
                var msg = ex.Message;
                if (ex.InnerException != null)
                {
                    var inner = ex.InnerException;
                    while (inner.InnerException != null) inner = inner.InnerException;
                    msg = inner.Message;
                }
                if (msg.Contains("Violation of UNIQUE KEY"))
                    msg = "There is a duplicate CFS amount for this Year, CUR and Level";

                ModelState.AddModelError("", msg);
                FetchRelationships(cfsamount);
                return View("Edit", cfsamount);
            }
        }

        [CcAuthorize(CC.Data.FixedRoles.Admin)]
        [HttpGet]
        public ActionResult Edit(int id)
        {
            db.ContextOptions.LazyLoadingEnabled = false;
            db.ContextOptions.ProxyCreationEnabled = false;

            var cfsamount = db.CfsAmounts.Single(f => f.Id == id);
            FetchRelationships(cfsamount);
            return View(cfsamount);
        }

        [CcAuthorize(CC.Data.FixedRoles.Admin)]
        [HttpPost]
        public ActionResult Edit(CfsAmount input)
        {
            //db.ContextOptions.LazyLoadingEnabled = false;
            //db.ContextOptions.ProxyCreationEnabled = false;

            //var cfsamount = db.CfsAmounts.Include(f => f.Countries).Single(f => f.Id == input.Id);
            //var entry = db.ObjectStateManager.GetObjectStateEntry(cfsamount);

            //db.ApplyCurrentValues<CfsAmount>(entry.EntitySet.Name, input);

            //         NewMethod(input.cIds, cfsamount);

            //         if (ModelState.IsValid)
            //{
            //	try
            //	{
            //		var rowsUpdated = db.SaveChanges();
            //		return this.RedirectToIndex();
            //	}
            //	catch (Exception ex)
            //	{
            //		_log.Error(ex, ex);
            //		var msg = ex.Message;
            //		if (ex.InnerException != null)
            //		{
            //			var inner = ex.InnerException;
            //			while (inner.InnerException != null)
            //			{
            //				inner = inner.InnerException;
            //			}
            //			msg = inner.Message;
            //		}
            //		if (msg.Contains("Violation of UNIQUE KEY"))
            //		{
            //			msg = "There is a duplicate CFS amount for this Year, CUR and Level";
            //		}
            //		ModelState.AddModelError("", msg);
            //	}
            //}
            //FetchRelationships(cfsamount);
            //return View("Edit", cfsamount);

            //Ryan's changes 2025/09---------------
            db.ContextOptions.LazyLoadingEnabled = false;
            db.ContextOptions.ProxyCreationEnabled = false;

            var cfs = db.CfsAmounts.Single(f => f.Id == input.Id);
            var originalCountryId = cfs.CountryId;

            var entry = db.ObjectStateManager.GetObjectStateEntry(cfs);
            db.ApplyCurrentValues<CfsAmount>(entry.EntitySet.Name, input);

            if (cfs.GroupId.HasValue)
            {
                var ag = db.AgencyGroups.FirstOrDefault(a => a.Id == cfs.GroupId.Value);
                if (ag == null)
                {
                    ModelState.AddModelError("GroupId", "Selected SER was not found.");
                }
                else
                {
                    cfs.CountryId = ag.CountryId;
                }
            }
            else
            {
                cfs.CountryId = originalCountryId;
            }

            if (cfs.Countries != null) cfs.Countries.Clear();

            if (!ModelState.IsValid)
            {
                FetchRelationships(cfs);
                return View("Edit", cfs);
            }

            db.SaveChanges();
            return RedirectToIndex();
        }

        [CcAuthorize(CC.Data.FixedRoles.Admin)]
        [HttpGet]
        public ActionResult Copy(int id)
        {
            //db.ContextOptions.LazyLoadingEnabled = false;
            //db.ContextOptions.ProxyCreationEnabled = false;

            //var cfsamount = db.CfsAmounts.Include(f => f.Countries).Single(f => f.Id == id);
            //var copy = new CfsAmount();
            //copy.Year = cfsamount.Year + 1;
            //copy.Level = cfsamount.Level;
            //copy.CurrencyId = cfsamount.CurrencyId;
            //copy.Amount = cfsamount.Amount;
            //         foreach(var c in cfsamount.Countries)
            //         {
            //             copy.Countries.Add(c);
            //         }
            //try
            //{
            //	db.CfsAmounts.AddObject(copy);
            //	db.SaveChanges();
            //	return this.RedirectToAction("Index");
            //}
            //catch (Exception ex)
            //{
            //	_log.Error(ex, ex);
            //	throw;
            //}
            ///////////////////////////////////________________________________________________________
            //Ryan changes 2025/09

            db.ContextOptions.LazyLoadingEnabled = false;
            db.ContextOptions.ProxyCreationEnabled = false;

            var src = db.CfsAmounts.Single(f => f.Id == id);

            var copy = new CfsAmount
            {
                Year = src.Year + 1,
                Level = src.Level,
                CurrencyId = src.CurrencyId,
                Amount = src.Amount,
                GroupId = src.GroupId,
                CountryId = src.CountryId
            };

            try
            {
                db.CfsAmounts.AddObject(copy);
                db.SaveChanges();
                return this.RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _log.Error(ex, ex);
                throw;
            }

        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            //var cfsamount = db.CfsAmounts.Single(f => f.Id == id);

            //Ryan Changes
            var cfs = db.CfsAmounts.Single(f => f.Id == id);
            var names = (
                from x in db.CfsAmounts
                where x.Id == id
                join g in db.AgencyGroups on x.GroupId equals g.Id into gj
                from g in gj.DefaultIfEmpty()
                join co in db.Countries on x.CountryId equals co.Id into coj
                from co in coj.DefaultIfEmpty()
                select new
                {
                    GroupName = g != null ? g.Name : "",
                    CountryName = co != null ? co.Name : ""
                }
            ).FirstOrDefault();

            ViewBag.GroupName = names?.GroupName ?? "";
            ViewBag.CountryName = names?.CountryName ?? "";

            return View(cfs);
            // return View(cfsamount);
        }

        [CcAuthorize(CC.Data.FixedRoles.Admin)]
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var cfsamount = db.CfsAmounts.Single(f => f.Id == id);
            foreach (var c in cfsamount.Countries.ToList())
            {
                cfsamount.Countries.Remove(c);
            }
            db.CfsAmounts.Attach(cfsamount);
            db.CfsAmounts.DeleteObject(cfsamount);
            db.SaveChanges();
            return RedirectToIndex();
        }

        public ActionResult Export()
        {
            //var cfsamounts = (from cfsamount in db.CfsAmounts.ToList()
            //				  select new CfsAmountsListRow
            //				 {
            //					 Year = cfsamount.Year,
            //					 CurrencyId = cfsamount.CurrencyId,
            //                              CountryNames = string.Join(", ", cfsamount.CountryNames),
            //					 Level = cfsamount.Level,
            //					 Amount = cfsamount.Amount
            //				 });
            //return this.Excel("CFS Amounts", "Sheet1", cfsamounts);
            //Ryan changes 2025/09
            var rows = (
                from c in db.CfsAmounts
                join g in db.AgencyGroups on c.GroupId equals g.Id into gj
                from g in gj.DefaultIfEmpty()
                join co in db.Countries on c.CountryId equals co.Id into coj
                from co in coj.DefaultIfEmpty()
                select new CfsAmountsListRow
                {
                    Year = c.Year,
                    CurrencyId = c.CurrencyId,
                    CountryName = co != null ? co.Name : "",
                    GroupName = g != null ? g.Name : "",
                    Level = c.Level,
                    Amount = c.Amount
                }
            ).ToList();

            return this.Excel("CFS Amounts", "Sheet1", rows);
        }

        private class CfsAmountsListRow
        {
            [Display(Name = "Year")]
            public int Year { get; set; }
            [Display(Name = "CUR")]
            public string CurrencyId { get; set; }
            [Display(Name = "Countries")]
            public string CountryNames { get; set; }

            [Display(Name = "Country")]
            public string CountryName { get; set; }

            [Display(Name = "SER")]
            public string GroupName { get; set; }
            [Display(Name = "Level")]
            public int Level { get; set; }
            [Display(Name = "Amount")]
            public decimal Amount { get; set; }
        }

        public class CfsAmountIndexRow //Ryan's changes
        {
            public CfsAmount Cfs { get; set; }
            public string GroupName { get; set; }
            public string CountryName { get; set; }
        }

        public class GroupCountryMap //Ryan's changes 
        {
            public int GroupId { get; set; }
            public int CountryId { get; set; }
        }


        private ActionResult RedirectToIndex()
        {
            return RedirectToAction("Index");
        }

        private void NewMethod(IEnumerable<int> cIds, CfsAmount cfs)
        {
            if (cIds == null)
            {
                cfs.Countries.Clear();
            }
            else
            {
                foreach (var country in cfs.Countries.ToList())
                {
                    if (!cIds.Contains(country.Id))
                        cfs.Countries.Remove(country);
                }

                foreach (var countryId in cIds)
                {
                    if (!cfs.Countries.Any(f => f.Id == countryId))
                    {
                        var country = new Country() { Id = countryId };
                        db.Countries.Attach(country);
                        cfs.Countries.Add(country);
                    }
                }
            }
        }
        private void FetchRelationships(CfsAmount cfsamount)
        {
            //var currentYear = DateTime.Today.Year;
            //List<int> _years = new List<int>();
            //for (int i = currentYear; i < currentYear + 5; i++ )
            //{
            //	_years.Add(i);
            //}
            //cfsamount.Years = _years.Select(f => new SelectListItem() { Text = f.ToString(), Value = f.ToString() });
            //List<int> _levels = new List<int>();
            //for (int i = 1; i < 8; i++)
            //{
            //	_levels.Add(i);
            //}
            //cfsamount.Levels = _levels.Select(f => new SelectListItem() { Text = f.ToString(), Value = f.ToString() });
            //cfsamount.Currencies = CC.Data.Currency.ConvertableCurrencies.Select(f => new SelectListItem() { Text = f, Value = f });
            //         ViewBag.Countries = db.Countries.Select(f => new { Id = f.Id, Name = f.Name, Selected = f.CfsAmounts.Any(ca => ca.Id == cfsamount.Id) })
            //                      .OrderBy(f => f.Name)
            //                      .ToList().Select(c =>
            //                      new SelectListItem()
            //                      {
            //                          Value = c.Id.ToString(),
            //                          Text = c.Name,
            //                          Selected = c.Selected
            //                      });
            //     }
            // }

            //Ryan's changes__________________________________________
            var currentYear = DateTime.Today.Year;
            List<int> _years = new List<int>();
            for (int i = currentYear; i < currentYear + 5; i++)
            {
                _years.Add(i);
            }
            cfsamount.Years = _years.Select(f => new SelectListItem() { Text = f.ToString(), Value = f.ToString() });
            List<int> _levels = new List<int>();
            for (int i = 1; i < 8; i++)
            {
                _levels.Add(i);
            }
            cfsamount.Levels = _levels.Select(f => new SelectListItem() { Text = f.ToString(), Value = f.ToString() });

            cfsamount.Currencies = CC.Data.Currency.ConvertableCurrencies
                .Select(f => new SelectListItem() { Text = f, Value = f });

            ViewBag.Countries = db.Countries
                .Select(f => new { Id = f.Id, Name = f.Name, Selected = (f.Id == cfsamount.CountryId) })
                .OrderBy(f => f.Name)
                .ToList()
                .Select(c => new SelectListItem()
                {
                    Value = c.Id.ToString(),
                    Text = c.Name,
                    Selected = c.Selected
                });

            ViewBag.AgencyGroups = db.AgencyGroups
                .Select(g => new { Id = g.Id, Name = g.Name, Selected = (cfsamount.GroupId.HasValue && g.Id == cfsamount.GroupId.Value) })
                .OrderBy(g => g.Name)
                .ToList()
                .Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Name,
                    Selected = g.Selected
                });

            ViewBag.GroupToCountry = db.AgencyGroups
                .Select(g => new GroupCountryMap { GroupId = g.Id, CountryId = g.CountryId })
                .ToList();
        }
    }
}
