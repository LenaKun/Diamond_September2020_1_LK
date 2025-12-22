using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Data.Objects.SqlClient;
using CC.Data;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Bibliography;
using OpenXmlPowerTools;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace CC.Web.Models
{
    /// <summary>
    /// A class that contains values of a data table filter for the clients list
    /// </summary>
    public class ClientsListDataTableModel : jQueryDataTableParamsWithData<ClientsListEntry>
    {

        //UpdateNeedProofOfLifeClientsCount(db);
        //public int NeedProofOfLifeClientsCount { get; set; }

        //public void UpdateNeedProofOfLifeClientsCount(ccEntities db)
        //{
        //    var NeedProofOfLifeClients = db.CC_Agency_Portal_Paneem;

        //    NeedProofOfLifeClientsCount = NeedProofOfLifeClients.Count();

        //}

        #region Filter Values
        public int? AgencyGroupId { get; set; }
        public int? AgencyId { get; set; }
        public int? RegionId { get; set; }
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? ApprovalStatusId { get; set; }
        public int? Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        string _nationalId;

        public string NationalId
        {
            get { return _nationalId; }
            set { _nationalId = value == null ? null : value.Trim(); }
        }

        public bool? Active { get; set; }

        public bool AustrianEligible { get; set; }
        public bool RomanianEligible { get; set; }
    //    public bool IsraelCaseManagement { get; set; }

        public bool SC { get; set; }
        public bool DCC { get; set; }

        public bool GGReportedOnly { get; set; }

        public int? BMFViewOverrideClients { get; set; }

        public DateTime? CreateDateFrom { get; set; }
        public DateTime? CreateDateTo { get; set; }

        public string ExportOption { get; set; }

        public bool HcWaitlistOnly { get; set; }

        public bool OtherWaitlistOnly { get; set; }

        public bool CFSOnly { get; set; }

        #endregion


        public static IQueryable<CC.Data.Client> GetClients(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            var filtered = db.Clients.Where(permissions.ClientsFilter);

            if (param.AgencyId.HasValue)
            {
                filtered = filtered.Where(f => f.AgencyId == param.AgencyId.Value);
            }
            if (param.AgencyGroupId.HasValue)
            {
                filtered = filtered.Where(f => f.Agency.GroupId == param.AgencyGroupId.Value);
            }
            if (param.RegionId.HasValue)
            {
                if (param.RegionId == 1)//ROW
                { filtered = filtered.Where(f => f.Agency.AgencyGroup.Country.RegionId == 3 || f.Agency.AgencyGroup.Country.RegionId == 4 || f.Agency.AgencyGroup.Country.RegionId == 5 || f.Agency.AgencyGroup.Country.RegionId == 6 || f.Agency.AgencyGroup.Country.RegionId == 7); }
                else
                {
                    filtered = filtered.Where(f => f.Agency.AgencyGroup.Country.RegionId == param.RegionId.Value);
                }
            }
            if (param.CountryId.HasValue)
            {
                filtered = filtered.Where(f => f.Agency.AgencyGroup.CountryId == param.CountryId.Value);
            }
            if (param.StateId.HasValue)
            {
                filtered = filtered.Where(f => f.Agency.AgencyGroup.StateId == param.StateId.Value);
            }
            if (param.ApprovalStatusId.HasValue)
            {
                filtered = filtered.Where(f => f.ApprovalStatusId == param.ApprovalStatusId);
            }
            if (!string.IsNullOrWhiteSpace(param.FirstName))
            {
                filtered = filtered.Where(f => f.FirstName.Contains(param.FirstName.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(param.LastName))
            {
                filtered = filtered.Where(f => f.LastName.Contains(param.LastName.Trim()));
            }
            if (param.Id.HasValue)
            {
                filtered = filtered.Where(f => f.Id == param.Id);
            }
            if (!string.IsNullOrWhiteSpace(param.NationalId))
            {
                filtered = filtered.Where(f => f.NationalId == param.NationalId);
            }
            if (param.Active.HasValue)
            {
                if (param.Active.Value)
                {
                    filtered = filtered.Where(c => (c.DeceasedDate == null && c.LeaveDate == null && c.LeaveReasonId == null));
                }
                else
                {
                    filtered = filtered.Where(c => !(c.DeceasedDate == null && c.LeaveDate == null && c.LeaveReasonId == null));
                }
            }
            if (param.AustrianEligible && permissions.User.RoleId != 128)
            {
                filtered = filtered.Where(f => f.AustrianEligible == true);
            }

            if (param.RomanianEligible && permissions.User.RoleId != 128)
            {
                filtered = filtered.Where(f => f.RomanianEligible == true);
            }
            //if (param.IsraelCaseManagement && permissions.User.RoleId != 128)
            //{
            //    filtered = filtered.Where(f => f.Agency.AgencyGroup.IsraelCaseManagement == true);
            //}
            if (param.SC)
            {
                filtered = filtered.Where(f => f.SC_Client == true);
            }
            if (param.DCC)
            {
                filtered = filtered.Where(f => f.DCC_Client == true);
            }
            if (param.GGReportedOnly)
            {
                //     filtered = filtered.Where(f => (f.GGReportedCount > 0 || f.GGReportedCount != null) || f.BMFViewOverride == param.BMFViewOverrideClients.Value);
                filtered = filtered.Where(f => (f.GGReportedCount != null && f.GGReportedCount > 0) || f.BMFViewOverride == 1);
            }
            //if (param.GGReportedOnly && param.BMFViewOverride == null)
            //{
            //    filtered = filtered.Where(f => f.GGReportedCount > 0);
            //}
            if (param.CreateDateFrom.HasValue)
            {
                filtered = filtered.Where(f => f.CreatedAt >= param.CreateDateFrom);
            }
            if (param.CreateDateTo.HasValue)
            {
                filtered = filtered.Where(f => f.CreatedAt <= param.CreateDateTo);
            }
            if (param.HcWaitlistOnly)
            {
                filtered = filtered.Where(f => f.HomecareWaitlist);
            }
            if (param.OtherWaitlistOnly)
            {
                filtered = filtered.Where(f => f.OtherServicesWaitlist);
            }

            if (param.CFSOnly)
            {
                var now = DateTime.Now;
                var currentCfsClientIds = db.CfsRows
                    .Where(r => r.StartDate <= now && (r.EndDate == null || r.EndDate > now))
                    .Select(r => r.ClientId)
                    .Distinct();

                filtered = filtered.Where(x => currentCfsClientIds.Contains(x.Id));
            }
            //if (permissions.User.RoleId != 128)
            // {
            return filtered;
            // }
            // else
            // {
            // return filtered.Select(c => GetClients
            // {
            //ORGID = c.MasterId,
            //Agency = c.Agency.Name,
            //   FirstName = c.FirstName,
            //   LastName = c.LastName
            // M/dleName = c.MiddleName,
            // OtherFirstName = c.OtherFirstName,
            // OtherLastName = c.OtherLastName,
            // PreviousFirstName = c.PreviousFirstName,
            // PreviousLastName = c.PreviousLastName,
            //   Address = c.Address,
            //  City = c.City,
            //  ZIP = c.ZIP,
            //State = c.State,
            // CountryName = c.CountryName,
            //  BirthDate = c.BirthDate,
            // Otherdateofbirth = c.Otherdateofbirth,
            //BirthCity = c.BirthCity,
            // BirthCountry = c.BirthCountry,
            // IDType = c.IDType,
            // OtherIDcard = c.OtherIDcard,
            // OtherIDtype = c.OtherIDtype,
            //GovernmentIssuedID = c.GovernmentIssuedID,
            //  DeceasedDate = c.DeceasedDate,
            //  LeaveDate = c.LeaveDate,
            //  JoinDate = c.JoinDate,
            // LeaveReason = c.LeaveReason,
            //  Remarks = c.Remarks,
            //  IncomeCriteriaComplied = c.IncomeCriteriaComplied,
            // Gender = c.Gender
            //   });

            // }
        }


        // }

        //}


        public static IQueryable<ClientsListEntry> GetClientsList(CC.Data.Services.IPermissionsBase permissions, CC.Data.ccEntities db, ClientsListDataTableModel param)
        {
            var q = from c in GetClients(db, permissions, param)
                    let curfl = c.FunctionalityScores.OrderByDescending(s => s.StartDate).Where(s => s.StartDate < DateTime.Now).Select(s => s.FunctionalityLevel).FirstOrDefault()
                    let CurGovHcHours = c.GovHcHours1.Where(a => a.StartDate < DateTime.Now).OrderByDescending(a => a.StartDate).Select(a => (decimal?)a.Value).FirstOrDefault()
                    let CurUnmetNeeds = c.UnmetNeeds1.Where(a => a.StartDate < DateTime.Now).OrderByDescending(a => a.StartDate).FirstOrDefault()
                    let CurGFHours = c.GrandfatherHours.Where(a => a.StartDate < DateTime.Now).OrderByDescending(a => a.StartDate).Select(a => (decimal?)a.Value).FirstOrDefault()
                    let BirthCountry = c.BirthCountryId == null ? null : db.BirthCountries.Where(p => p.Id == c.BirthCountryId).FirstOrDefault()
                    let BMFViewOverr = c.BMFViewOverride == 1 //? true : false
                    let CurHcCap = db.HcCapsTableRaw_2024 //db.HcCapsTableRaw_2022 //db.HcCapsTableRaws
                                .Where(cap => cap.ClientId == c.Id)
                                .Where(cap => cap.StartDate <= DateTime.Now)
                                .Where(cap => cap.EndDate == null || cap.EndDate > DateTime.Now)
                                .OrderByDescending(cap => cap.StartDate)
                                .Select(cap => cap.HcCap)
                                .FirstOrDefault()
                    select new ClientsListEntry
                    {
                        FirstName = c.FirstName,
                        LastName = c.LastName,
                        Id = c.Id,
                        NationalId = c.NationalId,
                        JoinDate = c.JoinDate,
                        Address = c.Address,
                        City = c.City,
                        Phone = c.Phone,
                        BirthCountry = BirthCountry.Name,
                        BirthDate = c.BirthDate,

                        ApprovalStatusId = c.ApprovalStatusId,
                        AgencyId = c.AgencyId,
                        AgencyGroupId = c.Agency.AgencyGroup.Id,

                        AgencyName = c.Agency.Name,
                        AgencyGroupName = c.Agency.AgencyGroup.DisplayName,
                        AgencyRegionName = c.Agency.AgencyGroup.Country.Region.Name,

                        ApprovalStatusName = c.ApprovalStatus.Name,
                        GfHours = CurGFHours,

                        FunctionalityLevelName = curfl.Name,
                        CurFuncHcHours = (int?)curfl.HcHoursLimit,
                        SubstractGovHcHours = (bool?)curfl.SubstractGovHours,
                        CurGovHcHours = CurGovHcHours,
                        AllowedHcHours = CurHcCap,


                        InternalId = c.InternalId,
                        MasterId = c.MasterId,
                        UploadDate = c.CreatedAt,
                        Active = c.DeceasedDate == null && c.LeaveDate == null && c.LeaveReasonId == null,
                        AustrianEligible = c.AustrianEligible,
                        RomanianEligible = c.RomanianEligible,
                     //   IsraelCaseManagement = c.Agency.AgencyGroup.IsraelCaseManagement == true,
                        GGReportedOnly = (c.GGReportedCount != null) && (c.GGReportedCount > 0) || (c.BMFViewOverride == 1),
                        //GGReportedOnly = c.BMFViewOverride != 0,
                        UnmetNeedsStartDate = CurUnmetNeeds.StartDate,
                        UnmetNeedsValue = CurUnmetNeeds.WeeklyHours,
                        BMFViewOverride = BMFViewOverr
                    };



            return q;
        }
        public static IEnumerable<BegExportModel> GetBegExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            var filtered = GetClients(db, permissions, param);
            return filtered.Select(c => new BegExportModel
            {
                Id = c.Id,
                AgencyId = c.AgencyId,
                AgencyName = c.Agency.Name,
                FundStatusName = c.FundStatus.Name,
                ApprovalStatusName = c.ApprovalStatus.Name,
                CompensationProgramName = c.CompensationProgramName,
                Email = c.Email,
                AddCompName = c.AddCompName,
                AddCompRegNum = c.AddCompId,
                LastName = c.LastName,
                FirstName = c.FirstName,
                PrevLastName = c.PrevLastName,
                PrevFirstName = c.PrevFirstName,
                OtherLastName = c.OtherLastName,
                AuthorizedContactName = c.AuthorizedContactName,
                AuthorizedContactRelation = c.AuthorizedContactRelation,
                AuthorizedContactEmail = c.AuthorizedContactEmail,
                PobCity = c.PobCity,
                BirthCountryName = c.BirthCountry.Name,
                BirthDate = c.BirthDate,
                OtherBirthDate = c.OtherDob,
                Address = c.Address,
                City = c.City,
                Zip = c.ZIP,
                StateCode = c.State.Code,
                CountryCode = c.Country.Code,
            });
        }
        public static IEnumerable<ClientsExportModel> GetExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            var now = DateTime.Now;
            if (permissions.User.RoleId != 128) //not BMF
            {
                var filtered = from a in GetClients(db, permissions, param)
                               join c in db.viewClientDetails on a.Id equals c.CCID
                               //join  d in db.HcCapsTableRaws on c.CCID equals d.ClientId
                               // where d.EndDate ==null
                               let CurHcCap = db.HcCapsTableRaw_2024 //db.HcCapsTableRaw_2022//.HcCapsTableRaws
                                     .Where(cap => cap.ClientId == c.CCID)
                                     .Where(cap => cap.StartDate <= DateTime.Now)
                                     .Where(cap => cap.EndDate == null || cap.EndDate > DateTime.Now)
                                     .OrderByDescending(cap => cap.StartDate)
                                     .Select(cap => cap.HcCap)
                                     .FirstOrDefault()

                               // let DAFId = db.Dafs
                               //   .Where(dafid => dafid.ClientId == c.CCID)
                               // .Select(dafid => dafid.Id)
                               // .FirstOrDefault()

                               select new ClientsExportModel
                               {
                                   InternalAgencyID = c.InternalAgencyID,
                                   ORGID = c.ORGID,
                                   Agency = c.Agency,
                                   FirstName = c.FirstName,
                                   LastName = c.LastName,
                                   MiddleName = c.MiddleName,
                                   OtherFirstName = c.OtherFirstName,
                                   OtherLastName = c.OtherLastName,
                                   AuthorizedContactName = c.AuthorizedContactName,
                                   AuthorizedContactRelation = c.AuthorizedContactRelation,
                                   AuthorizedContactEmail = c.AuthorizedContactEmail,
                                   PreviousFirstName = c.PreviousFirstName,
                                   PreviousLastName = c.PreviousLastName,
                                   Address = c.Address,
                                   City = c.City,
                                   ZIP = c.ZIP,
                                   State = c.State,
                                   CountryName = c.CountryName,
                                   BirthDate = c.BirthDate,
                                   Otherdateofbirth = c.Otherdateofbirth,
                                   BirthCity = c.BirthCity,
                                   BirthCountry = c.BirthCountry,
                                   IDType = c.IDType,
                                   OtherIDcard = c.OtherIDcard,
                                   OtherIDtype = c.OtherIDtype,
                                   GovernmentIssuedID = c.GovernmentIssuedID,
                                   DeceasedDate = c.DeceasedDate,
                                   LeaveDate = c.LeaveDate,
                                   JoinDate = c.JoinDate,
                                   LeaveReason = c.LeaveReason,
                                   Remarks = c.Remarks,
                                   IncomeCriteriaComplied = c.IncomeCriteriaComplied,
                                   Gender = c.Gender == (int)Client.Genders.Female ? "Female" : c.Gender == (int)Client.Genders.Male ? "Male" : "",
                                   CCID = c.CCID,
                                   MasterId = c.MasterId,
                                   CreateDate = c.CreatedAt,
                                   FunctionalityLevelName = c.FunctionalityLevelName,
                                   //HCHours = d.HcCap,
                                   //HCHours = c.HcHours,
                                   HCHours = CurHcCap == null ? 0 : CurHcCap,
                                   GrandfatheredHours = c.GrandfatheredHours,
                                   GFStartDate = c.GFStartDate,
                                   GFType = c.GFType,
                                   ApprovalStatus = c.ApprovalStatus,
                                   NaziPersecutionDetails = c.NaziPersecutionDetails,
                                   CompensationProgram = c.CompensationProgram,
                                   HomecareEligibilityStartDate = c.HomecareEligibilityStartDate,
                                   //inclusive end date is desired here
                                   HomecareEligibilityEndDate = c.HomecareEligibilityEndDate,
                                   GovtHChours = c.GovtHChours,
                                   GovtHChoursStartDate = c.GovtHChoursStartDate,
                                   DiagnosticScore = c.DiagnosticScore,
                                   HighestStartDateofDiagnosticScore = c.HighestStartDateofDiagnosticScore,
                                   Deceased = (c.DeceasedDate != null) ? true : false,
                                   Otheraddress = c.Otheraddress,
                                   PreviousaddressinIsrael = c.PreviousaddressinIsrael,
                                   Phone = c.Phone,
                                   AustrianEligible = c.AustrianEligible,
                                   RomanianEligible = c.RomanianEligible,
                                 //  IsraelCaseManagement = a.Agency.AgencyGroup.IsraelCaseManagement,  //c.Agency..IsraelCaseManagement == true ? "Yes" : "No",
                                   GGReportedOnly = c.GGReportedCount != null && c.GGReportedCount > 0 ? "Yes" : "No",
                                   UnmetNeedsStartDate = c.UnmetNeedsStartDate,
                                   UnmetNeedsValue = c.UnmetNeedsValue,
                                   HomecareApprovalStatusName = c.HomecareApprovalStatusName,
                                   AppearedAtLeastOnce = c.AppearedAtLeastOnce == true ? "Yes" : "No",
                                   IsCeefRecipient = c.IsCeefRecipient ? "Yes" : "No",
                                   CeefId = c.CeefId,
                                   HomecareWaitlist = c.HomecareWaitlist ? "Yes" : "No",
                                   UnableToSign = c.UnableToSign ? "Yes" : "No",
                                   // NursingHome = c.NursingHome ? "Yes" : "No",
                                   NursingStartDate = c.NursingStartDate,
                                   NursingEndDate = c.NursingEndDate,
                                   AssistedLiving = c.AssistedLiving ? "Yes" : "No",
                                   OtherServicesWaitlist = c.OtherServicesWaitlist ? "Yes" : "No",
                                   MAFDate = c.MAFDate,
                                   MAF105Date = c.MAF105Date,

                                   //   HAS2Date = c.Has2Date,
                                   //HomeCareEntitled = c.HomecareEligibilityEndDate == null || c.HomecareEligibilityEndDate > now ? "Yes" : "No",
                                   HomeCareEntitled = c.HomecareEligibilityStartDate < now && (c.HomecareEligibilityEndDate == null || c.HomecareEligibilityEndDate > now) && c.GovtHChours.HasValue ? "Yes" : "No",
                                   CommPrefs = c.CommPrefs,
                                   CareReceivedVia = c.CareReceivedVia
                                  
                                   // DAFID = DAFId == null ? 0 : DAFId

                               };

                return filtered;
            }

            else
            {
                var filtered = from a in GetClients(db, permissions, param)
                               join c in db.viewClientDetails on a.Id equals c.CCID
                               //join  d in db.HcCapsTableRaws on c.CCID equals d.ClientId
                               // where d.EndDate ==null
                               let CurHcCap = db.HcCapsTableRaws
                                     .Where(cap => cap.ClientId == c.CCID)
                                     .Where(cap => cap.StartDate <= DateTime.Now)
                                     .Where(cap => cap.EndDate == null || cap.EndDate > DateTime.Now)
                                     .OrderByDescending(cap => cap.StartDate)
                                     .Select(cap => cap.HcCap)
                                     .FirstOrDefault()

                               select new ClientsExportModel
                               {
                                   InternalAgencyID = c.InternalAgencyID,
                                   ORGID = c.ORGID,
                                   Agency = c.Agency,
                                   FirstName = c.FirstName,
                                   LastName = c.LastName,
                                   MiddleName = c.MiddleName,
                                   OtherFirstName = c.OtherFirstName,
                                   OtherLastName = c.OtherLastName,
                                   AuthorizedContactName = c.AuthorizedContactName,
                                   AuthorizedContactRelation = c.AuthorizedContactRelation,
                                   AuthorizedContactEmail = c.AuthorizedContactEmail,
                                   PreviousFirstName = c.PreviousFirstName,
                                   PreviousLastName = c.PreviousLastName,
                                   Address = c.Address,
                                   City = c.City,
                                   ZIP = c.ZIP,
                                   State = c.State,
                                   CountryName = c.CountryName,
                                   BirthDate = c.BirthDate,
                                   Otherdateofbirth = c.Otherdateofbirth,
                                   BirthCity = c.BirthCity,
                                   BirthCountry = c.BirthCountry,
                                   IDType = c.IDType,
                                   OtherIDcard = c.OtherIDcard,
                                   OtherIDtype = c.OtherIDtype,
                                   GovernmentIssuedID = c.GovernmentIssuedID,
                                   DeceasedDate = c.DeceasedDate,
                                   LeaveDate = c.LeaveDate,
                                   JoinDate = c.JoinDate,
                                   LeaveReason = c.LeaveReason,
                                   Remarks = c.Remarks,
                                   IncomeCriteriaComplied = c.IncomeCriteriaComplied,
                                   Gender = c.Gender == (int)Client.Genders.Female ? "Female" : c.Gender == (int)Client.Genders.Male ? "Male" : "",
                                   CCID = c.CCID,
                                   // MasterId = c.MasterId,
                                   CreateDate = c.CreatedAt,
                                   FunctionalityLevelName = c.FunctionalityLevelName,
                                   //HCHours = d.HcCap,
                                   //HCHours = c.HcHours,
                                   HCHours = CurHcCap == null ? 0 : CurHcCap,
                                   GrandfatheredHours = c.GrandfatheredHours,
                                   GFStartDate = c.GFStartDate,
                                   GFType = c.GFType,
                                   ApprovalStatus = c.ApprovalStatus,
                                   NaziPersecutionDetails = c.NaziPersecutionDetails,
                                   CompensationProgram = c.CompensationProgram,
                                   HomecareEligibilityStartDate = c.HomecareEligibilityStartDate,
                                   //inclusive end date is desired here
                                   HomecareEligibilityEndDate = c.HomecareEligibilityEndDate,
                                   GovtHChours = c.GovtHChours,
                                   GovtHChoursStartDate = c.GovtHChoursStartDate,
                                   DiagnosticScore = c.DiagnosticScore,
                                   HighestStartDateofDiagnosticScore = c.HighestStartDateofDiagnosticScore,
                                   Deceased = (c.DeceasedDate != null) ? true : false,
                                   Otheraddress = c.Otheraddress,
                                   PreviousaddressinIsrael = c.PreviousaddressinIsrael,
                                   Phone = c.Phone,
                                   AustrianEligible = c.AustrianEligible,
                                   RomanianEligible = c.RomanianEligible,
                                 //  IsraelCaseManagement = a.Agency.AgencyGroup.IsraelCaseManagement,
                                   GGReportedOnly = c.GGReportedCount != null && c.GGReportedCount > 0 ? "Yes" : "No",
                                   //GGReportedOnly = c.GGReportedCount != null && c.GGReportedCount > 0 ? "Yes" : "No",
                                   UnmetNeedsStartDate = c.UnmetNeedsStartDate,
                                   UnmetNeedsValue = c.UnmetNeedsValue,
                                   HomecareApprovalStatusName = c.HomecareApprovalStatusName,
                                   AppearedAtLeastOnce = c.AppearedAtLeastOnce == true ? "Yes" : "No",
                                   IsCeefRecipient = c.IsCeefRecipient ? "Yes" : "No",
                                   CeefId = c.CeefId,
                                   HomecareWaitlist = c.HomecareWaitlist ? "Yes" : "No",
                                   UnableToSign = c.UnableToSign ? "Yes" : "No",
                                   //NursingHome = c.NursingHome ? "Yes" : "No",
                                   NursingStartDate = c.NursingStartDate,
                                   NursingEndDate = c.NursingEndDate,
                                   AssistedLiving = c.AssistedLiving ? "Yes" : "No",
                                   OtherServicesWaitlist = c.OtherServicesWaitlist ? "Yes" : "No",
                                   MAFDate = c.MAFDate,
                                   MAF105Date = c.MAF105Date,
                                   //   HAS2Date = c.Has2Date,
                                   //  HomeCareEntitled = c.HomecareEligibilityStartDate < now && (c.HomecareEligibilityEndDate == null || c.HomecareEligibilityEndDate > now) && c.GovtHChours.HasValue && c.CareReceivedId.HasValue ? "Yes" : "No",
                                   HomeCareEntitled = c.HomecareEligibilityStartDate < now && (c.HomecareEligibilityEndDate == null || c.HomecareEligibilityEndDate > now) && c.GovtHChours.HasValue ? "Yes" : "No",
                                   CommPrefs = c.CommPrefs,
                                   CareReceivedVia = c.CareReceivedVia

                               };

                return filtered;

            }

        }
        public static IEnumerable<DuplicateExportModel> GetDuplicateExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            var clients = GetClients(db, permissions, param);
            var filtered = clients.Where(f => f.MasterId != null).Select(c => new { c.MasterId });
            var result = (from c in clients
                          join f in filtered on (c.MasterIdClcd) equals f.MasterId
                          select new DuplicateExportModel
                          {
                              Id = c.Id,
                              AgencyName = c.Agency.Name,
                              MasterId = c.MasterId != null ? c.MasterId : c.Id
                          }).Distinct();
            return result;
        }

        public static IEnumerable<EligibilityPeriodsExportModel> GetEligibilityPeriodsExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            var filtered = (from c in GetClients(db, permissions, param)
                            join ep in db.HomeCareEntitledPeriods on c.Id equals ep.ClientId
                            select new EligibilityPeriodsExportModel
                            {
                                Id = c.Id,
                                StartDate = ep.StartDate,
                                EndDate = ep.EndDate
                            }).OrderBy(f => f.Id).ThenBy(f => f.StartDate).ToList();
            return filtered.Select(f => new EligibilityPeriodsExportModel
            {
                Id = f.Id,
                StartDate = f.StartDate,
                EndDate = f.EndDate.HasValue ? f.EndDate.Value.AddDays(-1) : f.EndDate
            });
        }

        public static IEnumerable<FunctionalityScoresExportModel> GetFunctionalityScoresExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            return (from c in GetClients(db, permissions, param)
                    join fs in db.FunctionalityScores on c.Id equals fs.ClientId
                    // join d in db.Dafs on fs.Id equals d.FunctionalityScoreId
                    // join fs in db.FunctionalityScores on d.FunctionalityScoreId equals fs.Id
                    // join d in db.viewClientDetails on c.Id equals d.CCID
                    //join d in db.Dafs on fs.Id equals d.FunctionalityScoreId //c.Id equals d.ClientId and d.FunctionalityScoreId equals fs.
                    let DAFId = db.Dafs
                                  .Where(dafid => dafid.ClientId == c.Id) //d.CCID) //c.Id)
                                  .Where(dafid => dafid.FunctionalityScoreId == fs.Id)
                                   // .Where(dafid => dafid.Id != 0)
                                   .Select(dafid => dafid.Id)
                                   .FirstOrDefault()

                    select new FunctionalityScoresExportModel
                    {
                        Id = c.Id,
                        DiagnosticScore = fs.DiagnosticScore,
                        StartDate = fs.StartDate,
                        FunctionalityLevelName = fs.FunctionalityLevel.Name,
                        DAFID = DAFId == null ? 0 : DAFId // : DAFId //d.Id  
                    }).OrderBy(f => f.Id).ThenBy(f => f.StartDate);
        }

        public static IEnumerable<ApprovalStatusChangesExportModel> GetApprovalStatusChangesExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            var q = (from c in GetClients(db, permissions, param)
                     join h in db.Histories.Where(f => f.TableName == "Clients" && f.FieldName == "ApprovalStatusId") on c.Id equals h.ReferenceId
                     select new
                     {
                         ClientId = c.Id,
                         ApprovalStatusId = h.NewValue,
                         ApprovalStatusDate = h.UpdateDate
                     }).ToList();
            List<tempApprovalStatus> tempList = new List<tempApprovalStatus>();
            foreach (var item in q)
            {
                int apsId;
                int.TryParse(item.ApprovalStatusId, out apsId);
                tempList.Add(new tempApprovalStatus { ClientId = item.ClientId, ApprovalStatusId = apsId, ApprovalStatusDate = item.ApprovalStatusDate });
            }
            return (from a in tempList
                    join aps in db.ApprovalStatuses on a.ApprovalStatusId equals aps.Id
                    select new ApprovalStatusChangesExportModel
                    {
                        ClientId = a.ClientId,
                        ApprovalStatusName = aps.Name,
                        ApprovalStatusDate = a.ApprovalStatusDate
                    }).OrderBy(f => f.ClientId);
        }

        public static IEnumerable<UnmetNeedsOtherExportModel> GetUnmetNeedsOtherExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            return from c in GetClients(db, permissions, param)
                   join uno in db.UnmetNeedsOthers on c.Id equals uno.ClientId
                   select new UnmetNeedsOtherExportModel
                   {
                       ClientId = c.Id,
                       ServiceType = uno.ServiceType.Name,
                       ServiceTypeImportId = uno.ServiceType.ServiceTypeImportId ?? uno.ServiceTypeId,
                       Amount = uno.Amount,
                       CUR = uno.CurrencyId,
                       AgencyGroupId = c.Agency.GroupId,
                       AgencyId = c.AgencyId
                   };

        }

        public static IEnumerable<GovHcHoursExportModel> GetGovHcHoursExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            return (from c in GetClients(db, permissions, param)
                    join gh in db.GovHcHours on c.Id equals gh.ClientId
                    select new GovHcHoursExportModel
                    {
                        ClientId = c.Id,
                        StartDate = gh.StartDate,
                        Value = gh.Value
                    }).OrderBy(f => f.ClientId);

        }
        public static IEnumerable<LeaveEntriesExportModel> LeaveEntriesExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            var q = (from c in GetClients(db, permissions, param)
                     join h in db.Histories on c.Id equals h.ReferenceId
                     where h.TableName == "Clients" && h.FieldName == "LeaveDate"
                     join hl in db.Histories on c.Id equals hl.ReferenceId
                     where hl.TableName == "Clients" && hl.FieldName == "LeaveReasonId" && hl.UpdateDate == h.UpdateDate
                     where h.NewValue != null && hl.NewValue != null
                     select new LeaveEntriesExportModel
                     {
                         ClientId = c.Id,
                         LeaveDate = h.NewValue,
                         LeaveReason = hl.NewValue,
                     }).OrderBy(f => f.ClientId).ToList();

            DateTime tempDate;
            int templrid;
            return (from item in q
                    select new LeaveEntriesExportModel
                    {
                        ClientId = item.ClientId,
                        LeaveDate = DateTime.TryParseExact(item.LeaveDate, "M/d/yyyy h:mm:ss tt", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out tempDate) ? tempDate.ToString("dd MMM yyyy") : "",
                        LeaveReason = int.TryParse(item.LeaveReason, out templrid) && db.LeaveReasons.Any(f => f.Id == templrid) ? db.LeaveReasons.FirstOrDefault(f => f.Id == templrid).Name : ""
                    });
        }
        public static IEnumerable<HASExportModel> HASExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            return (from c in GetClients(db, permissions, param)
                    join has in db.ClientHcStatuses on c.Id equals has.ClientId
                    select new HASExportModel
                    {
                        ClientId = c.Id,
                        StatusDate = has.StartDate,
                        FundStatus = has.FundStatusId.HasValue != null ? has.FundStatus.Name : "N/A",
                        ApprovalStatus = has.ApprovalStatusId.HasValue != null ? has.ApprovalStatus.Name : "N/A",
                        HCStatus = has.HcStatusId
                    }).OrderBy(f => f.ClientId);

        }

        public static IEnumerable<DCCExportModel> DCCExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            return (from c in GetClients(db, permissions, param)
                    join dcc in db.DaysCentersReports on c.Id equals dcc.ClientId
                    select new DCCExportModel
                    {
                        ClientId = c.Id,
                        AgencyId = c.AgencyId,
                        AgencyName = c.Agency.Name,
                        DCC_VisitCost = dcc.VisitCost

                    }).OrderBy(f => f.ClientId).Distinct();


        }

        public static IEnumerable<BNFExportModel> BNFExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            return (from a in GetClients(db, permissions, param)
                    join c in db.viewClientDetails on a.Id equals c.CCID
                    select new BNFExportModel
                    {
                        
                        AgencyId = a.AgencyId,
                        AgencyName = a.Agency.Name,
                        ClientId = a.Id,
                        BNFApplicationSentDate = a.BNFApplicationSentDate,
                        BNFEligibleStartDate = a.BNFEligibleStartDate,
                        BNFEligibleEndDate = a.BNFEligibleEndDate,
                        BNFPaymentConfirmed = a.BNFPaymentConfirmed

                    }).OrderBy(f => f.ClientId).Distinct();


        }

        
        public static IEnumerable<SummaryExportModel> SummaryExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            var filtered = from c in GetClients(db, permissions, param)
                           join vc in db.viewClientDetails on c.Id equals vc.CCID
                           // join has in db.ClientHcStatuses on c.Id equals has.ClientId
                           //join fs in db.FunctionalityScores on c.Id equals fs.ClientId
                           let curfl = c.FunctionalityScores.OrderByDescending(s => s.StartDate).Where(s => s.StartDate < DateTime.Now).Select(s => s.FunctionalityLevel).FirstOrDefault()
                           let CurHcCap = db.HcCapsTableRaw_2024 //db.HcCapsTableRaw_2022 //db.HcCapsTableRaws
                                       .Where(cap => cap.ClientId == c.Id)
                                       .Where(cap => cap.StartDate <= DateTime.Now)
                                       .Where(cap => cap.EndDate == null || cap.EndDate > DateTime.Now)
                                       .OrderByDescending(cap => cap.StartDate)
                                       .Select(cap => cap.HcCap
                                       )
                                       .FirstOrDefault()
                           let CurGovHcHours = c.GovHcHours1.Where(a => a.StartDate < DateTime.Now).OrderByDescending(a => a.StartDate).Select(a => (decimal?)a.Value).FirstOrDefault()
                           let CurGFHours = c.GrandfatherHours.Where(a => a.StartDate < DateTime.Now).OrderByDescending(a => a.StartDate).Select(a => (decimal?)a.Value).FirstOrDefault()
                           let CurUnmetNeeds = c.UnmetNeeds1.Where(a => a.StartDate < DateTime.Now).OrderByDescending(a => a.StartDate).FirstOrDefault()
                           let hcep = db.HomeCareEntitledPeriods.Where(EligibDate => EligibDate.ClientId == c.Id).Select(EligibDate => EligibDate.StartDate).FirstOrDefault()
                           //let dafscore = c.FunctionalityScores.OrderByDescending(f => f.StartDate).FirstOrDefault()

                           // join dcc in db.DaysCentersReports on c.Id equals dcc.ClientId
                           select new SummaryExportModel
                           {
                               ClientId = c.Id,
                               MasterId = c.MasterId,
                               AgencyName = c.Agency.Name,
                               AgencyId = c.Agency.Id,
                               FirstName = c.FirstName,
                               LastName = c.LastName,
                               BirthDate = c.BirthDate,
                               Gender = c.Gender == 1 ? "Female" : "Male",
                               NationalTypeId = c.NationalIdType.Name,
                               NationalId = c.NationalId,
                               Address = c.Address,
                               City = c.City,
                               State = c.State.Name,
                               Zip = c.ZIP,
                               ResidenceCountry = c.Country.Name,
                               CountryofBirth = c.BirthCountry.Name,
                               JoinDate = c.JoinDate,
                               ApprovalStatusName = c.ApprovalStatus.Name,
                               EliglbilityStartDate = hcep == null ? default : hcep, //ep.StartDate,
                               LeaveDate = c.LeaveDate,
                               LeaveReason = c.LeaveReason.Name,
                               AllowedHcHours = CurHcCap,
                               HASLevel = vc.HomecareApprovalStatusName,
                               GovHours = CurGovHcHours,
                               DAFScore = vc.DiagnosticScore, //dafscore != null ? dafscore.DiagnosticScore : (decimal?)null, //fs.DiagnosticScore == null ? != null default : fs.DiagnosticScore,
                               DAFDate = vc.HighestStartDateofDiagnosticScore,//fs.StartDate != null ? fs.StartDate : default,
                               LegacyHours = CurGFHours,
                               UnmetNeedsValue = CurUnmetNeeds.WeeklyHours,
                               HomeCareWaitlist = c.HomecareWaitlist == true ? "Yes" : "No",
                           };
            return filtered;

            //        return (from c in GetClients(db, permissions, param)
            //               // join ep in db.HomeCareEntitledPeriods on c.Id equals ep.ClientId
            //                join has in db.ClientHcStatuses on c.Id equals has.ClientId
            //               join fs in db.FunctionalityScores.DefaultIfEmpty() on c.Id equals fs.ClientId
            //                let curfl = c.FunctionalityScores.OrderByDescending(s => s.StartDate).Where(s => s.StartDate < DateTime.Now).Select(s => s.FunctionalityLevel).FirstOrDefault()
            //                let CurHcCap = db.HcCapsTableRaw_2022 //db.HcCapsTableRaws
            //                            .Where(cap => cap.ClientId == c.Id)
            //                            .Where(cap => cap.StartDate <= DateTime.Now)
            //                            .Where(cap => cap.EndDate == null || cap.EndDate > DateTime.Now)
            //                            .OrderByDescending(cap => cap.StartDate)
            //                            .Select(cap => cap.HcCap
            //                            )
            //                            .FirstOrDefault()
            //                let CurGovHcHours = c.GovHcHours1.Where(a => a.StartDate < DateTime.Now).OrderByDescending(a => a.StartDate).Select(a => (decimal?)a.Value).FirstOrDefault()
            //                let CurGFHours = c.GrandfatherHours.Where(a => a.StartDate < DateTime.Now).OrderByDescending(a => a.StartDate).Select(a => (decimal?)a.Value).FirstOrDefault()
            //                let CurUnmetNeeds = c.UnmetNeeds1.Where(a => a.StartDate < DateTime.Now).OrderByDescending(a => a.StartDate).FirstOrDefault()
            //                let hcep = db.HomeCareEntitledPeriods.Where(EligibDate => EligibDate.ClientId ==c.Id).Select(EligibDate => EligibDate.StartDate).FirstOrDefault()
            //                // join dcc in db.DaysCentersReports on c.Id equals dcc.ClientId
            //                select new SummaryExportModel
            //                {
            //                    ClientId = c.Id,
            //                    MasterId = c.MasterId,
            //                    AgencyName = c.Agency.Name,
            //                    AgencyId = c.Agency.Id,
            //                    FirstName = c.FirstName,
            //                    LastName = c.LastName,
            //                    BirthDate = c.BirthDate,
            //                    Gender = c.Gender == 1 ? "Female" : "Male",
            //                    NationalTypeId = c.NationalIdType.Name,
            //                    NationalId = c.NationalId,
            //                    Address = c.Address,
            //                    City = c.City,
            //                    State = c.State.Name,
            //                    Zip = c.ZIP,
            //                    ResidenceCountry = c.Country.Name,
            //                    CountryofBirth = c.BirthCountry.Name,
            //                    JoinDate = c.JoinDate,  
            //                    ApprovalStatusName =  c.ApprovalStatus.Name,
            //                    EliglbilityStartDate = hcep == null?  default : hcep, //ep.StartDate,
            //                    LeaveDate = c.LeaveDate,
            //                    LeaveReason = c.LeaveReason.Name,
            //                    AllowedHcHours =  CurHcCap,
            //                    HASLevel = has.HcStatusId,
            //                    GovHours = CurGovHcHours,
            //                    DAFScore = fs.DiagnosticScore,
            //                    DAFDate = fs.StartDate,
            //                    LegacyHours = CurGFHours,
            //                    UnmetNeedsValue = CurUnmetNeeds.WeeklyHours,
            //                    HomeCareWaitlist = c.HomecareWaitlist == true ? "Yes" : "No",
            //                }).OrderBy(f => f.ClientId).Distinct();


        }

        public static IEnumerable<ClientsExportModel> CFSOnlyExportData(CC.Data.ccEntities db, CC.Data.Services.IPermissionsBase permissions, ClientsListDataTableModel param)
        {
            var now = DateTime.Now;

            // Get full export data (reuse the original function)
            var baseExport = GetExportData(db, permissions, param);

            // Build a query of client IDs that are CURRENTLY CFS
            var currentCfsClientIds = db.CfsRows
                .Where(r => r.StartDate <= now && (r.EndDate == null || r.EndDate > now))
                .Select(r => r.ClientId)
                .Distinct();

            // Filter the existing export data to only those clients
            if (baseExport is IQueryable<ClientsExportModel> q)
            {
                // stays server-side: generates an SQL EXISTS/IN filter
                return q.Where(x => currentCfsClientIds.Contains(x.CCID));
            }

            // fallback: if it’s already materialized, filter in memory
            var idSet = new HashSet<int>(currentCfsClientIds);
            return baseExport.Where(x => idSet.Contains(x.CCID));
        }
    }
}

    //}
