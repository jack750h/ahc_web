using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ClientEntries
    {
        [Required]
        [Display(Name = "Individual Id")]
        public string IndividualId { get; set; }

        
        [Display(Name = "Entry Type")]
        public string EntryType { get; set; }

        [Required]
        [Display(Name = "Entry ID")]
        public int EntryId { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = false)]
        public DateTime? EntryDate { get; set; }

        [Required]
        [Display(Name = "Message")]
        public string EntryContent { get; set; }


    }
}
