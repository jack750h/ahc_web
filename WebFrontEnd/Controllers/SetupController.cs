using Model;
using Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;
using System.Web.Mvc;
using WebFrontEnd.Utilities;

namespace WebFrontEnd.Controllers
{
    [AdminAuthorize]
    public class SetupController : Controller
    {
        private readonly SetupService service = new SetupService();
        private readonly LookupsService lookups = new LookupsService();

        private List<string> yesNo = new List<string>
        {
            "Y",
            "N"
        };

        public List<string> genders = new List<string>
        {
            "Male",
            "Female",
            "Other"
        };

        public ActionResult Index()
        {
            return View();
        }

    }
}