//}

public class AgencyPortalDataProofOfLifePaneemTableRow
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }

    [Display(Name = "CC ID")]
    public int? ClientId { get; set; }

    [Display(Name = "Last Name")]
    public string LastName { get; set; }

    [Display(Name = "First Name")]
    public string FirstName { get; set; }

    [Display(Name = "Paneem Status")]
    public string PaneemStatus { get; set; }

    [Display(Name = "Paneem Post Code")]
    public string PaneemPostCode { get; set; }

    // [Display(Name = "Paneem Claim Type")]
    // public string PaneemClaimType { get; set; }

    [Display(Name = "Agency Name")]
    public string AgencyName { get; set; }


}

public class BNFClientsCheckTableRow
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }

    [Display(Name = "CC ID")]
    public int? ClientId { get; set; }

    [Display(Name = "Last Name")]
    public string LastName { get; set; }

    [Display(Name = "First Name")]
    public string FirstName { get; set; }

    

    [Display(Name = "Post Code")]
    public string PostCode { get; set; }

    // [Display(Name = "Paneem Claim Type")]
    // public string PaneemClaimType { get; set; }

    [Display(Name = "Agency Name")]
    public string AgencyName { get; set; }

    [Display(Name = "BNF Application Sent Date")]
    public DateTime? BNFApplicationSentDate { get; set; }

}

