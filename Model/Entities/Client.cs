using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Client
    {
        [Display(Name = "Individual Id")]
        public string IndividualId { get; set; }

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

        [Display(Name = "Tel. Alt")]
        public string TelAlt { get; set; }

        [Display(Name = "Contact Email")]
        public string ContactEmail { get; set; }

        [Display(Name = "Next Of Kin")]
        public string NextofKin { get; set; }

        [Display(Name = "Tel. Next Of Kin")]
        public string TelNextOfKin { get; set; }

        [Display(Name = "Tel. Next Of Kin 2")]
        public string TelNextOfKin2 { get; set; }

        [Display(Name = "Date Of Birth")]
        public string DoctorName { get; set; }

        [Display(Name = "Tel. Doctor")]
        public string TelDoctor { get; set; }

        [Display(Name = "Tel. Doctor 2")]
        public string TelDoctor2 { get; set; }

        [Display(Name = "Social Worker Name")]
        public string SocialWrkName { get; set; }

        [Display(Name = "Tel. Social Worker")]
        public string TelSocialWrk { get; set; }

        [Display(Name = "Tel. Social Worker 2")]
        public string TelSocialWrk2 { get; set; }

        [Display(Name = "Comments")]
        public string Comments { get; set; }


        [Display(Name = "Status")]
        public string Status { get; set; }
    }
}
