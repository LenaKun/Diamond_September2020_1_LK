using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CC.Data;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using CC.Web.Models;

namespace CC.Web.Models
{
    public class NewCompensationRightsEntryModel : ModelBase
    {
        //
        // GET: /ClientGOIBenefitsTabModel/

        public int ClientId
        {
            get;
            set;
        }
        public NewCompensationRightsEntryModel() : base() { }

        [Display(Name = "Government of Israel (GOI) Benefits")]

        public int Type
        {
            get;
            set;
        }

        [Display(Name = "European Government Compensation ")]

        public string EuropeanGovernmentCompensation
        {
            get;
            set;
        }

        public IEnumerable<int> GOIBenefitIds { get; set; }

        public string GOIBenefitIdsString
        {
            get
            {
                if (this.GOIBenefitIds == null) return null;
                else return string.Join(",", this.GOIBenefitIds.Select(f => f.ToString()));
            }
            set
            {
                this.GOIBenefitIds = value.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            }
        }
        internal void LoadDataGOIBenefits(ccEntities db, CC.Data.Services.IPermissionsBase permissions)
        {
            var benefittypes = db.GOIBenefitTypes.Select(f => new { Id = f.Id, Name = f.Name }).OrderBy(f => f.Name);
            GOBenefitTypes = new MultiSelectList(benefittypes, "Id", "Name", this.GOIBenefitIds);
        }
        public MultiSelectList GOBenefitTypes { get; set; }
        public SelectList GOIBenefitTypes { get; set; }
        internal void Insert(ccEntities db, CC.Data.Services.IPermissionsBase permissionsBase)
        {
            var c = db.Clients.Where(permissionsBase.ClientsFilter).SingleOrDefault(f => f.Id == this.ClientId);
            if (c == null)
            {
                throw new Exception("Client not found.");
            }
            else
            {
                var compensationRights = this.GetCompensationRights;
                compensationRights.UpdatedBy = permissionsBase.User.Id;
                db.CompensationRights.AddObject(compensationRights);
                try
                {
                    db.SaveChanges();
                }
                catch (System.Data.UpdateException ex)
                {

                    var msg = ex.InnerException.Message;
                    if (msg.Contains("PK_CompensationRights"))
                    {
                        throw new Exception("Duplicate entry.", ex);
                    }
                    else if (msg.Contains("FK_CompensationRights_Clients"))
                    {
                        throw new Exception("Client not found.", ex);
                    }

                    else
                    {
                        throw;
                    }
                }
            }
        }

        public CompensationRights GetCompensationRights
        {
            get
            {
                var cr = new CompensationRights { ClientId = this.ClientId, EuropeanGovernmentCompensation = this.EuropeanGovernmentCompensation, Type = this.Type };
                return cr;
            }
        }

    }
}
public class ClientCompensationRightsTabDataModel : jQueryDataTableParamModel
{
    public object GetResult(ccEntities db, CC.Data.Services.IPermissionsBase permissionsBase)
    {
        var source = from c in db.CompensationRights
                     where c.ClientId == this.ClientId
                     //from item in c.CompensationRights.d
                     // where item.ClientId == this.ClientId 
                     select new
                     {

                         Value = c.EuropeanGovernmentCompensation,
                         Type = c.Type
                     };

        var filtered = source;

        var ordered = filtered.OrderByField(this.sSortCol_0, this.sSortDir_0 == "asc");

        return new jQueryDataTableResult
        {
            sEcho = this.sEcho,
            iTotalDisplayRecords = filtered.Count(),
            iTotalRecords = source.Count(),
            aaData = ordered.Skip(this.iDisplayStart).Take(this.iDisplayLength).ToList().Select(f => new
            {

                Value = f.Value.ToString(),
                Type = f.Type == 0 ? "GOIBenefitTest" : f.Type == 1 ? "GOIBenefitTest2" : "GOIBenefitTest3"
                //Type = f.Type == 0 ? "Grandfathered" : "Exceptional"


            })
        };

    }
}