public class BNFConfirmedClientsRow
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }

    [Display(Name = "CC ID")]
    public int? ClientId { get; set; }

    [Display(Name = "Last Name")]
    public string LastName { get; set; }

    [Display(Name = "First Name")]
    public string FirstName { get; set; }



    [Display(Name = "Post Code")]
    public string PostCode { get; set; }

    // [Display(Name = "Paneem Claim Type")]
    // public string PaneemClaimType { get; set; }

    [Display(Name = "Agency Name")]
    public string AgencyName { get; set; }

    [Display(Name = "BNF Application Sent Date")]
    public DateTime? BNFApplicationSentDate { get; set; }

    [Display(Name = "BNF Eligible Start Date")]
    public DateTime? BNFEligibleStartDate { get; set; }

    [Display(Name = "BNF Payment Confirmedt Date")]
    public DateTime? BNFPaymentConfirmed { get; set; }
    
}

public class BNFApplicantsRow
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }

    [Display(Name = "CC ID")]
    public int? ClientId { get; set; }

    [Display(Name = "Last Name")]
    public string LastName { get; set; }

    [Display(Name = "First Name")]
    public string FirstName { get; set; }



    [Display(Name = "Post Code")]
    public string PostCode { get; set; }

    // [Display(Name = "Paneem Claim Type")]
    // public string PaneemClaimType { get; set; }

    [Display(Name = "Agency Name")]
    public string AgencyName { get; set; }

    [Display(Name = "BNF Application Sent Date")]
    public DateTime? BNFApplicationSentDate { get; set; }

    [Display(Name = "BNF Eligible Start Date")]
    public DateTime? BNFEligibleStartDate { get; set; }

    [Display(Name = "BNF Payment Confirmed Date")]
    public DateTime? BNFPaymentConfirmed { get; set; }

    



    [Display(Name = "New Client")]
    public string NewClient { get; set; }

}

