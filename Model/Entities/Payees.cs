using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Payees
    {
        [Required]
        [Display(Name = "Payee ID")]
        public string PayeeId { get; set; }

        [Required]
        [Display(Name = "Payee Name")]
        public string PayeeName { get; set; }

        [Required]
        [Display(Name = "Address")]
        public string Address { get; set; }

        [Required]
        [Display(Name = "PayeeInfo1")]
        public string PayeeInfo1 { get; set; }

        [Display(Name = "PayeeInfo2")]
        public string PayeeInfo2 { get; set; }

    }
}
