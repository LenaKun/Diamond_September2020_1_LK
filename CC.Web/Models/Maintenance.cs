using System;
using System.ComponentModel.DataAnnotations;

namespace CC.Web.Models
{
    public class Maintenance
    {
        [Key]
        public int Id { get; set; }

        public bool MaintenanceStatus { get; set; }
        public DateTime? MaintenanceDisabledTime { get; set; }
    }
}