public class BNFWithEndDateClientsRow
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }

    [Display(Name = "CC ID")]
    public int? ClientId { get; set; }

    [Display(Name = "Last Name")]
    public string LastName { get; set; }

    [Display(Name = "First Name")]
    public string FirstName { get; set; }



    [Display(Name = "Post Code")]
    public string PostCode { get; set; }

    // [Display(Name = "Paneem Claim Type")]
    // public string PaneemClaimType { get; set; }

    [Display(Name = "Agency Name")]
    public string AgencyName { get; set; }

    [Display(Name = "BNF Eligible End Date")]
    public DateTime? BNFEligibleEndDate { get; set; }

    //[Display(Name = "BNF Payment Confirmed Date")]
   // public DateTime? BNFPaymentConfirmed { get; set; }

    [Display(Name = "BNF End Date Reason")]
    public string BNFEndDateReason { get; set; }


   

}

public class BNFWithWithPaymentConfirmedDateClientsRow
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }

    [Display(Name = "CC ID")]
    public int? ClientId { get; set; }

    [Display(Name = "Last Name")]
    public string LastName { get; set; }

    [Display(Name = "First Name")]
    public string FirstName { get; set; }



    [Display(Name = "Post Code")]
    public string PostCode { get; set; }

    // [Display(Name = "Paneem Claim Type")]
    // public string PaneemClaimType { get; set; }

    [Display(Name = "Agency Name")]
    public string AgencyName { get; set; }

   // [Display(Name = "BNF Eligible End Date")]
   // public DateTime? BNFEligibleEndDate { get; set; }

    [Display(Name = "BNF Payment Confirmed Date")]
    public DateTime? BNFPaymentConfirmed { get; set; }

   // [Display(Name = "BNF End Date Reason")]
 //   public string BNFEndDateReason { get; set; }




}
public class RemoveFromBNFMailingClientsRow
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }

    [Display(Name = "CC ID")]
    public int? ClientId { get; set; }

    [Display(Name = "Last Name")]
    public string LastName { get; set; }

    [Display(Name = "First Name")]
    public string FirstName { get; set; }



  

    // [Display(Name = "Paneem Claim Type")]
    // public string PaneemClaimType { get; set; }

    [Display(Name = "Agency Name")]
    public string AgencyName { get; set; }

    [Display(Name = "Birth Date")]
    public DateTime? BirthDate { get; set; }

   

}

