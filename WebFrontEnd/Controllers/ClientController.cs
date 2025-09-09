using Microsoft.Reporting.Map.WebForms.BingMaps;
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
    public class ClientController : Controller
    {
        private readonly ClientService service = new ClientService();
        private readonly LookupsService lookups = new LookupsService();

        private List<string> yesNo = new List<string>
        {
            "Y",
            "N"
        };

        public List<string> status = new List<string>
        {
            "ACTIVE",
            "HIDE"
        };

        public List<string> units = new List<string>
        {
            "Hours",
            "Kms",
            "Days",
            "KmTrip",
            "KmNone",
            "HrWeek",
        };

        public List<string> period = new List<string>
        {
            "Day",
            "Week",
            "Month",
            "Year"
        };
        public ActionResult Index()
        {
            ViewBag.ActiveSection = "Client";
            return View();
        }

        #region Client
        public ActionResult ClientProfile()
        {
            ViewBag.ActiveSection = "Client";
            return View(service.GetClients());
        }

        public ActionResult EditClientProfile(string id)
        {
            ViewBag.ActiveSection = "Client";
            if (id == null)
                return RedirectToAction("ClientProfile");

            var client = service.GetClient(id);

            if (client == null)
                return RedirectToAction("ClientProfile");


            ViewBag.IndID = id;
            ViewBag.ClientsEntriesNotes = service.GetClientEntries(id, "SCHED");
            ViewBag.ClientsEntriesEvent = service.GetClientEntries(id, "EVENT");
            ViewBag.ClientStatus = status;
            ViewBag.ServiceDetails = service.GetClientServiceDetails(id);
            //ViewBag.Categories = lookups.GetCategories();
            //ViewBag.Shifts = lookups.GetShifts();
            //ViewBag.Jobs = lookups.GetJobs();
            ViewBag.YesNo = yesNo;

            return View(client);
        }

        [HttpPost]
        public ActionResult EditClientProfile(Client info)
        {
            ViewBag.ActiveSection = "Client";

            //ViewBag.IndID = info.IndividualId;
            //ViewBag.ClientsEntriesNotes = service.GetClientEntries(id, "SCHED");
            //ViewBag.ClientsEntriesEvent = service.GetClientEntries(id, "EVENT");
            //ViewBag.ClientStatus = status;
            //ViewBag.ServiceDetails = service.GetClientServiceDetails(id);
            //ViewBag.YesNo = yesNo;

            if (ModelState.IsValid)
            {
                if (info.Address == null)
                {
                    info.Address = " ";
                }
                if (info.TelHome == null)
                {
                    info.TelHome = " ";
                }
                if (info.TelCell == null)
                {
                    info.TelCell = " ";
                }
                if (info.TelAlt == null)
                {
                    info.TelAlt = " ";
                }
                if (info.ContactEmail == null)
                {
                    info.ContactEmail = " ";
                }
                if (info.NextofKin == null)
                {
                    info.NextofKin = " ";
                }
                if (info.TelNextOfKin == null)
                {
                    info.TelNextOfKin = " ";
                }
                if (info.TelNextOfKin2 == null)
                {
                    info.TelNextOfKin2 = " ";
                }
                if (info.DoctorName == null)
                {
                    info.DoctorName = " ";
                }
                if (info.TelDoctor == null)
                {
                    info.TelDoctor = " ";
                }
                if (info.TelDoctor2 == null)
                {
                    info.TelDoctor2 = " ";
                }
                if (info.SocialWrkName == null)
                {
                    info.SocialWrkName = " ";
                }
                if (info.TelSocialWrk == null)
                {
                    info.TelSocialWrk = " ";
                }
                if (info.TelSocialWrk2 == null)
                {
                    info.TelSocialWrk2 = " ";
                }
                if (info.Comments == null)
                {
                    info.Comments = " ";
                }
                

                if (!service.EditClientProfile(info))
                {

                    ViewBag.Msg = "There was a problem editing that Client, please check your connection and try again or contact your systems administrator.";
                    return View(info);
                }
                return RedirectToAction("ClientProfile");
            }

            return View(info);
        }

        public ActionResult EditServiceDetails(string servID, string indID, string reqID)
        {
            ViewBag.ActiveSection = "Client";
            var serviceDetail = service.GetClientServiceDetail(servID, indID, reqID);

            ViewBag.Payees = service.GetPayees();
            ViewBag.ServiceMaster = service.GetAllServiceMaster();
            ViewBag.ServiceUnits = units;
            ViewBag.Period = period;

            return View(serviceDetail);
        }
        //public ActionResult AddEmployee()
        //{
        //    ViewBag.Departments = service.GetDepartments();
        //    ViewBag.Locations = lookups.GetLocations();
        //    ViewBag.PayRates = service.GetPayRates();
        //    ViewBag.Supervisors = lookups.GetSupervisors();
        //    ViewBag.Categories = lookups.GetCategories();
        //    ViewBag.Shifts = lookups.GetShifts();
        //    ViewBag.Jobs = lookups.GetJobs();

        //    ViewBag.Genders = genders;

        //    return View(new Employee
        //    {
        //        Enabled = true
        //    });
        //}

        //[HttpPost]
        //public ActionResult AddEmployee(Employee info)
        //{
        //    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        //    string extension = null;

        //    ViewBag.Departments = service.GetDepartments();
        //    ViewBag.Locations = lookups.GetLocations();
        //    ViewBag.PayRates = service.GetPayRates();
        //    ViewBag.Supervisors = lookups.GetSupervisors();
        //    ViewBag.Categories = lookups.GetCategories();
        //    ViewBag.Shifts = lookups.GetShifts();
        //    ViewBag.Jobs = lookups.GetJobs();

        //    ViewBag.Genders = genders;

        //    if (info.LogoUpload != null && info.LogoUpload.ContentLength > 0)
        //    {
        //        extension = Path.GetExtension(info.LogoUpload.FileName);

        //        if (!allowedExtensions.Contains(extension.ToLower()))
        //        {
        //            ModelState.AddModelError("LogoUpload", "Only image files (.jpg, .jpeg, .png, .gif, .webp) are allowed.");
        //            return View(info);
        //        }
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        string path = null;

        //        if (info.LogoUpload != null && info.LogoUpload.ContentLength > 0)
        //        {
        //            var uploadDir = Server.MapPath("~/Content/Uploads");

        //            if (!Directory.Exists(uploadDir))
        //            {
        //                Directory.CreateDirectory(uploadDir);
        //            }

        //            var fileName = Path.GetFileName($"{info.LastName}{info.FirstName}_{Guid.NewGuid()}{extension}");
        //            path = Path.Combine(uploadDir, fileName);
        //            info.LogoUpload.SaveAs(path);

        //            info.LogoURL = fileName;
        //        }

        //        var newEmployeeID = service.AddEmployee(info);

        //        if (newEmployeeID == -1)
        //        {
        //            if (path != null && System.IO.File.Exists(path))
        //            {
        //                System.IO.File.Delete(path);
        //            }

        //            ViewBag.Msg = "There was a problem adding that employee, please check your connection and try again or contact your systems administrator.";
        //            return View(info);
        //        }

        //        info.EmployeeID = newEmployeeID;

        //        return RedirectToAction("EmployeeCardRegistration", new { employeeID = info.EmployeeID });
        //    }

        //    return View(info);
        //}

        //public ActionResult EmployeeCardRegistration(int? employeeID)
        //{
        //    if (employeeID == null)
        //        return RedirectToAction("ViewEmployees");

        //    var emp = service.GetEmployee(employeeID.Value);

        //    if (emp == null)
        //        return RedirectToAction("ViewEmployees");

        //    ViewBag.EmployeeFullName = $"{emp.LastName}, {emp.FirstName}";

        //    return View(new Card
        //    {
        //        EmployeeID = emp.EmployeeID
        //    });
        //}

        //[HttpPost]
        //public ActionResult EmployeeCardRegistration(Card card)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        CommandStatus status = service.AddCard(card);

        //        if (status != CommandStatus.Success)
        //        {
        //            var emp = service.GetEmployee(card.EmployeeID.Value);

        //            if (emp == null)
        //                return RedirectToAction("ViewEmployees");

        //            ViewBag.EmployeeFullName = $"{emp.LastName}, {emp.FirstName}";

        //            ViewBag.Msg = $"{status.GetMessage("Card Number")}";
        //            return View(card);
        //        }

        //        return RedirectToAction("ViewEmployees");
        //    }

        //    return View(card);
        //}

        //[HttpPost]
        //public JsonResult ToggleEmployee(Employee emp)
        //{
        //    if (service.ToggleEmployee(emp))
        //    {
        //        return Json(new { success = true, message = $"Employee was {(emp.Enabled ? "enabled" : "disabled")} successfully." });
        //    }

        //    return Json(new { success = false, message = $"Failed to {(emp.Enabled ? "enable" : "disable")} employee." });
        //}

        #endregion

        //    #region Cards
        //    public ActionResult ViewCards()
        //    {
        //        return View(service.GetCards());
        //    }

        //    public ActionResult AddCard()
        //    {
        //        ViewBag.Employees = service.GetEmployees().Where(e => e.Enabled && e.CardNumber == null);

        //        return View(new Card());
        //    }

        //    [HttpPost]
        //    public ActionResult AddCard(Card info)
        //    {
        //        ViewBag.Employees = service.GetEmployees().Where(e => e.Enabled && e.CardNumber == null);

        //        if (ModelState.IsValid)
        //        {
        //            CommandStatus status = service.AddCard(info);

        //            if (status != CommandStatus.Success)
        //            {
        //                ViewBag.Msg = $"{status.GetMessage("Card")}";
        //                return View(info);
        //            }

        //            return RedirectToAction("ViewCards");
        //        }

        //        return View(info);
        //    }

        //    [HttpPost]
        //    public JsonResult SaveCard(Card card)
        //    {
        //        CommandStatus status = service.EditCard(card);

        //        if (status == CommandStatus.Success)
        //        {
        //            return Json(new { success = true, message = "Card saved successfully." });
        //        }

        //        return Json(new { success = false, message = status.GetMessage("Card") });
        //    }

        //    public ActionResult DeleteCard(int? cardNo, int? emplNo)
        //    {
        //        if (cardNo == null || emplNo == null)
        //            return RedirectToAction("ViewCards");

        //        service.DeleteCard(cardNo.Value, emplNo.Value);

        //        return RedirectToAction("ViewCards");
        //    }

        //    #endregion

        //    #region Locations
        //    public ActionResult ViewLocations()
        //    {
        //        return View(service.GetLocations());
        //    }

        //    public ActionResult AddLocation()
        //    {
        //        return View(new Location());
        //    }

        //    [HttpPost]
        //    public ActionResult AddLocation(Location info)
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            if (!service.AddLocation(info))
        //            {
        //                ViewBag.Msg = "There was a problem saving that location, please check your connection and try again or contact your systems administrator.";
        //                return View(info);
        //            }

        //            return RedirectToAction("ViewLocations");
        //        }

        //        return View(info);
        //    }

        //    public ActionResult EditLocation(int? id)
        //    {
        //        if (id == null)
        //            return RedirectToAction("ViewLocations");

        //        var location = service.GetLocation(id.Value);

        //        if (location == null)
        //            return RedirectToAction("ViewLocations");

        //        return View(location);
        //    }

        //    [HttpPost]
        //    public ActionResult EditLocation(Location info)
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            if (!service.EditLocation(info))
        //            {
        //                ViewBag.Msg = "There was a problem editing that location, please check your connection and try again or contact your systems administrator.";
        //                return View(info);
        //            }

        //            return RedirectToAction("ViewLocations");
        //        }

        //        return View(info);
        //    }

        //    [HttpPost]
        //    public JsonResult SaveLocation(Location model)
        //    {
        //        if (service.EditLocation(model))
        //        {
        //            return Json(new { success = true, message = "Location saved successfully." });
        //        }

        //        return Json(new { success = false, message = "Failed to save location." });
        //    }

        //    #endregion

        //    #region Shifts
        //    public ActionResult ViewShifts()
        //    {
        //        return View(service.GetShifts());
        //    }

        //    public ActionResult AddShift()
        //    {
        //        ViewBag.RoundRules = roundRules;
        //        ViewBag.YesNo = yesNo;
        //        Shift info = new Shift();

        //        return View(info);
        //    }

        //    [HttpPost]
        //    public ActionResult AddShift(Shift info)
        //    {
        //        ViewBag.RoundRules = roundRules;
        //        ViewBag.YesNo = yesNo;

        //        if (!service.AddShift(info))
        //        {
        //            ViewBag.Msg = "There was a problem saving that shift, please check your conneciton and try again or contact your system administrator.";
        //            return View(info);
        //        }

        //        return RedirectToAction("ViewShifts");
        //    }

        //    public ActionResult EditShift(int? shiftNo)
        //    {
        //        ViewBag.RoundRules = roundRules;
        //        ViewBag.YesNo = yesNo;

        //        if (shiftNo == null)
        //            return RedirectToAction("ViewShifts");

        //        var shift = service.GetShift(shiftNo.Value);

        //        if (shift == null)
        //            return RedirectToAction("ViewShifts");

        //        return View(shift);
        //    }

        //    [HttpPost]
        //    public ActionResult EditShift(Shift info)
        //    {
        //        ViewBag.RoundRules = roundRules;
        //        ViewBag.YesNo = yesNo;

        //        if (!service.EditShift(info))
        //        {
        //            ViewBag.Msg = "There was a problem saving that shift, please check your conneciton and try again or contact your system administrator.";
        //            return View(info);
        //        }

        //        return RedirectToAction("ViewShifts");
        //    }

        //    [HttpPost]
        //    public JsonResult SaveShift(Shift model)
        //    {
        //        Shift shift = service.GetShift(model.ShiftNo);
        //        shift.Name = model.Name;

        //        if (service.EditShift(shift))
        //        {
        //            return Json(new { success = true, message = "Shift saved successfully." });
        //        }

        //        return Json(new { success = false, message = "Failed to save shift." });
        //    }

        //    #endregion

        //    #region Supervisors
        //    public ActionResult ViewSupervisors()
        //    {
        //        return View(service.GetSupervisors());
        //    }

        //    public ActionResult DemoteSupervisor(int id)
        //    {
        //        service.DemoteSupervisor(id);

        //        return RedirectToAction("ViewSupervisors");
        //    }

        //    public ActionResult AddSupervisor()
        //    {
        //        ViewBag.Emps = service.GetEmployees().Where(e => (e.Category != null && e.Category.Trim().ToUpper() != "SUPER")).OrderBy(e => e.FullName).ToList();

        //        return View(new Supervisor());
        //    }

        //    [HttpPost]
        //    public ActionResult AddSupervisor(Supervisor sup)
        //    {
        //        ViewBag.Emps = service.GetEmployees().Where(e => (e.Category != null && e.Category.Trim().ToUpper() != "SUPER")).OrderBy(e => e.FullName).ToList();

        //        if (ModelState.IsValid)
        //        {
        //            if (!service.CreateSupervisor(sup.EmplNo))
        //            {
        //                ViewBag.Msg = "There was a problem adding that supervisor, please check your connection and try again or contact your systems administrator.";
        //                return View(sup);
        //            }

        //            return RedirectToAction("ViewSupervisors");
        //        }

        //        return View(sup);
        //    }
        //    #endregion
    }
}