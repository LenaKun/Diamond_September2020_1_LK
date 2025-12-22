using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CsvHelper;
using CC.Data;
using System.Data.SqlClient;
using CC.Web.Helpers;
using System.ComponentModel.DataAnnotations;
using static CC.Web.Areas.Admin.Models.AppImportRowModel;

namespace CC.Web.Models


{
    public class RemoveFromBNFMailingUploadModel
    {
        //
        // GET: /RemoveFromBNFMailingUploadModel/
        public Guid id = Guid.NewGuid();
        public System.Web.HttpPostedFileBase file { get; set; }

        public virtual IEnumerable<string> GetCsvColumnNames()
        {
            return CsvHelper.CsvHelperExtenstions.ColumnHeaderNames<CsvMap>();
        }
        public void Import()
        {
            var csvConf = new CsvHelper.Configuration.CsvConfiguration()
            {
                IsStrictMode = true,
                IsCaseSensitive = false,
                SkipEmptyRecords = true,
            };

            csvConf.ClassMapping<CsvMap>();

            using (var csvReader = new CsvReader(new System.IO.StreamReader(file.InputStream), csvConf))
            {
                var records = csvReader.GetRecords<RemoveFromBNFMailing>();
                var data = records.Select((f, i) => new ImportRemoveFromBNFMailing
                {
                    RowIndex = i + 2,
                    ImportId = this.id,
                    ClientId = f.ClientId,
                    FirstName = f.FirstName,
                    LastName = f.LastName,
                    BirthDate = f.BirthDate,
                    AgencyId = f.AgencyId
                });

                string connectionString = ConnectionStringHelper.GetProviderConnectionString();


                using (var sqlBulkCopy = new System.Data.SqlClient.SqlBulkCopy(connectionString))
                {
                    sqlBulkCopy.DestinationTableName = "dbo.ImportRemoveFromBNFMailing";
                    sqlBulkCopy.ColumnMappings.Add("ImportId", "ImportId");
                    sqlBulkCopy.ColumnMappings.Add("RowIndex", "RowIndex");
                    sqlBulkCopy.ColumnMappings.Add("ClientId", "ClientId");
                    sqlBulkCopy.ColumnMappings.Add("FirstName", "FirstName");
                    sqlBulkCopy.ColumnMappings.Add("LastName", "LastName");
                    sqlBulkCopy.ColumnMappings.Add("BirthDate", "BirthDate");
                    sqlBulkCopy.ColumnMappings.Add("AgencyId", "AgencyId");
                    try
                    {
                        sqlBulkCopy.WriteToServer(idrf.GetReader(data));
                    }
                    catch
                    {
                        throw;
                    }

                }

            }
        }

        private class CsvMap : CsvHelper.Configuration.CsvClassMap<RemoveFromBNFMailing>
        {
            public CsvMap()
            {
                Map(f => f.ClientId).Name(CC.Data.Client.ccidColumnName);
                Map(f => f.FirstName).Name("FIRST_NAME").TypeConverter<NameRegexStringConverter>();
                Map(f => f.LastName).Name("LAST_NAME").TypeConverter<NameRegexStringConverter>();
                Map(f => f.BirthDate).Name("DOB").TypeConverter<InvariantDateTypeConverter>();
                Map(f => f.AgencyId).Name("ORG_ID").TypeConverter<AgencyIdTypeConverter>();
            }
        }
    }
    public class RemoveFromBNFMailingImportPreviewModel : System.ComponentModel.DataAnnotations.IValidatableObject
    {
        public Guid Id { get; set; }
        public CC.Data.Services.IPermissionsBase Permissions { get; set; }
        public ccEntities db { get; set; }