#region rowModels
public class BegExportModel
{
    [Display(Name = "ORG")]
    public int? AgencyId { get; set; }
    [Display(Name = "ORG NAME")]
    public string AgencyName { get; set; }
    [Display(Name = "CCID")]
    public int Id { get; set; }
    [Display(Name = "Fund Status")]
    public string FundStatusName { get; set; }
    [Display(Name = "Approval Status")]
    public string ApprovalStatusName { get; set; }
    [Display(Name = "Compensation program")]
    public string CompensationProgramName { get; set; }

    [Display(Name = "Email")]
    public string Email { get; set; }
    [Display(Name = "Name/s of any other compensation program/s")]
    public string AddCompName { get; set; }
    [Display(Name = "Registration number/s")]
    public string AddCompRegNum { get; set; }
    [Display(Name = "Last Name")]
    public string LastName { get; set; }
    [Display(Name = "First Name")]
    public string FirstName { get; set; }
    [Display(Name = "Previous Last Name")]
    public string PrevLastName { get; set; }
    [Display(Name = "Previous First Name")]
    public string PrevFirstName { get; set; }
    [Display(Name = "Other Last Name")]
    public string OtherLastName { get; set; }

    [Display(Name = "Authorized Contact Name")]
    public string AuthorizedContactName { get; set; }
    [Display(Name = "Authorized Contact Relation")]
    public string AuthorizedContactRelation { get; set; }

