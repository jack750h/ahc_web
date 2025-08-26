using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Staff
    {
        [Display(Name = "Staff Id")]
        public string StaffId { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Address")]
        public string Address { get; set; }

        [Display(Name = "Tel. Home")]
        public string TelHome { get; set; }

        [Display(Name = "Tel Cell")]
        public string TelCell { get; set; }

        [Display(Name = "Status")]
        public string TelAlt { get; set; }

        [Display(Name = "SIN")]
        public string SIN { get; set; }

        [Display(Name = "Date Of Birth")]
        public string DateofBirth { get; set; }

        [Display(Name = "Start Date")]
        public string EmplStartDate { get; set; }

        [Display(Name = "End Date")]
        public string EmplEndDate { get; set; }

        [Display(Name = "Payroll Number")]
        public string PayrollNumber { get; set; }

        [Display(Name = "Contact Email")]
        public string ContactEmail { get; set; }

        [Display(Name = "Hourly Pay")]
        public string HourlyPay1 { get; set; }

        [Display(Name = "Hourly Pay2")]
        public string HourlyPay2 { get; set; }

        [Display(Name = "Hourly Pay3")]
        public string HourlyPay3 { get; set; }

        [Display(Name = "Comment")]
        public string Comment { get; set; }

        [Display(Name = "Service Group Id")]
        public string ServiceGroupId { get; set; }

    }
}