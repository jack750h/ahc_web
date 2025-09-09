using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ServiceMaster
    {
        [Required]
        [Display(Name = "Service ID")]
        public string ServiceId { get; set; }

        [Required]
        [Display(Name = "Service Name")]
        public string ServiceName { get; set; }

        [Display(Name = "Service Type")]
        public string ServiceType { get; set; }

        [Display(Name = "Service Units")]
        public string ServiceUnits { get; set; }

        [Required]
        [Display(Name = "Service Rate ($)")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal ServiceRate { get; set; }

        [Display(Name = "Period")]
        public string ClientContribUnits { get; set; }

        [Display(Name = "Client Contrib - ($)")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal ClientContribRate { get; set; }

  

    }
}