    [Display(Name = "Authorized Contact Email")]
    public string AuthorizedContactEmail { get; set; }
    [Display(Name = "Birth City")]
    public string PobCity { get; set; }
    [Display(Name = "Birth Country")]
    public string BirthCountryName { get; set; }
    [Display(Name = "Birth Date")]
    public DateTime? BirthDate { get; set; }
    [Display(Name = "Other Date of Birth")]
    public DateTime? OtherBirthDate { get; set; }
    [Display(Name = "Address")]
    public string Address { get; set; }
    [Display(Name = "City")]
    public string City { get; set; }
    [Display(Name = "State")]
    public string StateCode { get; set; }
    [Display(Name = "ZIP")]
    public string Zip { get; set; }
    [Display(Name = "Country")]
    public string CountryCode { get; set; }

    [Display(Name = "BNF Letter Sent Date")]
    public DateTime? BNFApplicationSentDate { get; set; }

    [Display(Name = "BNF Eligible Start Date")]
    public DateTime? BNFEligibleStartDate { get; set; }

    [Display(Name = "BNF Eligible End Date")]
    public DateTime? BNFEligibleEndDate { get; set; }

    [Display(Name = "BNF Payment Confirmed Date")]
    public DateTime? BNFPaymentConfirmed { get; set; }
}


