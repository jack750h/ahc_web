using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ServiceDetails
    {
        [Required]
        [Display(Name = "Individual Id")]
        public string IndividualId { get; set; }

        [Required]
        [Display(Name = "Svc.Id")]
        public string ServiceId { get; set; }

        [Required]
        [Display(Name = "Req.Id")]
        public string RequisitionId { get; set; }

        [Required]
        [Display(Name = "Start")]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Units")]
        public string ServiceUnits { get; set; }

        [Display(Name = "No. of Units")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal WeeklyAmount { get; set; }

        [Display(Name = "Rate ($)")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal ServiceRate { get; set; }

        [Display(Name = "Recreation ($)")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal RecreatMoney { get; set; }

        [Display(Name = "Period")]
        public string ClientContribUnits { get; set; }

        [Display(Name = "Client Contrib - ($)")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal ClientContribAmount { get; set; }

        [Display(Name = "Mileage Indic.")]
        public string MileageIndic { get; set; }

        [Display(Name = "Payee Id")]
        public string PayeeId { get; set; }

        [Display(Name = "Comments")]
        public string Comments { get; set; }

        [Display(Name = "Other1")]
        public string Other1 { get; set; }

        [Display(Name = "Other2")]
        public string Other2 { get; set; }

        [Display(Name = "Client Contrib Payee")]
        public string ClientContribPayee { get; set; }

        [Display(Name = "Oth. Cost - Trans Medical")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal OtherCostTransMedical { get; set; }

        [Display(Name = "Oth. Cost - Trans Daycare")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal OtherCostTransDaycare { get; set; }

        [Display(Name = "Oth. Cost - Trans Other")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal OtherCostTransOther { get; set; }

        [Display(Name = "Oth. Cost - Meals")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal OtherCostMeals { get; set; }

        [Display(Name = "Oth. Cost - Admin")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal OtherCostAdmin { get; set; }

        [Display(Name = "Oth. Cost - Sundry")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal OtherCostSundry { get; set; }

        [Display(Name = "OtherCostLodging")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal OtherCostLodging { get; set; }

        [Display(Name = "Oth. Cost - Parking")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = false)]
        public decimal OtherCostParking { get; set; }

        [Display(Name = "Staff Paid km?")]
        public int StaffPaidMileage { get; set; }

    }
}