        public IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> Validate(System.ComponentModel.DataAnnotations.ValidationContext validationContext)
        {
            db.CommandTimeout = 1000;
            if (db != null && Permissions != null)
            {

                var q = RemoveFromBNFMailingImportPreviewDataModel.PreviewQuery(db, Permissions, Id);
                if (q.Count(f => f.RowErrors.Any == true) > 0)
                {
                    yield return new ValidationResult("One or more rows are invalid.");
                }
            }
        }
    }
            public class RemoveFromBNFMailingImportPreviewDataModel : jQueryDataTableParamModel
            {
                public Guid Id { get; set; }
                public CC.Data.Services.IPermissionsBase Permissions { get; set; }
                public static IQueryable<DataRow> PreviewQuery(ccEntities db, CC.Data.Services.IPermissionsBase Permissions, Guid Id)
                {
                    db.CommandTimeout = 1000;
                    var maxDate = DateTime.Now.Date;
                    var source =
                        from item in
                            (
                            from n in db.ImportRemoveFromBNFMailing
                            where n.ImportId == Id
                            join c in db.Clients.Where(Permissions.ClientsFilter) on n.ClientId equals c.Id into cg
                            join d in db.ImportRemoveFromBNFMailing.Where(f => f.ImportId == Id) on new { ClientId = n.ClientId} equals
                               new { ClientId = (int?)d.ClientId } into dg
                            from c in cg.DefaultIfEmpty()
                            join e in db.RemoveFromBNFMailing on
                               new { ClientId = n.ClientId } equals
                               new { ClientId = (int?)e.ClientId } into eg
                            from e in eg.DefaultIfEmpty()
                           
                            select new
                            {
                                RowIndex = n.RowIndex,
                                ClientId = n.ClientId,
                                FirstName = n.FirstName,
                                LastName = n.LastName,
                                BirthDate = n.BirthDate,
                                AgencyId = n.AgencyId,
                               
                                RowErrors = new
                                {
                                    ClientNotFound = c.Id == null,
                                    DuplicatesRowIndexes = dg.Where(f => f.RowIndex != n.RowIndex).Select(f => f.RowIndex)
                                    
                                }
                            })
                        select new DataRow
                        {
                            RowIndex = item.RowIndex,
                            ClientId = item.ClientId,
                            FirstName = item.FirstName,
                            LastName = item.LastName,
                            BirthDate = item.BirthDate,
                            AgencyId = (int)item.AgencyId,
                            
                            RowErrors = new DataRow.Errors
                            {
                                ClientNotFound = item.RowErrors.ClientNotFound,
                                DuplicatesRowIndexes = item.RowErrors.DuplicatesRowIndexes,
                                Any = item.RowErrors.ClientNotFound
                                || item.RowErrors.DuplicatesRowIndexes.Any(),
                                
                            }
                        };
                    return source;
                }

                public object GetData()
                {

                    using (var db = new ccEntities())

                    {
                        db.CommandTimeout = 1000;
                        var source = PreviewQuery(db, Permissions, Id);

                        var filtered = source;
                        IOrderedQueryable<DataRow> ordered = null;
                        if (this.sSortCol_0 == "RowErrors")
                        {
                            ordered = source.OrderBy(f => f.RowErrors.Any, this.sSortDir_0 == "asc");
                        }
                        else { ordered = source.OrderByField(this.sSortCol_0, this.sSortDir_0 == "asc"); }

                        return new jQueryDataTableResult
                        {

                            aaData = ordered.Skip(this.iDisplayStart).Take(this.iDisplayLength).ToList(),
                            iTotalDisplayRecords = filtered.Count(),
                            iTotalRecords = source.Count(),
                            sEcho = sEcho
                        };
                    }

                }
                public class DataRow
                {
                    public class Errors
                    {
                        public bool? ClientNotFound { get; set; }

                      

                        public IEnumerable<int> DuplicatesRowIndexes { get; set; }

                        public bool? Any { get; set; }

                        
                    }

                    public int? ClientId { get; set; }

                    public string FirstName { get; set; }

                    public string LastName { get; set; }

                    public DateTime? BirthDate { get; set; }

                    public int AgencyId { get; set; }

                    public Errors RowErrors { get; set; }

                    public int RowIndex { get; set; }
                }
            }
    }