//}

public class DuplicateExportModel
{
    [Display(Name = "CC ID")]
    public int Id { get; set; }
    [Display(Name = "Agency Name")]
    public string AgencyName { get; set; }
    [Display(Name = "Master Id")]
    public int? MasterId { get; set; }
}
public class ClientsListEntry
{
    [Display(Name = "Agency_Id")]
    [ScaffoldColumn(false)]
    public int? AgencyId { get; set; }

    [Display(Name = "BMF View Override")]
    public bool BMFViewOverride { get; set; }

    [Display(Name = "Kibbutz/Moshav")]
    public bool KibbutzMoshav { get; set; }

    [ScaffoldColumn(false)]
    public int? AgencyGroupId { get; set; }

    [Display(Name = "Agency_Name")]
    [ScaffoldColumn(false)]
    public string AgencyName { get; set; }

    [ScaffoldColumn(false)]
    public string AgencyRegionName { get; set; }

    [ScaffoldColumn(false)]
    public string AgencyGroupName { get; set; }

    [ScaffoldColumn(false)]
    [Display(Name = "Approval_Status_Id")]
    public int ApprovalStatusId { get; set; }

    [Display(Name = "First_Name")]
    public string FirstName { get; set; }

    [Display(Name = "Last_Name")]
    public string LastName { get; set; }

    [Display(Name = "CC_ID")]
    public int Id { get; set; }

    [Display(Name = "Gov_Id")]
    public string NationalId { get; set; }

    public DateTime JoinDate { get; set; }

    public string Address { get; set; }

    public string City { get; set; }

    public string Phone { get; set; }

    [Display(Name = " Birth_Country")]
    public string BirthCountry { get; set; }

    [Display(Name = "Birth_Date")]
    public DateTime? BirthDate { get; set; }

    [Display(Name = "Functionality_Level")]
    public string FunctionalityLevelName { get; set; }

    [Display(Name = "Approval_Status")]
    public string ApprovalStatusName { get; set; }

    [Display(Name = "Current_HomeCareHours")]
    public decimal? CurFuncHcHours { get; set; }

    [Display(Name = "GrandFathered_Hours")]
    public decimal? GfHours { get; set; }



    [Display(Name = "Agency Internal ID")]
    public string InternalId { get; set; }

    [Display(Name = "Client_Master_ID")]
    public int? MasterId { get; set; }

    [Display(Name = "Create Date")]
    public DateTime UploadDate { get; set; }

    public bool Active { get; set; }

    public decimal? CurGovHcHours { get; set; }

    public bool? SubstractGovHcHours { get; set; }

    public decimal? AllowedHcHours { get; set; }

    [Display(Name = "Austrian Eligible")]
    public bool AustrianEligible { get; set; }

    [Display(Name = "Romanian Eligible")]
    public bool RomanianEligible { get; set; }

   // [Display(Name = "Israel Case Management")]
  //  public bool IsraelCaseManagement { get; set; }

    [Display(Name = "GG Reported Only")]
    public bool GGReportedOnly { get; set; }

    public decimal? UnmetNeedsValue { get; set; }

    public DateTime? UnmetNeedsStartDate { get; set; }
}
public class EligibilityPeriodsExportModel
{
    [Display(Name = "CC_ID")]
    public int Id { get; set; }

    [Display(Name = "START_DATE")]
    public DateTime StartDate { get; set; }

    [Display(Name = "END_DATE")]
    public DateTime? EndDate { get; set; }
}
public class FunctionalityScoresExportModel
{
    [Display(Name = "CC_ID")]
    public int Id { get; set; }

    [Display(Name = "DIAGNOSTIC_SCORE")]
    public decimal DiagnosticScore { get; set; }

    [Display(Name = "FUNCTIONALITY_LEVEL")]
    public string FunctionalityLevelName { get; set; }

    [Display(Name = "START_DATE")]
    public DateTime StartDate { get; set; }

    [Display(Name = "DAF ID", Order = 68)]
    public int? DAFID { get; set; }

}
public class ApprovalStatusChangesExportModel
{
    [Display(Name = "CC ID")]
    public int ClientId { get; set; }

    [Display(Name = "Approval Status")]
    public string ApprovalStatusName { get; set; }

    [Display(Name = "Date")]
    public DateTime ApprovalStatusDate { get; set; }
}
public class tempApprovalStatus
{
    public int ClientId { get; set; }
    public int ApprovalStatusId { get; set; }
    public DateTime ApprovalStatusDate { get; set; }
}
public class UnmetNeedsOtherExportModel
{
    [Display(Name = "CC ID")]
    public int ClientId { get; set; }
    [Display(Name = "Service Type Name")]
    public string ServiceType { get; set; }
    [Display(Name = "Service Type Import Id")]
    public int ServiceTypeImportId { get; set; }
    [Display(Name = "Amount")]
    public decimal Amount { get; set; }
    [Display(Name = "Ser CUR")]
    public string CUR { get; set; }
    [Display(Name = "SER ID")]
    public int AgencyGroupId { get; set; }
    [Display(Name = "ORG ID")]
    public int AgencyId { get; set; }
}
public class GovHcHoursExportModel
{
    [Display(Name = "CC ID")]
    public int ClientId { get; set; }
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; }
    [Display(Name = "Value")]
    public decimal Value { get; set; }
}
public class LeaveEntriesExportModel
{
    [Display(Name = "CC ID")]
    public int ClientId { get; set; }
    [Display(Name = "Leave Date")]
    public string LeaveDate { get; set; }
    [Display(Name = "Leave Reason")]
    public string LeaveReason { get; set; }
}
public class HASExportModel : HASExportModelNoProgramField
{
    [Display(Name = "Fund Status", Order = 3)]
    public string FundStatus { get; set; }

}

public class DCCExportModel
{
    [Display(Name = "CC ID")]
    public int ClientId { get; set; }
    [Display(Name = "ORG ID")]
    public int? AgencyId { get; set; }
    [Display(Name = "ORG NAME")]
    public string AgencyName { get; set; }
    [Display(Name = "Cost Per Visit")]
    public decimal? DCC_VisitCost { get; set; }

}

public class BNFExportModel
{
    
   
    public int? AgencyId { get; set; }
    public string AgencyName { get; set; }

    [Display(Name = "CC ID")]
    public int ClientId { get; set; }

    [Display(Name = "BNF Letter Sent Date")]
    public DateTime? BNFApplicationSentDate { get; set; }

    [Display(Name = "BNF Eligible Start Date")]
    public DateTime? BNFEligibleStartDate { get; set; }

    [Display(Name = "BNF Eligible End Date")]
    public DateTime? BNFEligibleEndDate { get; set; }

    [Display(Name = "BNF Payment Confirmed Date")]
    public DateTime? BNFPaymentConfirmed { get; set; }
    

}

public class SummaryExportModel
{
    [Display(Name = "CC ID")]
    public int ClientId { get; set; }
    [Display(Name = "Master ID ")]
    public int? MasterId { get; set; }
    [Display(Name = "SER")]
    public string AgencyName { get; set; }
    [Display(Name = "ORG ID")]
    public int? AgencyId { get; set; }
    [Display(Name = "First_Name")]
    public string FirstName { get; set; }

    [Display(Name = "Last_Name")]
    public string LastName { get; set; }

    [Display(Name = "DOB")]
    public DateTime? BirthDate { get; set; }
    [Display(Name = "Gender")]
    public string Gender { get; set; }
    [Display(Name = "GovIDType")]
    public string NationalTypeId { get; set; }

    [Display(Name = "GovIssuedID")]
    public string NationalId { get; set; }
    [Display(Name = "Address")]
    public string Address { get; set; }
    [Display(Name = "City")]
    public string City { get; set; }


    [Display(Name = "State")]
    public string State { get; set; }
    [Display(Name = "Zip")]
    public string Zip { get; set; }
    [Display(Name = "CountryofResidnce")]
    public string ResidenceCountry { get; set; }
    [Display(Name = "CountryofBirth")]
    public string CountryofBirth { get; set; }
    [Display(Name = "JoinDate")]
    public DateTime JoinDate { get; set; }
    [Display(Name = "Approval_Status")]
    public string ApprovalStatusName { get; set; }
    [Display(Name = "EliglbilityStartDate")]
    public DateTime? EliglbilityStartDate { get; set; }
    [Display(Name = "LeaveDate")]
    public DateTime? LeaveDate { get; set; }
    [Display(Name = "LeaveReason")]
    public string LeaveReason { get; set; }
    [Display(Name = "Allowable HC (most recent)")]
    public decimal? AllowedHcHours { get; set; }
    [Display(Name = "HAS Level (most recent) ")]
    public string HASLevel { get; set; }
    [Display(Name = "GovHCHrs (most recent)")]
    public decimal? GovHours { get; set; }
    [Display(Name = "DAF Score (most recent)")]
    public decimal? DAFScore { get; set; }
    [Display(Name = "DAF Date (msot recent)")]
    public DateTime? DAFDate { get; set; }
    [Display(Name = "LegacyHours (most recent)")]
    public decimal? LegacyHours { get; set; }
    [Display(Name = "Unmet Needs (most recent) ")]
    public decimal? UnmetNeedsValue { get; set; }
    [Display(Name = "Homecare Waitlist (yes/no)")]
    public string HomeCareWaitlist { get; set; }
}

public class HASExportModelNoProgramField
{
    [Display(Name = "CC ID", Order = 1)]
    public int ClientId { get; set; }
    [Display(Name = "Approval Status Date", Order = 2)]
    public DateTime StatusDate { get; set; }
    [Display(Name = "JNV Status", Order = 4)]
    public string ApprovalStatus { get; set; }
    [Display(Name = "Homecare Approval Status", Order = 5)]
    public int? HCStatus { get; set; }
}
#endregion
public class LocalizedDisplayNameAttribute : DisplayNameAttribute
{

    public Type ResourceType { get; set; }
    public override string DisplayName
    {
        get
        {
            System.Resources.ResourceManager rm = new System.Resources.ResourceManager(this.ResourceType);
            return base.DisplayName;
        }
    }

}



//}