using AdminLayer;
using GSTLibrary;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using static AdminLayer.AdminProperties;

namespace AnshVivah.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        AdminBal  AdminBal  = new AdminBal ();
        SendEmail sendEmail = new SendEmail();

      
        // from this method rupesh
        public async Task<ActionResult> UserManagment()
        {

            if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }

            var model = await new AdminBal ().GetAllUsers();
            return View(model);
        }


        public async Task<ActionResult> ViewUserProfileFull(string userCode)
        {
            if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }

            var model = await AdminBal .GetUserProfileAsync(userCode);
            return PartialView("_UserProfile", model);
        }

        [HttpPost]
        public async Task<ActionResult> ViewUserProfile(string userCode)
        {
            try
            {
                var model = await AdminBal .GetUserProfileAsync(userCode);

                if (model == null)
                    return Content("No AdminProperties found with code: " + userCode);

                return PartialView("_UserProfileCard", model); // ✅ Use the correct view name
            }
            catch (Exception ex)
            {
                return Content(" ERROR: " + ex.Message + "<br/>Stack Trace:<br/>" + ex.StackTrace);
            }
        }

        // till now this is the rupesh methods
        /// <summary>
        /// Serves as the default action for the controller and renders the associated view.
        /// </summary>
        /// <returns>An <see cref="ActionResult"/> that renders the default view for this action.</returns>




        public ActionResult Index()
        {
            return View();
        }
        //public ActionResult Dashboard()
        //{
        //    ViewBag.ActiveMainSection = "Dashboard";
        //   // sendEmail.Emailas("sachindhole766@gmail.com", "hello", "hi");
        //    return View();
        //}

        // from this prasad new merginign 10-09-25


        // for profile verfication ]

        public async Task<ActionResult> ProfileVerification()
        {

            if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }


            ViewBag.ActiveMainSection = "Verification";
            ViewBag.ActiveSubSection = "ProfileVerification";
            List<AdminProperties> ProfilesverficationList = new List<AdminProperties>();

            AdminBal bal = new AdminBal();  // BAL class ka object
            DataSet ds = await bal.GetUsersForverifcations();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];


                foreach (DataRow row in dt.Rows)
                {
                    ProfilesverficationList.Add(new AdminProperties
                    {

                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),

                        UserCode = row["UserCode"].ToString(),
                        MobileNumber = row["MobileNumber"].ToString(),
                        Gender = row["Gender"].ToString(),
                        CityName = row["CityName"].ToString(),


                        Startdate = row["VerificationDate"] != DBNull.Value
    ? Convert.ToDateTime(row["VerificationDate"])
    : DateTime.MinValue,




                        Status = row["Status"].ToString(),

                        Date = row["RegistrationDate"] != DBNull.Value ? Convert.ToDateTime(row["RegistrationDate"]).Date : (DateTime?)null,
                        //  RegisterDate = row["LogDate"] != DBNull.Value ? Convert.ToDateTime(row["LogDate"]).Date : (DateTime?)null,

                        PhotoPath = row["PhotoPath"] != DBNull.Value ? row["PhotoPath"].ToString() : null,
                        DocumentPDF = row["DocumentPath"] != DBNull.Value ? row["DocumentPath"].ToString() : null



                    });
                }
            }
            ViewBag.ProfilesverficationList = ProfilesverficationList;
            return View();
        }


        // for photo verfication list 
        // this method is for the list that is fetched from the database and displayed in the view PhotoVerification
        public async Task<ActionResult> PhotoVerification()
        {

            if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }



            ViewBag.ActiveMainSection = "Verification";
            ViewBag.ActiveSubSection = "PhotoVerification";

            List<AdminProperties> Photoslist = new List<AdminProperties>();

            AdminBal  bal = new AdminBal ();  // BAL class ka object
            DataSet ds = await bal.GetPhotos();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];


                foreach (DataRow row in dt.Rows)
                {
                    Photoslist.Add(new AdminProperties
                    {

                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),
                        UserCode = row["UserCode"].ToString(),
                        Reason = row["Reason"].ToString(),


                        PhotoCode = row["PhotoCode"].ToString(),
                        PhotoId = Convert.ToInt32(row["PhotoId"].ToString()),
                        Status = row["Status"].ToString(),

                        Date = row["Date"] != DBNull.Value ? Convert.ToDateTime(row["Date"]).Date : (DateTime?)null,

                        Startdate = row["VerifiedDate"] != DBNull.Value
    ? Convert.ToDateTime(row["VerifiedDate"])
    : DateTime.MinValue,

                        Photo = row["Photo"].ToString(),




                    });
                }
            }
            ViewBag.Photoslist = Photoslist;
            return View();
        }



        // for the successstory verfication 
        // this is just for the list that is fetched from the database and displayed in the view SuccessStory
        // for sccuessStory Verifcation 
        public async Task<ActionResult> SuccessstoryVerfication()
        {


            if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }



            ViewBag.ActiveMainSection = "Verification";
            ViewBag.ActiveSubSection = "PhotoVerification";

            List<AdminProperties> SuccessstoryList = new List<AdminProperties>();

            AdminBal bal = new AdminBal();  // BAL class ka object
            DataSet ds = await bal.GetSuccessStories();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];


                foreach (DataRow row in dt.Rows)
                {
                    SuccessstoryList.Add(new AdminProperties
                    {

                        FullName = row["FullName"].ToString(),
                        StoryId = Convert.ToInt32(row["StoryId"].ToString()),
                        Description = row["Description"].ToString(),
                        RegisterDate = Convert.ToDateTime(row["RegisterDate"]).Date,
                        Media = row["Media"].ToString(),
                        GroomName = row["GroomName"].ToString(),
                        BrideName = row["BrideName"].ToString(),
                        Reason = row["Reason"].ToString(),
                        MediaType = Convert.ToInt32(row["MediaType"].ToString()),
                        Status = row["Status"].ToString(),
                        Email = row["Email"].ToString(),
                        WeddingDate = row["WeddingDate"] != DBNull.Value
                    ? Convert.ToDateTime(row["WeddingDate"]).Date
                    : DateTime.MinValue,
                        Startdate = row["VerifiedDate"] != DBNull.Value
    ? Convert.ToDateTime(row["VerifiedDate"])
    : DateTime.MinValue,


                    });
                }
            }
            ViewBag.SuccessstoryList = SuccessstoryList;
            return View();
        }
        // File: AdminController.cs

        // File: AdminController.cs

        [HttpPost]
        public async Task<JsonResult> SendStoryApprovalEmail(int storyId)
        {
            try
            {
                // Tumchi existing method list return karte, apan ti List madhe gheu
                var storyDetailsList = await AdminBal.GetSuccessStoryByIdAsync(storyId);

                // Apan list madhun pahila item gheto. Jar list rikami asel tar 'null' milel.
                var storyDetails = storyDetailsList?.FirstOrDefault();

                // Ata 'storyDetails' ha ek single object ahe, list nahi.
                if (storyDetails != null && !string.IsNullOrEmpty(storyDetails.Email))
                {
                    AdminBal.SendStoryVerifiedEmail(storyDetails.Email, storyDetails.FullName, storyDetails.GroomName, storyDetails.BrideName);
                    return Json(new { success = true });
                }

                return Json(new { success = false, message = "Story details or user email not found." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> SendStoryRejectionEmail(int storyId, string reason)
        {
            try
            {
                // Ithe pan same badal - method list return karte
                var storyDetailsList = await AdminBal.GetSuccessStoryByIdAsync(storyId);

                // List madhun pahila item gheu
                var storyDetails = storyDetailsList?.FirstOrDefault();

                // Ata single object var properties check karu
                if (storyDetails != null && !string.IsNullOrEmpty(storyDetails.Email))
                {
                    AdminBal.SendStoryRejectedEmail(storyDetails.Email, storyDetails.FullName, storyDetails.GroomName, storyDetails.BrideName, reason);
                    return Json(new { success = true });
                }

                return Json(new { success = false, message = "Story details or user email not found." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        // for the documet verfication list 
        // this method is for the list that is fetched from the database and displayed in the view DocumentVerification
        public async Task<ActionResult> DocumentVerification()
        {


            if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }



            ViewBag.ActiveMainSection = "Verification";
            ViewBag.ActiveMainSection = "DocumentVerification";

            List<AdminProperties> DocumentList = new List<AdminProperties>();

            AdminBal  bal = new AdminBal ();  // BAL class ka object
            DataSet ds = await bal.GetDocuments();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];


                foreach (DataRow row in dt.Rows)
                {
                    DocumentList.Add(new AdminProperties
                    {
                        Reason = row["Reason"].ToString(),
                        UserCode = row["UserCode"].ToString(),
                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),


                        DocumentType = row["DocumentType"].ToString(),
                        DocumnetId = Convert.ToInt32(row["DocumentId"].ToString()),
                        Status = row["Status"].ToString(),

                        Date = row["RegisterDate"] != DBNull.Value ? Convert.ToDateTime(row["RegisterDate"]).Date : (DateTime?)null,

                        Startdate = row["VerifiedDate"] != DBNull.Value
    ? Convert.ToDateTime(row["VerifiedDate"])
    : DateTime.MinValue,

                        DocumentPDF = row["DocumentPdf"].ToString(),




                    });
                }
            }
            ViewBag.DocumentList = DocumentList;
            return View();
        }

        // AdminController.cs madhe hi navin Action method add kara

        [HttpPost]
        public async Task<JsonResult> SendRejectionEmail(string userCode, string rejectionReason)
        {
            try
            {
                // Reason blank tar nahi na he check kara
                if (string.IsNullOrWhiteSpace(rejectionReason))
                {
                    return Json(new { success = false, message = "Rejection reason is required." });
                }

                var adminProperties = await AdminBal.GetUserByCodeAsync(userCode);

                if (adminProperties == null || string.IsNullOrEmpty(adminProperties.Email))
                {
                    return Json(new { success = false, message = "User details or email not found." });
                }

                // BAL madhil navin rejection method la call kara
                AdminBal.SendVerificationRejectedEmail(adminProperties.Email, adminProperties.FullName, rejectionReason);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to send rejection email: " + ex.Message });
            }
        }

        // File: AdminController.cs

        [HttpPost]
        public async Task<JsonResult> SendSuspensionEmail(string userCode, string reason)
        {
            try
            {
                // UserCode varun user chi mahiti (Email, FullName) fetch kara
                var user = await AdminBal.GetUserByCodeAsync(userCode);
                if (user != null && !string.IsNullOrEmpty(user.Email))
                {
                    AdminBal.SendUserSuspensionEmail(user.Email, user.FullName, reason);
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "User not found." });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }

        [HttpPost]
        public async Task<JsonResult> SendBanEmail(string userCode, string reason)
        {
            try
            {
                // UserCode varun user chi mahiti (Email, FullName) fetch kara
                var user = await AdminBal.GetUserByCodeAsync(userCode);
                if (user != null && !string.IsNullOrEmpty(user.Email))
                {
                    AdminBal.SendUserBanEmail(user.Email, user.FullName, reason);
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "User not found." });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }
        // for the suspecious activiy list 
        // this method is for the list that is fetched from the database and displayed in the view SuspeciousActivity
        public async Task<ActionResult> SuspeciousActivity()
        {

            if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }



            ViewBag.ActiveMainSection = "SuspeciousActivity";
            List<AdminProperties> SuspeciousActivityList = new List<AdminProperties>();

            AdminBal bal = new AdminBal();  // BAL class ka object
            DataSet ds = await bal.GetSuspeciuos();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];


                foreach (DataRow row in dt.Rows)
                {
                    SuspeciousActivityList.Add(new AdminProperties
                    {

                        ReporterCode = row["ReporterName"].ToString(),

                        ReportId = Convert.ToInt32(row["ReportId"].ToString()),
                        UserCode = row["ReportedCode"].ToString(),
                        FullName = row["FullName"].ToString(),
                        Gender = row["Gender"].ToString(),
                        MobileNumber = row["MobileNumber"].ToString(),

                        Reason = row["Reason"].ToString(),

                        Status = row["Status"].ToString(),

                        Date = row["Date"] != DBNull.Value ? Convert.ToDateTime(row["Date"]).Date : (DateTime?)null,


                        Startdate = row["ActionDate"] != DBNull.Value
    ? Convert.ToDateTime(row["ActionDate"])
    : DateTime.MinValue,





                    });
                }
            }
            ViewBag.SuspeciousActivityList = SuspeciousActivityList;
            return View();
        }


        // for the plan activity
        // this method is for the list that is fetched from the database and displayed in the view PlanActivity
        //public async Task<ActionResult> PlanActivity()
        //{


        //    if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
        //    {
        //        return RedirectToAction("Login");
        //    }



        //    ViewBag.ActiveMainSection = "PlanActivity";
        //    List<AdminProperties> Planlist = new List<AdminProperties>();

        //    AdminBal  bal = new AdminBal ();  // BAL class ka object
        //    DataSet ds = await bal.GetallPlans();

        //    if (ds.Tables.Count > 0)
        //    {
        //        DataTable dt = ds.Tables[0];


        //        foreach (DataRow row in dt.Rows)
        //        {
        //            Planlist.Add(new AdminProperties
        //            {

        //                Duration = row["Duration"].ToString(),
        //                Amount = row["Amount"].ToString(),


        //                PlanName = row["PlanName"].ToString(),
        //                Status = row["Status"].ToString(),

        //                Date = row["RegisterDate"] != DBNull.Value ? Convert.ToDateTime(row["RegisterDate"]).Date : (DateTime?)null,
        //                UserId = Convert.ToInt32(row["CurrentUsers"].ToString()),
        //                PlanId = Convert.ToInt32(row["PlanId"].ToString()),




        //            });
        //        }
        //    }
        //    ViewBag.Planlist = Planlist; // Store the list in ViewBag for use in the view



        //    return View();
        //}




        //// GOpal done this for getting info of the plan
        //// Aapka ViewPlanDetails method
        //public async Task<ActionResult> ViewPlanDetails(int planId)
        //{
        //    try
        //    {

        //        if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
        //        {
        //            return RedirectToAction("Login");
        //        }

        //        // Step 1: BAL class ka object banayein
        //        AdminBal  bal = new AdminBal ();

        //        // Step 2: BAL method ko call karke 'ds' variable banayein
        //        DataSet ds = await bal.GetPlanByIdGZ(planId);

        //        // Step 3: Check karein ki data aaya ya nahi
        //        if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
        //        {
        //            // Agar data nahi hai to error message bhejein
        //            return Content("<p class='text-danger'>No plan details found for this ID.</p>");
        //        }

        //        // Ab aap 'ds' ko use kar sakte hain
        //        DataRow row = ds.Tables[0].Rows[0];

        //        AdminProperties plan = new AdminProperties
        //        {
        //            PlanId = row["PlanId"] != DBNull.Value ? Convert.ToInt32(row["PlanId"]) : 0,
        //            PlanName = row["PlanName"]?.ToString() ?? "",
        //            Duration = row["Duration"]?.ToString() ?? "",
        //            Amount = row["Amount"]?.ToString() ?? "",
        //            Interest = row["interest"]?.ToString() ?? "",
        //            Profilecards = row["profilecards"]?.ToString() ?? "",
        //            Viewprofile = row["viewprofile"]?.ToString() ?? "",
        //            MessagePerson = row["MessagePerson"]?.ToString() ?? "",
        //            MessageLimit = row["MessageLimit"]?.ToString() ?? "",
        //            StatusId = row["StatusId"] != DBNull.Value ? Convert.ToInt32(row["StatusId"]) : 15
        //        };

        //        return PartialView("_ViewPlanDetails", plan);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Error handle karein
        //        return Content("<p class='text-danger'>Error: " + ex.Message + "</p>");
        //    }
        //}



        ///// <summary>
        /////  for updating the plan GOpal needs this 
        ///// </summary>
        ///// <returns></returns>
        ///// 
        //[HttpPost]
        //public async Task<JsonResult> UpdatePlan(AdminProperties model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return Json(new { success = false, message = "Invalid data received." });
        //    }

        //    int statusId = model.StatusId;
        //    AdminBal  bal = new AdminBal ();

        //    try
        //    {
        //        await bal.UpdatePlanWithFeaturesGZ(
        //            model.PlanId, model.PlanName, model.Duration, model.Amount,
        //            model.Interest, model.Profilecards, model.Viewprofile,
        //            model.MessagePerson, model.MessageLimit, statusId
        //        );

        //        // === YEH LINE ADD KAREIN ===
        //        // Success ka message TempData mein daalein
        //        TempData["Success"] = "Plan updated successfully!";

        //        // Ab JSON mein message bhejne ki zaroorat nahi
        //        return Json(new { success = true });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Error: " + ex.Message });
        //    }
        //}


        ///// <summary>
        /////  for adding the plan gopal needs this 
        ///// </summary>
        ///// <returns></returns>



        ////[ValidateAntiForgeryToken]


        //[HttpPost]
        //public async Task<ActionResult> PlanActivity(AdminProperties model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        AdminBal  bal = new AdminBal ();
        //        await bal.InsertPlanWithFeatures(
        //            model.PlanName,
        //            model.Duration,
        //            model.Amount,
        //            model.Interest,
        //            model.Profilecards,
        //            model.Viewprofile,
        //            model.MessagePerson,
        //            model.MessageLimit
        //        );

        //        TempData["Success"] = "Plan saved successfully!";
        //        return RedirectToAction("PlanActivity");
        //    }

        //    return View(model);
        //}


        /// <summary>
        ///  new Updated GOpal Made the Plan actiiyt 21-09-25
        /// </summary>
        /// <returns></returns>
        /// 
        public async Task<ActionResult> PlanActivity()
        {
            if (Session["UserCode"] == null || Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }

            ViewBag.ActiveMainSection = "PlanActivity";
            List<AdminProperties> Planlist = new List<AdminProperties>();

            AdminBal bal = new AdminBal(); // BAL class ka object
            DataSet ds = await bal.GetallPlans();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    Planlist.Add(new AdminProperties
                    {
                        Duration = row["Duration"].ToString(),
                        Amount = row["Amount"].ToString(),
                        PlanName = row["PlanName"].ToString(),
                        Status = row["Status"].ToString(),
                        Date = row["RegisterDate"] != DBNull.Value ? Convert.ToDateTime(row["RegisterDate"]).Date : (DateTime?)null,
                        UserId = Convert.ToInt32(row["CurrentUsers"].ToString()),
                        PlanId = Convert.ToInt32(row["PlanId"].ToString()),
                    });
                }
            }
            ViewBag.Planlist = Planlist; // Store the list in ViewBag for use in the view

            return View();
        }

        // GOpal done this for getting info of the plan
        // Aapka ViewPlanDetails method
        public async Task<ActionResult> ViewPlanDetails(int planId)
        {
            try
            {
                if (Session["UserCode"] == null || Session["UserCode"].ToString().IsNullOrWhiteSpace())
                {
                    return RedirectToAction("Login");
                }

                // Step 1: BAL class ka object banayein
                AdminBal bal = new AdminBal();

                // Step 2: BAL method ko call karke 'ds' variable banayein
                DataSet ds = await bal.GetPlanByIdGZ(planId);

                // Step 3: Check karein ki data aaya ya nahi
                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    // Agar data nahi hai to error message bhejein
                    return Content("<p class='text-danger'>No plan details found for this ID.</p>");
                }

                // Ab aap 'ds' ko use kar sakte hain
                DataRow row = ds.Tables[0].Rows[0];

                AdminProperties plan = new AdminProperties
                {
                    PlanId = row["PlanId"] != DBNull.Value ? Convert.ToInt32(row["PlanId"]) : 0,
                    PlanName = row["PlanName"]?.ToString() ?? "",
                    Duration = row["Duration"]?.ToString() ?? "",
                    Amount = row["Amount"]?.ToString() ?? "",
                    Interest = row["interest"]?.ToString() ?? "",
                    Profilecards = row["profilecards"]?.ToString() ?? "",
                    Viewprofile = row["viewprofile"]?.ToString() ?? "",
                    MessagePerson = row["MessagePerson"]?.ToString() ?? "",
                    MessageLimit = row["MessageLimit"]?.ToString() ?? "",
                    StatusId = row["StatusId"] != DBNull.Value ? Convert.ToInt32(row["StatusId"]) : 15
                };

                return PartialView("_ViewPlanDetails", plan);
            }
            catch (Exception ex)
            {
                // Error handle karein
                return Content("<p class='text-danger'>Error: " + ex.Message + "</p>");
            }
        }

        /// <summary>
        ///  for updating the plan GOpal needs this 
        /// </summary>
        /// <returns></returns>
        /// 
        [HttpPost]
        public async Task<JsonResult> UpdatePlan(AdminProperties model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid data received." });
            }

            try
            {
                AdminBal bal = new AdminBal();
                await bal.UpdatePlanWithFeaturesGZ(
                    model.PlanId, model.PlanName, model.Duration, model.Amount,
                    model.Interest, model.Profilecards, model.Viewprofile,
                    model.MessagePerson, model.MessageLimit, model.StatusId
                );

                // *** YAHAN PAR BADLAAV KIYA GAYA HAI ***
                // Ab TempData ki jagah, JSON response mein hi sahi message bhej rahe hain.
                return Json(new { success = true, message = "Plan updated successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        /// <summary>
        ///  for adding the plan gopal needs this 
        /// </summary>
        /// <returns></returns>

        // ✅ NAYA AUR SAHI CODE
        [HttpPost]
        public async Task<JsonResult> PlanActivity(AdminProperties model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    AdminBal bal = new AdminBal();
                    await bal.InsertPlanWithFeatures(
                        model.PlanName,
                        model.Duration,
                        model.Amount,
                        model.Interest,
                        model.Profilecards,
                        model.Viewprofile,
                        model.MessagePerson,
                        model.MessageLimit
                    );

                    // AJAX request ko success ka JSON response bhej rahe hain
                    return Json(new { success = true, message = "Plan created successfully!" });
                }
                catch (Exception ex)
                {
                    // Agar database mein save karte waqt koi error aaye to use handle karein
                    return Json(new { success = false, message = "An error occurred while saving the plan." });
                }
            }
            // Agar model valid nahi hai to error message bhejein
            return Json(new { success = false, message = "Please correct the validation errors and try again." });
        }


        [HttpGet]
        public ActionResult AddPlan()
        {
            return PartialView("_AddPlan");
        }

        // for the transaction list 
        //// this method is for the list that is fetched from the database and displayed in the view Transaction
        public async Task<ActionResult> Transaction()
        {

            if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }


            ViewBag.ActiveMainSection = "Transaction";


            List<AdminProperties> Transactionlist = new List<AdminProperties>();

            AdminBal  bal = new AdminBal ();  // BAL class ka object
            DataSet ds = await bal.GetallTransactions();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];


                foreach (DataRow row in dt.Rows)
                {
                    Transactionlist.Add(new AdminProperties
                    {

                        UserCode = row["UserCode"].ToString(),
                        Email = row["Email"].ToString(),

                        UserName = row["FullName"].ToString(),   // ✅ Corrected here
                        PlanName = row["PlanName"].ToString(),
                        TransactionId = row["TransactionId"].ToString(),
                        Date = row["Date"] != DBNull.Value ? Convert.ToDateTime(row["Date"]).Date : (DateTime?)null,
                        OrderId = row["OrderId"].ToString(),
                        PaymentMethod = row["PaymentMethod"].ToString(),




                    });
                }
            }
            ViewBag.Transactionslist = Transactionlist; // Store the list in ViewBag for use in the view

            return View();

        }


        // feedback
        // this method is for the list that is fetched from the database and displayed in the view Feedback
        [HttpGet]
        public async Task<ActionResult> Feedback()
        {


            if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }



            ViewBag.ActiveMainSection = "Feedback";

            List<AdminProperties> feedbackList = new List<AdminProperties>();

            AdminBal  bal = new AdminBal ();  // BAL class ka object
            DataSet ds = await bal.GetAllFeedbackGZ();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                int sr = 1;

                foreach (DataRow row in dt.Rows)
                {
                    feedbackList.Add(new AdminProperties
                    {
                        SrNo = sr++,
                        UserName = row["FullName"].ToString(),   // ✅ Corrected here
                        Feedback = row["Feedback"].ToString(),
                        Rating = Convert.ToInt32(row["Rating"]),
                        Date = row["Date"] != DBNull.Value ? Convert.ToDateTime(row["Date"]).Date : (DateTime?)null




                    });
                }
            }
            ViewBag.FeedbackGZ = feedbackList; // Store the list in ViewBag for use in the view

            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetFeedbackSummary()
        {
            AdminBal bal = new AdminBal();
            DataSet ds = await bal.GetAllFeedbackGZ();

            List<AdminProperties> feedbackList = new List<AdminProperties>();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                int sr = 1;

                foreach (DataRow row in dt.Rows)
                {
                    feedbackList.Add(new AdminProperties
                    {
                        SrNo = sr++,
                        UserName = row["FullName"].ToString(),
                        Feedback = row["Feedback"].ToString(),
                        Rating = Convert.ToInt32(row["Rating"]),
                        Date = row["Date"] != DBNull.Value ? Convert.ToDateTime(row["Date"]).Date : (DateTime?)null
                    });
                }
            }

            if (feedbackList.Count == 0)
            {
                return Json(new { AverageRating = 0, TotalReviews = 0 }, JsonRequestBehavior.AllowGet);
            }

            var avgRating = feedbackList.Average(f => f.Rating);
            var totalReviews = feedbackList.Count;

            var fiveStar = feedbackList.Count(f => f.Rating == 5);
            var fourStar = feedbackList.Count(f => f.Rating == 4);
            var threeStar = feedbackList.Count(f => f.Rating == 3);
            var twoStar = feedbackList.Count(f => f.Rating == 2);
            var oneStar = feedbackList.Count(f => f.Rating == 1);

            var result = new
            {
                AverageRating = Math.Round(avgRating, 1),
                TotalReviews = totalReviews,
                FiveStar = fiveStar,
                FourStar = fourStar,
                ThreeStar = threeStar,
                TwoStar = twoStar,
                OneStar = oneStar
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Complaints()
        {
            ViewBag.ActiveSection = "Complaints";
            return View();
        }
        public ActionResult ChnagePassword()
        {

            if (Session["UserCode"].ToString().IsNullOrWhiteSpace())
            {
                return RedirectToAction("Login");
            }


            ViewBag.ActiveSection = "ChnagePassword";
            return View();
        }
        public ActionResult PrivacyPolicies()
        {

            ViewBag.ActiveSection = "PrivacyPolicies";
            return View();
        }



        /// <summary>
        ///  from this the prasad merging starts 
        /// </summary>
        /// <param name="userCode"></param>
        /// <returns></returns>

        // for profile verfication popup (Prasad 6-8-25)

        //me adding the post for fetching the  usercode 


        // from this the prasad new merge 10-09-25 
        [HttpPost]
        public async Task<ActionResult> ProfileDetail(string userCode)
        {
            AdminBal  bal = new AdminBal ();
            var AdminProperties = await AdminBal .GetUserByCodeAsync(userCode);
            return PartialView("_ProfileDetail", AdminProperties);
        }

        // for updating the profile status (Prasad 6-8-25) make it verfied or not verified
        [HttpPost]
    
        public async Task<JsonResult> UpdateProfileStatus(
string userCode,
int statusId,
string rejectedReason,
List<string> photosToVerify)
        {
            try
            {

                string loggedInAdminCode = Session["UserCode"]?.ToString();

                // 2. Correctly handle session timeout for an AJAX request
                if (string.IsNullOrEmpty(loggedInAdminCode))
                {
                    return Json(new { success = false, message = "Your session has expired. Please log in again." });
                }

                // 3. Get the user's current profile to check their status before updating
                var userProfile = await AdminBal.GetUserByCodeAsync(userCode);

                if (userProfile == null)
                {
                    return Json(new { success = false, message = "User profile not found." });
                }

                // 4. Check if the profile is already in a final state
                if (userProfile.StatusId == 5 || userProfile.StatusId == 7)
                {
                    return Json(new { success = false, message = $"Profile is already {userProfile.Status}. The status cannot be changed." });
                }

                // 5. Proceed to update the status by calling the BAL method
                bool isUpdated = await AdminBal.UpdateProfileStatusAsync(userCode, statusId, rejectedReason, loggedInAdminCode, photosToVerify);

                if (isUpdated)
                {
                    return Json(new { success = true, message = "Status updated successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update status in the database." });
                }
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                return Json(new { success = false, message = "An unexpected error occurred." });
            }
        }
        // for sending the verfication email (Prasad 6-8-25)
        // for sending the verfication email (Prasad 6-8-25)
        [HttpPost]
        public async Task<JsonResult> SendVerificationEmail(string userCode)
        {
            try
            {
                // Await the asynchronous method
                var AdminProperties = await AdminBal .GetUserByCodeAsync(userCode);

                if (AdminProperties == null || string.IsNullOrEmpty(AdminProperties.Email))
                    return Json(new { success = false, message = "AdminProperties or email not found." });

                // ✅ Corrected method call using AdminBal  instance
                //AdminBal .SendVerificationSuccessEmail(AdminProperties.Email, AdminProperties.FullName);
                string subject = $"Your Profile is Verified!";
                string body = $@"

                    <!DOCTYPE html>
<html>
<head>
<title>Profile Verification</title>
<meta charset=""utf-8"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4;"">
    <!-- 
      Wrapper table to ensure the email is centered and has a background color.
    -->
    <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">
        <tr>
            <td align=""center"" style=""padding: 20px 0;"">
                <!-- 
                  Main content table with a fixed width for desktop clients.
                  This contains the header, body, and footer of the email.
                -->
                <table width=""600"" border=""0"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #ffffff; border-radius: 8px; box-shadow: 0 4px 8px rgba(0,0,0,0.1);"">
                    
                    <!-- 
                      Header Section: Contains the company name/logo.
                      The background color provides brand identity.
                    -->
                    <tr>
                        <td align=""center"" style=""padding: 20px; background-color: #A3195B; color: #ffffff; border-top-left-radius: 8px; border-top-right-radius: 8px;"">
                            <h1 style=""margin: 0; font-size: 24px;"">ANSH Vivah</h1>
                        </td>
                    </tr>
                    
                    <!-- 
                      Content Section: The main message of the email.
                      Includes a heading and paragraphs of text.
                    -->
                    <tr>
                        <td style=""padding: 40px 30px;"">
                            <h2 style=""color: #333333; text-align: center;"">Your Profile is Verified!</h2>
                            <p style=""color: #555555; line-height: 1.6; font-size: 16px;"">Dear {AdminProperties.FullName},</p>
                            <p style=""color: #555555; line-height: 1.6; font-size: 16px;"">
                                Congratulations! We are happy to let you know that your profile on ANSH Vivah has been successfully verified by our team.
                            </p>
                            <p style=""color: #555555; line-height: 1.6; font-size: 16px;"">
                                A verified badge adds trust and credibility to your profile, increasing your chances of finding the perfect match.
                            </p>
                        </td>
                    </tr>
                    
                    <!-- 
                      Footer Section: Contains closing remarks and copyright information.
                    -->
                    <tr>
                        <td align=""center"" style=""padding: 20px; font-size: 12px; color: #999999; background-color: #f9f9f9; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px;"">
                            <p style=""margin: 0;"">Best regards,<br/>The ANSH Vivah Team</p>
                            <p style=""margin-top: 10px;"">&copy; {{CurrentYear}} ANSH Vivah. All rights reserved.</p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>

                    ";
                sendEmail.Emailas(AdminProperties.Email, body, subject);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        // for photo verfication  prasad 6-8-25 

        [HttpPost]
        public async Task<JsonResult> UpdatePhotoStatus(string userCode, int statusId, string rejectedReason, string adminCode)
        {
            try
            {
                string defaultAdminCode = Session["UserCode"]?.ToString();

                if (string.IsNullOrEmpty(defaultAdminCode))
                {
                    // If session is empty, set a default fallback
                    RedirectToAction("Login");
                }
                var AdminProperties = await AdminBal .GetUsersByCodeAsync(userCode);
                if (AdminProperties == null)
                {
                    return Json(new { success = false, message = "AdminProperties not found." });
                }

                int currentPhotoStatus;
                bool isParsed = int.TryParse(AdminProperties.StatusId.ToString(), out currentPhotoStatus);
                if (!isParsed)
                {
                    return Json(new { success = false, message = "Invalid current photo status format." });
                }

                if (currentPhotoStatus == 5)
                {
                    return Json(new { success = false, message = "Photo already verified. Status cannot be changed." });
                }

                if (currentPhotoStatus == 7)
                {
                    return Json(new { success = false, message = "Photo already rejected. Status cannot be changed." });
                }

                bool isUpdated = await AdminBal .UpdatePhotoStatusAsync(userCode, statusId, rejectedReason, defaultAdminCode);
                if (isUpdated)
                {
                    return Json(new { success = true, message = "Photo status updated successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update photo status." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        // for opeinging the popup of the photoverfication prasad 6-8-25


        //http pst added by sachin 6-8-25
        [HttpPost]
        public async Task<ActionResult> PhotoDetail(string userCode)
        {
            AdminBal  bal = new AdminBal ();
            var AdminProperties = await bal.GetUsersByCodeAsync(userCode);
            return PartialView("_PhotoDetail", AdminProperties);
        }

        ////////
        /// for getting the popup of the document verfication prasad 6-8-25
        /// 

        // sachin added the post word for the document detail popup 6-8-25

        [HttpPost]
        public async Task<ActionResult> DocumentDetail(string userCode)
        {
            AdminBal  AdminBal  = new AdminBal ();
            var AdminProperties = await AdminBal .GetdocumentByCodeAsync(userCode);
            return PartialView("_DocumentDetail", AdminProperties);
        }



        /// for updating the document status prasad 6-8-25
        /// 
        [HttpPost]
        public async Task<JsonResult> UpdateDocumentStatus(string userCode, int statusId, string rejectedReason, string adminCode)
        {
            try
            {


                if (string.IsNullOrEmpty(Session["UserCode"]?.ToString()))
                {
                    // If session is empty, set a default fallback
                    RedirectToAction("Login");
                }
                var AdminProperties = await AdminBal .GetdocumentByCodeAsync(userCode);
                if (AdminProperties == null)
                {
                    return Json(new { success = false, message = "AdminProperties not found." });
                }

                int currentDocStatus;
                bool isParsed = int.TryParse(AdminProperties.StatusId.ToString(), out currentDocStatus);
                if (!isParsed)
                {
                    return Json(new { success = false, message = "Invalid current document status format." });
                }

                if (currentDocStatus == 5)
                {
                    return Json(new { success = false, message = "Document already verified. Status cannot be changed." });
                }

                if (currentDocStatus == 7)
                {
                    return Json(new { success = false, message = "Document already rejected. Status cannot be changed." });
                }

                bool isUpdated = await AdminBal .UpdateDocumentStatusAsync(userCode, statusId, rejectedReason, Session["UserCode"]?.ToString());
                if (isUpdated)
                {
                    return Json(new { success = true, message = "Document status updated successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update document status." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        /////
        /// for suspecious activity prasad 6-8-25 popup 
        /// 
        // sachin added the post word for the suspecious activity detail popup 6-8-25

        [HttpPost]
        public async Task<ActionResult> ReportDetail(string userCode)
        {
            AdminBal  AdminBal  = new AdminBal ();
            var AdminProperties = await AdminBal .GetReportAsync(userCode);
            return PartialView("_ReportDetail", AdminProperties);
        }


        ///////////
        /// for chaning the status of the suspecious activity prasad 6-8-25
        /// 
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<JsonResult> UpdateReportStatus(string userCode, int statusId, string reason, string adminCode)
        //{
        //    string defaultAdminCode = Session["UserCode"]?.ToString();

        //    if (string.IsNullOrEmpty(defaultAdminCode))
        //    {
        //        // If session is empty, set a default fallback
        //        RedirectToAction("Login");
        //    }

        //    if (string.IsNullOrWhiteSpace(userCode))
        //        return Json(new { success = false, message = "Invalid AdminProperties code." });

        //    var AdminProperties = await AdminBal .GetReportAsync(userCode);
        //    if (AdminProperties == null)
        //        return Json(new { success = false, message = "AdminProperties not found." });

        //    if (AdminProperties.StatusId == 9 && statusId == 9)
        //        return Json(new { success = false, message = "AdminProperties is already banned." });

        //    if (AdminProperties.StatusId == 10 && statusId == 10)
        //        return Json(new { success = false, message = "AdminProperties is already suspended." });

        //    if (AdminProperties.StatusId == 1 && statusId == 1)
        //        return Json(new { success = false, message = "AdminProperties is already Pending." });

        //    var result = await AdminBal .UpdateReportStatusAsync(userCode, statusId, reason, defaultAdminCode);

        //    if (result)
        //        return Json(new { success = true, message = "Status updated successfully." });
        //    else
        //        return Json(new { success = false, message = "Failed to update status." });
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> UpdateReportStatus(string userCode, int statusId, string reason, string adminCode)
        {
            string defaultAdminCode = Session["UserCode"]?.ToString();

            if (string.IsNullOrEmpty(defaultAdminCode))
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            if (string.IsNullOrWhiteSpace(userCode))
                return Json(new { success = false, message = "Invalid AdminProperties code." });

            var AdminProperties = await AdminBal.GetReportAsync(userCode);
            if (AdminProperties == null)
                return Json(new { success = false, message = "AdminProperties not found." });

            // Debug log
            System.Diagnostics.Debug.WriteLine($"DB StatusId: {AdminProperties.StatusId}, Incoming StatusId: {statusId}");

            int currentStatus = Convert.ToInt32(AdminProperties.StatusId);

            // 🔒 If already banned or suspended → block any further change
            if (currentStatus == 9)
                return Json(new { success = false, message = "AdminProperties is already banned. Status cannot be changed." });

            if (currentStatus == 10)
                return Json(new { success = false, message = "AdminProperties is already suspended. Status cannot be changed." });

            // 🔒 Prevent duplicate status update
            if (currentStatus == statusId)
            {
                string msg;
                if (statusId == 1)
                    msg = "AdminProperties is already pending.";
                else if (statusId == 9)
                    msg = "AdminProperties is already banned.";
                else if (statusId == 10)
                    msg = "AdminProperties is already suspended.";
                else
                    msg = "AdminProperties already has this status.";

                return Json(new { success = false, message = msg });
            }

            // ✅ Update status
            var result = await AdminBal.UpdateReportStatusAsync(userCode, statusId, reason, defaultAdminCode);

            if (result)
                return Json(new { success = true, message = "Status updated successfully." });
            else
                return Json(new { success = false, message = "Failed to update status." });
        }
        [HttpGet]
        public ActionResult SuccessStoryPage()
        {
            ViewBag.ActiveMainSection = "Verification";
            ViewBag.ActiveSubSection = "SuccessStoryVerification";
            return View();
        }



        public ActionResult SuccessStoryList()
        {
            ViewBag.ActiveMainSection = "Stories";
            ViewBag.ActiveSubSection = "SuccessStoryList";
            return View(); // This is your main view
        }


        [HttpGet]
        public async Task<ActionResult> SuccessStoryDetail(int storyId)
        {
            try
            {
                var stories = await AdminBal .GetSuccessStoryByIdAsync(storyId);
                var story = stories.FirstOrDefault();

                if (story == null)
                {
                    return HttpNotFound("Story not found.");
                }

                // Ensure your partial view exists at Views/Admin/_SuccessStoryDetail.cshtml
                return PartialView("_SuccessStoryDetail", story);
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                System.Diagnostics.Debug.WriteLine("Error in SuccessStoryDetail: " + ex);

                // For debugging, you could also return ex.Message to see exact issue
                return new HttpStatusCodeResult(500, "A server error occurred: " + ex.Message);
            }
        }
        [HttpPost]
        public async Task<JsonResult> UpdateSuccessStoryStatus(int storyId, int statusId, string rejectedReason)
        {
            try
            {

                string defaultAdminCode = Session["UserCode"]?.ToString();

                if (string.IsNullOrEmpty(defaultAdminCode))
                {

                    return Json(new { success = false, message = "Session expired. Please login again." });
                }


                var storyList = await AdminBal.GetSuccessStoryByIdAsync(storyId);
                var story = storyList?.FirstOrDefault();

                if (story == null)
                {
                    return Json(new { success = false, message = "Story not found." });
                }


                if (int.TryParse(story.StatusId.ToString(), out int currentStoryStatus))
                {
                    if (currentStoryStatus == 5) // 5 = Verified
                    {
                        return Json(new { success = false, message = "Story is already verified." });
                    }
                    if (currentStoryStatus == 7) // 7 = Rejected
                    {
                        return Json(new { success = false, message = "Story is already rejected." });
                    }
                }


                if (statusId == 5) // 5 = Verified
                {
                    AdminBal.SendStoryVerifiedEmail(story.Email, story.FullName, story.GroomName, story.BrideName);
                }
                else if (statusId == 7) // 7 = Rejected
                {
                    if (string.IsNullOrWhiteSpace(rejectedReason))
                    {
                        return Json(new { success = false, message = "Rejection reason cannot be empty." });
                    }
                    AdminBal.SendStoryRejectedEmail(story.Email, story.FullName, story.GroomName, story.BrideName, rejectedReason);
                }


                bool isUpdated = await AdminBal.UpdateStoryStatusAsync(storyId, statusId, rejectedReason, defaultAdminCode);

                if (isUpdated)
                {
                    return Json(new { success = true, message = "Story status updated successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update story status in the database." });
                }
            }
            catch (Exception ex)
            {

                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }
        // till now prasad merging 10-09-25

        /////
        /// for viewing the trancsaction detail Latika 6-8-25 
        /// popup 
        /// 

        //post word added by sachin 6-8-25
        [HttpPost]
        public async Task<ActionResult> ViewReceipt(string transactionId, string expiryDate)
        {
            try
            {
                AdminBal bal = new AdminBal();
                // Get the main transaction details from the database
                var adminProperties = await bal.GetTransactionReceipt(transactionId);

                if (adminProperties == null)
                {
                    return new HttpStatusCodeResult(404, "Receipt not found");
                }

                // **FIX**: Set the ExpiryDate on the model using the value passed from the main view's AJAX call.
                // This makes the plan's status and expiry date available to the partial view.
                adminProperties.ExpiryDate = expiryDate;

                return PartialView("ReceiptPartial", adminProperties);
            }
            catch (Exception ex)
            {
                // For production, it's better to log the exception and return a generic error.
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return new HttpStatusCodeResult(500, "An unexpected error occurred on the server.");
            }
        }

        // for broadcast message 
        /// <summary>
        /// Yeh method dashboard se broadcast request receive karta hai.
        /// </summary>

        [HttpPost]
        public async Task<JsonResult> BroadcastMessage(BroadcastViewModel model)
        {
            try
            {
                List<string> recipientEmails = new List<string>();

                if (model.Audience == "Custom")
                {
                    if (string.IsNullOrWhiteSpace(model.CustomEmail))
                    {
                        return Json(new { success = false, message = "Please enter a custom email address." });
                    }
                    recipientEmails.Add(model.CustomEmail);
                }
                else
                {
                    DataSet ds = await AdminBal .DashboardTotalusersSD();
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        var allUsers = ds.Tables[0].AsEnumerable();

                        if (model.Audience == "All Users")
                        {
                            recipientEmails = allUsers.Select(row => row.Field<string>("Email")).ToList();
                        }
                        else if (model.Audience == "Premium Users")
                        {
                            recipientEmails = allUsers.Where(row => row.Field<string>("PlanName") != "Free Plan")
                                                      .Select(row => row.Field<string>("Email")).ToList();
                        }
                        else if (model.Audience == "Free Users")
                        {
                            recipientEmails = allUsers.Where(row => row.Field<string>("PlanName") == "Free Plan")
                                                     .Select(row => row.Field<string>("Email")).ToList();
                        }
                    }
                }

                if (!recipientEmails.Any())
                {
                    return Json(new { success = false, message = "No recipients found for the selected audience." });
                }

                bool isSent = await SendBroadcastEmail(model.Subject, model.Message, recipientEmails);

                if (isSent)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "The email service failed to send the broadcast." });
                }
            }
            catch (Exception ex)
            {
                // Yahan error log karein
                return Json(new { success = false, message = "An unexpected error occurred on the server." });
            }
        }

        private async Task<bool> SendBroadcastEmail(string subject, string message, List<string> recipientEmails)
        {
            string emailBody = CreateEmailBody(subject, message);
            try
            {
                await Task.Run(() =>
                {
                    foreach (var email in recipientEmails)
                    {
                        sendEmail.Emailas(email, emailBody, subject);
                    }
                });
                return true;
            }
            catch
            {
                return false;
            }
        }
        private string CreateEmailBody(string subject, string message)
        {
            // Professional HTML email template
            string body = @"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <style>
                        body { font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4; }
                        .container { max-width: 600px; margin: 20px auto; background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 8px rgba(0,0,0,0.1); }
                        .header { background-color: #000; color: #ffffff; padding: 20px; text-align: center; }
                        .header h1 { margin: 0; }
                        .content { padding: 30px; color: #333333; line-height: 1.6; }
                        .content p { margin: 0 0 15px; }
                        .footer { background-color: #f2f2f2; color: #777777; padding: 15px; text-align: center; font-size: 12px; }
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Ansh Vivah</h1>
                        </div>
                        <div class='content'>
                            <h2>" + subject + @"</h2>
                            <p>" + message.Replace(Environment.NewLine, "<br/>") + @"</p>
                            <p>Regards,<br/>Team Ansh Vivah</p>
                        </div>
                        <div class='footer'>
                            <p>&copy; " + DateTime.Now.Year + @" Ansh Vivah. All rights reserved.</p>
                        </div>
                    </div>
                </body>
                </html>";
            return body;
        }


        public class UserReminderViewModel
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public string Status { get; set; }
            public int? DaysLeft { get; set; }
            public string ExpiryDate { get; set; }
            public string PlanName { get; set; }
            public string TransactionDate { get; set; }
        }

        [HttpPost]
        public ActionResult SendPlanRemindersSD(List<UserReminderViewModel> users)
        {
            if (users == null || users.Count == 0)
            {
                return Json(new { success = false, message = "No user data received." });
            }

            try
            {
                // Assuming you have a class to handle email sending
                var sendEmail = new SendEmail(); // Or however you instantiate it

                foreach (var user in users)
                {
                    string subject = $"Reminder: Your AnshVivah {user.PlanName}";
                    string body;

                    if (user.Status == "Expired")
                    {
                        body = $@"
                            <p>Dear {user.Name},</p>
                            <p>This is a reminder that your <strong>{user.PlanName}</strong> has expired.</p>
                            <p>Your plan originally started on {user.TransactionDate}.</p>
                            <p>Please log in to your account to renew your subscription and continue enjoying our premium services.</p>
                            <p>Thank you,<br/>The AnshVivah Team</p>";
                    }
                    else
                    {
                        string expiryMessage = user.DaysLeft.HasValue
                            ? $"will expire in just <strong>{user.DaysLeft} day(s)</strong> on {user.ExpiryDate}."
                            : "is active with lifetime validity.";

                        body = $@"
                            <p>Dear {user.Name},</p>
                            <p>This is a friendly reminder regarding your <strong>{user.PlanName}</strong>, which {expiryMessage}</p>
                            <p>Your plan originally started on {user.TransactionDate}.</p>
                            <p>To ensure uninterrupted access to our premium services, please consider renewing your plan at your earliest convenience.</p>
                            <p>Thank you,<br/>The AnshVivah Team</p>";
                    }

                    // Call your existing email method
                    sendEmail.Emailas(user.Email, body, subject);
                }

                return Json(new { success = true, message = $"Successfully initiated reminders for {users.Count} user(s)." });
            }
            catch (Exception ex)
            {
                // Log the exception (e.g., using a logging framework)
                Console.WriteLine(ex.Message);
                return Json(new { success = false, message = "An error occurred while sending reminders." });
            }
        }

        public ActionResult Dashboard()
        {
            return View();
        }

        #region Methods to Fetch Data for Widgets and Charts (No Changes Here)

        [HttpPost]
        public async Task<JsonResult> GetRevenueData()
        {
            DataSet ds = await AdminBal.DashboardRevenueSD();
            return Json(JsonHelper.DataSetToJSON(ds));
        }

        [HttpPost]
        public async Task<JsonResult> GetTotalUsersData()
        {
            DataSet ds = await AdminBal.DashboardTotalusersSD();
            return Json(JsonHelper.DataSetToJSON(ds));
        }

        [HttpPost]
        public async Task<JsonResult> GetVerifiedProfilesData()
        {
            DataSet ds = await AdminBal.DashboardVerfiedProfilesSD();
            return Json(JsonHelper.DataSetToJSON(ds));
        }

        // ... Other existing data-fetching methods ...

        #endregion

        #region Methods to Fetch Partial Views for Modals

        private DataTable FilterDataByDate(DataTable dataTable, string dateColumnName, DateTime startDate, DateTime endDate, bool isAllTime)
        {
            if (isAllTime || dataTable == null || !dataTable.Columns.Contains(dateColumnName) || dataTable.Rows.Count == 0)
            {
                return dataTable;
            }
            try
            {
                var filteredRows = dataTable.AsEnumerable().Where(row =>
                {
                    if (row[dateColumnName] == DBNull.Value) return false;
                    if (DateTime.TryParse(row[dateColumnName].ToString(), out DateTime rowDate))
                    {
                        return rowDate.Date >= startDate.Date && rowDate.Date <= endDate.Date;
                    }
                    return false;
                });
                return filteredRows.Any() ? filteredRows.CopyToDataTable() : dataTable.Clone();
            }
            catch (Exception)
            {
                return dataTable.Clone();
            }
        }



        // Helper function to calculate expiry dates
        // Helper function to calculate expiry dates
        private object CalculateExpiryDate(DateTime transactionDate, string durationStr)
        {
            if (string.IsNullOrWhiteSpace(durationStr) || durationStr.Equals("Lifetime", StringComparison.OrdinalIgnoreCase))
            {
                return "Lifetime";
            }
            try
            {
                var parts = durationStr.Trim().Split(' ');
                if (parts.Length != 2 || !int.TryParse(parts[0], out int value)) return DBNull.Value;
                string unit = parts[1].ToLower();

                // **CHANGE**: Updated to use 28 days for a month as requested.
                if (unit.StartsWith("month")) return transactionDate.AddDays(value * 28);
                if (unit.StartsWith("day")) return transactionDate.AddDays(value);
                if (unit.StartsWith("year")) return transactionDate.AddDays(value * 365);
            }
            catch { return DBNull.Value; }
            return DBNull.Value;
        }

        [HttpPost]
        public async Task<PartialViewResult> GetRevenueDetailsSD(DateTime startDate, DateTime endDate, bool isAllTime)
        {
            DataSet ds = await AdminBal.DashboardListOfRevenueSD();
            DataTable data = ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
            DataTable filteredData = FilterDataByDate(data, "Date", startDate, endDate, isAllTime);

            var model = new DetailsListViewModel
            {
                Title = "Revenue Transactions",
                Headers = new List<string> { "TransactionId", "FullName", "Amount", "Transaction Date", "PaymentMethod" },
                Data = filteredData,
                WidgetId = "revenue"
            };
            return PartialView("_DetailsListSD", model);
        }

        [HttpPost]
        public async Task<PartialViewResult> GetAllUsersDetailsSD(DateTime startDate, DateTime endDate, bool isAllTime)
        {
            DataSet ds = await AdminBal.DashboardTotalusersSD();
            DataTable data = ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
            DataTable filteredData = FilterDataByDate(data, "RegistrationDate", startDate, endDate, isAllTime);

            var model = new DetailsListViewModel
            {
                Title = "All Users",
                Headers = new List<string> { "UserCode", "FullName", "Email", "MobileNumber", "RegistrationDate", "VerificationStatus", "PlanName" },
                Data = filteredData,
                WidgetId = "users"
            };
            return PartialView("_DetailsListSD", model);
        }

        [HttpPost]
        public async Task<PartialViewResult> GetVerifiedProfilesDetailsSD(DateTime startDate, DateTime endDate, bool isAllTime)
        {
            DataSet ds = await AdminBal.DashboardVerfiedListSD();
            DataTable data = ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
            DataTable filteredData = FilterDataByDate(data, "Date", startDate, endDate, isAllTime);

            var model = new DetailsListViewModel
            {
                Title = "Verified Profiles",
                Headers = new List<string> { "UserCode", "FullName", "Email", "Verfication Date" },
                Data = filteredData,
                WidgetId = "verified"
            };
            return PartialView("_DetailsListSD", model);
        }


        [HttpPost]
        public async Task<PartialViewResult> GetChartUsersDetailsSD(string type, string label, DateTime startDate, DateTime endDate, bool isAllTime)
        {
            DataTable finalData;
            string title = "";
            var headers = new List<string>();

            switch (type)
            {
                case "Plan Users":
                    // This is the main logic block for handling clicks on the Plan Users chart.

                    // First, get the list of available plans for the dropdown in the view model.
                    DataSet dsPlans = await AdminBal.GetActivePlanNamesSD();
                    List<SelectListItem> plans = new List<SelectListItem>();
                    if (dsPlans.Tables.Count > 0)
                    {
                        plans = dsPlans.Tables[0].AsEnumerable().Select(p => new SelectListItem { Text = p.Field<string>("PlanName"), Value = p.Field<string>("PlanName") }).ToList();
                    }

                    // Check if the clicked plan is the "Free Plan".
                    if (label.Trim() == "Free Plan")
                    {
                        // LOGIC FOR FREE PLAN USERS
                        title = $"Users with Free Plan";

                        // 1. Fetch all users.
                        DataSet dsAllUsers = await AdminBal.DashboardTotalusersSD();
                        DataTable allUsersData = dsAllUsers.Tables.Count > 0 ? dsAllUsers.Tables[0] : new DataTable();

                        // 2. Filter users by the selected date range on their registration date.
                        var filteredByDate = FilterDataByDate(allUsersData, "RegistrationDate", startDate, endDate, isAllTime).AsEnumerable();

                        // 3. Further filter to get only users with the "Free Plan".
                        var freePlanUsers = filteredByDate.Where(u => u.Field<string>("PlanName") != null && u.Field<string>("PlanName").Trim().Equals("Free Plan", StringComparison.OrdinalIgnoreCase));

                        // 4. Create a new DataTable with the same structure as the transaction data.
                        DataTable formattedFreeUsers = new DataTable();
                        formattedFreeUsers.Columns.Add("FullName", typeof(string));
                        formattedFreeUsers.Columns.Add("PlanName", typeof(string));
                        formattedFreeUsers.Columns.Add("TransactionDate", typeof(DateTime)); // This will hold the RegistrationDate
                        formattedFreeUsers.Columns.Add("ExpiryDate", typeof(object));      // This will be null
                        formattedFreeUsers.Columns.Add("Email", typeof(string));           // Needed for the view's data attributes

                        // 5. Populate the new DataTable.
                        if (freePlanUsers.Any())
                        {
                            foreach (var userRow in freePlanUsers)
                            {
                                formattedFreeUsers.Rows.Add(
                                    userRow["FullName"],
                                    userRow["PlanName"],
                                    userRow["RegistrationDate"], // Mapping RegistrationDate to TransactionDate column
                                    DBNull.Value,                // ExpiryDate is not applicable
                                    userRow["Email"]
                                );
                            }
                        }

                        // Use this formatted data for the model.
                        finalData = formattedFreeUsers;
                    }
                    else
                    {
                        // LOGIC FOR PAID PLAN USERS (Existing Logic)
                        title = $"Plan Transactions: {label}";
                        DataSet dsTransactions = await AdminBal.DashboardPlanTransactionsSD(label.Trim());
                        DataTable transactionData = dsTransactions.Tables.Count > 0 ? dsTransactions.Tables[0] : new DataTable();

                        if (!transactionData.Columns.Contains("ExpiryDate"))
                        {
                            transactionData.Columns.Add("ExpiryDate", typeof(object));
                        }
                        foreach (DataRow row in transactionData.Rows)
                        {
                            if (row["TransactionDate"] != DBNull.Value && DateTime.TryParse(row["TransactionDate"].ToString(), out var tDate) && row["Duration"] != DBNull.Value)
                            {
                                row["ExpiryDate"] = CalculateExpiryDate(tDate, row["Duration"].ToString());
                            }
                        }
                        finalData = transactionData;
                    }

                    var planModel = new ViewModels.PlanTransactionsViewModel
                    {
                        Title = title,
                        // Headers are now set in the Partial View based on the plan type
                        Headers = new List<string>(), // Keep this empty, let the view decide
                        Data = finalData,
                        AllPlans = plans
                    };

                    return PartialView("_PlanTransactionsListSD", planModel);

                case "Gender":
                    title = $"Gender: {label}";
                    headers = new List<string> { "UserCode", "FullName", "Email", "RegistrationDate", "PlanName" };
                    DataSet dsGender = await AdminBal.DashboardTotalusersSD();
                    DataTable allUsersGender = dsGender.Tables.Count > 0 ? dsGender.Tables[0] : new DataTable();
                    var genderFiltered = FilterDataByDate(allUsersGender, "RegistrationDate", startDate, endDate, isAllTime).AsEnumerable();
                    string gender = label == "Groom" ? "Male" : "Female";
                    var genderQuery = genderFiltered.Where(u => u.Field<string>("Gender") != null && u.Field<string>("Gender").Trim().Equals(gender, StringComparison.OrdinalIgnoreCase));
                    finalData = genderQuery.Any() ? genderQuery.CopyToDataTable() : allUsersGender.Clone();
                    break;

                case "Age Distribution":
                    title = $"Age Distribution: {label}";
                    headers = new List<string> { "UserCode", "FullName", "Email", "RegistrationDate", "Age", "Gender" };
                    DataSet dsAge = await AdminBal.DashboardTotalusersSD();
                    DataTable allUsersAge = dsAge.Tables.Count > 0 ? dsAge.Tables[0] : new DataTable();
                    if (!allUsersAge.Columns.Contains("Age")) allUsersAge.Columns.Add("Age", typeof(int));
                    foreach (DataRow row in allUsersAge.Rows)
                    {
                        if (row["DOB"] != DBNull.Value && DateTime.TryParse(row["DOB"].ToString(), out var dob))
                        {
                            int age = DateTime.Today.Year - dob.Year;
                            if (dob.Date > DateTime.Today.AddYears(-age)) age--;
                            row["Age"] = age;
                        }
                        else { row["Age"] = DBNull.Value; }
                    }
                    var ageFiltered = FilterDataByDate(allUsersAge, "RegistrationDate", startDate, endDate, isAllTime).AsEnumerable();
                    var ageQuery = ageFiltered.Where(u => {
                        try
                        {
                            if (u["Age"] == DBNull.Value) return false;
                            int age = Convert.ToInt32(u["Age"]);
                            var ageValues = label.Replace("+", "").Split('-').Select(int.Parse).ToArray();
                            return ageValues.Length > 1 ? age >= ageValues[0] && age <= ageValues[1] : age >= ageValues[0];
                        }
                        catch { return false; }
                    });
                    finalData = ageQuery.Any() ? ageQuery.CopyToDataTable() : allUsersAge.Clone();
                    break;

                default:
                    finalData = new DataTable(); // Return empty table if type is unknown
                    break;
            }

            var model = new DetailsListViewModel
            {
                Title = title,
                Headers = headers,
                Data = finalData,
                WidgetId = "chart-details"
            };
            return PartialView("_DetailsListSD", model);
        }

        #endregion
        /// <summary>
        ///  ---------------------------------------------------------------------------
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>


        #region Chart AJAX Endpoints





        [HttpGet]
        public async Task<JsonResult> GetPlanData(DateTime? fromDate, DateTime? toDate)
        {
            var data = await AdminBal .GetPlanwiseUserCountAsync(fromDate, toDate);
            var chartData = data.Select(x => new { name = x.PlanName, y = x.TotalUsers }).ToList();
            return Json(chartData, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<JsonResult> GetGenderData(DateTime? fromDate, DateTime? toDate)
        {
            var data = await AdminBal .GetBrideGroomRatioAsync(fromDate, toDate);
            var chartData = data.Select(x => new object[] { x.Gender, x.TotalCount }).ToList();
            return Json(chartData, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<JsonResult> GetStatusData(DateTime? fromDate, DateTime? toDate)
        {
            var data = await AdminBal .GetProfileVerificationCountAsync(fromDate, toDate);
            var chartData = data.Select(x => new { name = x.Status, value = x.ProfileCount }).ToList();
            return Json(chartData, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Partial View Endpoints

        public async Task<ActionResult> AllUsersPartial(DateTime? fromDate, DateTime? toDate)
        {
            var allUsers = await AdminBal .GetAllUsersAsync(fromDate, toDate);
            ViewBag.Type = "All";
            return PartialView("PartialView", allUsers);
        }

        public async Task<ActionResult> BanUsersPartial(DateTime? fromDate, DateTime? toDate)
        {
            var banUsers = await AdminBal .GetBanUserList(fromDate, toDate);
            ViewBag.Type = "Ban";
            return PartialView("PartialView", banUsers);
        }

        public async Task<ActionResult> ProfileStatusUserList(int statusId)
        {
            var users = await AdminBal .GetProfileStatusUserListAsync(statusId);
            ViewBag.Type = statusId == 5 ? "Verified" : statusId == 6 ? "Unverified" : "Status";
            return PartialView("GraphView", users);
        }

        public async Task<ActionResult> PlanWiseUserList(string planName)
        {
            var users = await AdminBal .GetUsersByPlanNameAsync(planName);
            ViewBag.Type = "Plan";
            return PartialView("GraphView", users);
        }

        public async Task<ActionResult> GenderUserList(string gender)
        {
            var list = await AdminBal .GetUsersByGenderAsync(gender);
            ViewBag.Type = gender;
            return PartialView("GraphView", list);
        }

        #endregion
        ///<summary>
        /// FOr Logout Rupesh Needs this 
        /// </summary>
        [HttpGet]
        public ActionResult GetLogoutView()
        {
            return PartialView("~/Views/Shared/_Logout.cshtml");
        }



        ///<summary>
        /// For Change Password Gopal Needs this 
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> ChangePassword(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {

            if (NewPassword != ConfirmPassword)
            {
                return Json(new { success = false, message = "New Password and Confirm Password must be the same." });
            }


            if (CurrentPassword == NewPassword)
            {
                return Json(new { success = false, message = "Enter a New Password" });
            }

            try
            {
                if (Session["EmpCode"] == null)
                {
                    Session["EmpCode"] = "AAD001"; // default
                }

                string EmpCode = Session["EmpCode"].ToString();

                AdminBal bal = new AdminBal();
                int rowsAffected = await bal.ChangePasswordADGZ(EmpCode, CurrentPassword, NewPassword);

                if (rowsAffected > 0)
                {
                    return Json(new { success = true, message = "Password updated successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "The current password you entered is incorrect." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        ///<summary>
        /// for the Login tasks Pranita Need this 22-8-25
        /// </summary>
        /// 

        //Login
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        //Login
        [HttpPost]
        public async Task<ActionResult> Login(AdminProperties AdminProperties)
        {
            if (AdminProperties == null || string.IsNullOrEmpty(AdminProperties.EmpEmail) || string.IsNullOrEmpty(AdminProperties.EmpPassword))
            {
                ViewBag.Error = "Please enter Email and Password";
                return View();
            }

            var result = await AdminBal .LoginAsync(AdminProperties);

            if (result != null)
            {
                Session["UserCode"] = result.EmpCode;
                Session["Email"] = result.EmpEmail;
                Session["Name"] = result.EmpFullName;


                return RedirectToAction("Dashboard", "Admin"); // ✅ works now
            }
            else
            {
                ViewBag.Error = "Invalid login credentials";
                return View();
            }
        }

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        //[HttpPost]
        //public ActionResult ForgotPassword(AdminProperties model)
        //{
        //    if (string.IsNullOrEmpty(model.Email))
        //    {
        //        ModelState.AddModelError("", "Please enter your email.");
        //        return View(model);
        //    }

        //    // Generate OTP
        //    model.OTPCode = new Random().Next(100000, 999999).ToString();
        //    Session["OTPCreationTime"] = DateTime.Now;
        //    Session["TempUser"] = model;

        //    // Send OTP
        //    AdminBal .Instance.SendEmail(model.Email, model.FullName ?? "AdminProperties", model.OTPCode);

        //    TempData["Email"] = model.Email;
        //    return RedirectToAction("OTP");
        //}

        [HttpPost]
        public async Task<ActionResult> ForgotPassword(AdminProperties model)
        {
            if (string.IsNullOrEmpty(model.EmpEmail))
            {
                ViewBag.Error = "Please enter registered email.";
                return View();
            }

            //  OTP generate
            string otp = new Random().Next(100000, 999999).ToString();

            //  BAL call
            var bal = new AdminBal ();
            // bool isSent = await Task.Run(() => bal.SendEmail(model.EmpEmail, model.EmpFullName, otp));
            // Assuming you have the admin's email and the generated OTP
            string adminEmail = model.EmpEmail; // The recipient's email
            string otpCode = otp; // The generated OTP

            string subject = $"Admin Password Reset Request";
            string body = $@"
<!DOCTYPE html>
<html>
<head>
<title>Password Reset</title>
<meta charset=""utf-8"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4;"">
    <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">
        <tr>
            <td align=""center"" style=""padding: 20px 0;"">
                <table width=""600"" border=""0"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #ffffff; border-radius: 8px; box-shadow: 0 4px 8px rgba(0,0,0,0.1);"">
                    
                    <!-- 
                      Header Section: Using a black theme for the admin email.
                    -->
                    <tr>
                        <td align=""center"" style=""padding: 20px; background-color: #000000; color: #ffffff; border-top-left-radius: 8px; border-top-right-radius: 8px;"">
                            <h1 style=""margin: 0; font-size: 24px;"">ANSH Vivah Admin</h1>
                        </td>
                    </tr>
                    
                    <!-- 
                      Content Section: The main message of the email.
                    -->
                    <tr>
                        <td style=""padding: 40px 30px;"">
                            <h2 style=""color: #333333; text-align: center;"">Password Reset OTP</h2>
                            <p style=""color: #555555; line-height: 1.6; font-size: 16px;"">Hello Admin,</p>
                            <p style=""color: #555555; line-height: 1.6; font-size: 16px;"">
                                A request has been made to reset your password. Use the following One-Time Password (OTP) to proceed.
                            </p>
                            
                            <!-- 
                              OTP Display: Made the OTP prominent and easy to read.
                            -->
                            <div style=""text-align: center; margin: 30px 0;"">
                                <p style=""font-size: 28px; font-weight: bold; color: #000000; letter-spacing: 5px; background-color: #f2f2f2; padding: 15px; border-radius: 5px; display: inline-block;"">
                                    {otpCode}
                                </p>
                            </div>

                            <p style=""color: #555555; line-height: 1.6; font-size: 16px;"">
                                If you did not request this, please secure your account immediately.
                            </p>
                        </td>
                    </tr>
                    
                    <!-- 
                      Footer Section: Contains closing remarks and copyright information.
                    -->
                    <tr>
                        <td align=""center"" style=""padding: 20px; font-size: 12px; color: #999999; background-color: #f9f9f9; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px;"">
                            <p style=""margin: 0;"">Best regards,<br/>The ANSH Vivah Team</p>
                            <p style=""margin-top: 10px;"">&copy; {DateTime.Now.Year} ANSH Vivah. All rights reserved.</p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>
";

            // Assuming 'sendEmail' is an instance of your email sending class
            sendEmail.Emailas(adminEmail, body, subject);

            try
            {
                // OTP session मध्ये ठेव
                Session["ForgotEmail"] = model.EmpEmail;
                Session["OTP"] = otp;
                Session["OTPCreationTime"] = DateTime.Now;

                //  Redirect to VerifyOtp
                return RedirectToAction("OTP", "Admin");

            }
            catch
            {
                ViewBag.Error = "Unable to send OTP. Try again.";
                return View();
            }
        }



        [HttpGet]
        public ActionResult OTP()
        {
            return View();
        }

        [HttpPost]
        public ActionResult OTP(string otp)
        {
            // Get email and OTP from session
            var email = Session["ForgotEmail"]?.ToString();
            var sessionOtp = Session["OTP"]?.ToString();
            var creationTime = Session["OTPCreationTime"] != null ? (DateTime)Session["OTPCreationTime"] : DateTime.MinValue;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sessionOtp))
            {
                TempData["Error"] = "Session expired. Please try again.";
                return RedirectToAction("ForgotPassword");
            }

            if ((DateTime.Now - creationTime).TotalMinutes > 5)
            {
                TempData["Error"] = "OTP expired. Please request again.";
                return RedirectToAction("ForgotPassword");
            }

            if (otp == sessionOtp)
            {
                // OTP verified, redirect to ResetPassword
                Session["EmpEmail"] = email; // Store for ResetPassword
                return RedirectToAction("ResetPassword");
            }

            ViewBag.Error = "Invalid OTP. Please try again.";
            return View();
        }


        [HttpGet]
        public ActionResult ResetPassword()
        {
            string email = Session["EmpEmail"]?.ToString(); // Store this during OTP verification
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login");
            }

            return View(new AdminProperties { EmpEmail = email });
        }

        // Reset Password
        [HttpPost]
        public async Task<ActionResult> ResetPassword(AdminProperties model)
        {
            if (!ModelState.IsValid) return View(model);

            bool success = await new AdminBal ().UpdatePasswordAsync(model.EmpEmail, model.EmpPassword);
            if (success)
            {



                // Assuming you have the admin's email
                string adminEmail = model.EmpEmail; // The recipient's email

                string subject = $"Admin Password Reset Successfully";
                string body = $@"
<!DOCTYPE html>
<html>
<head>
<title>Password Reset Success</title>
<meta charset=""utf-8"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
</head>
<body style=""font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4;"">
    <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">
        <tr>
            <td align=""center"" style=""padding: 20px 0;"">
                <table width=""600"" border=""0"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #ffffff; border-radius: 8px; box-shadow: 0 4px 8px rgba(0,0,0,0.1);"">
                    
                    <!-- 
                      Header Section: Using a black theme for the admin email.
                    -->
                    <tr>
                        <td align=""center"" style=""padding: 20px; background-color: #000000; color: #ffffff; border-top-left-radius: 8px; border-top-right-radius: 8px;"">
                            <h1 style=""margin: 0; font-size: 24px;"">ANSH Vivah Admin</h1>
                        </td>
                    </tr>
                    
                    <!-- 
                      Content Section: The main message of the email.
                    -->
                    <tr>
                        <td style=""padding: 40px 30px;"">
                            <h2 style=""color: #333333; text-align: center;"">Password Reset Successful</h2>
                            <p style=""color: #555555; line-height: 1.6; font-size: 16px;"">Hello Admin,</p>
                            <p style=""color: #555555; line-height: 1.6; font-size: 16px;"">
                                This is a confirmation that the password for your admin account has been changed successfully.
                            </p>
                            <p style=""color: #555555; line-height: 1.6; font-size: 16px; margin-top: 20px;"">
                                If you did not make this change, please secure your account and contact support immediately.
                            </p>
                        </td>
                    </tr>
                    
                    <!-- 
                      Footer Section: Contains closing remarks and copyright information.
                    -->
                    <tr>
                        <td align=""center"" style=""padding: 20px; font-size: 12px; color: #999999; background-color: #f9f9f9; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px;"">
                            <p style=""margin: 0;"">Best regards,<br/>The ANSH Vivah Team</p>
                            <p style=""margin-top: 10px;"">&copy; {DateTime.Now.Year} ANSH Vivah. All rights reserved.</p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>
";

                // Assuming 'sendEmail' is an instance of your email sending class
                sendEmail.Emailas(adminEmail, body, subject);




                return RedirectToAction("Login");
            }

            ViewBag.Error = "Something went wrong!";
            return View(model);
        }



        // from this all the list code 

        [HttpGet]
        public async Task<JsonResult> GetProfileVerificationData()
        {
            var profilesList = new List<object>();
            var bal = new AdminBal ();
            DataSet ds = await bal.GetUsersForverifcations();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    profilesList.Add(new
                    {
                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),
                        UserCode = row["UserCode"].ToString(),
                        MobileNumber = row["MobileNumber"].ToString(),
                        Gender = row["Gender"].ToString(),
                        CityName = row["CityName"].ToString(),
                        Startdate = !Convert.IsDBNull(row["VerificationDate"]) ? (DateTime?)Convert.ToDateTime(row["VerificationDate"]) : null,
                        Status = row["Status"].ToString(),
                        Date = !Convert.IsDBNull(row["RegistrationDate"]) ? (DateTime?)Convert.ToDateTime(row["RegistrationDate"]) : null
                    });
                }
            }
            return Json(profilesList, JsonRequestBehavior.AllowGet);
        }

        // for photo verfication list 
        [HttpGet]
        public async Task<JsonResult> GetPhotoVerificationData()
        {
            var photosList = new List<object>();
            var bal = new AdminBal ();
            DataSet ds = await bal.GetPhotos();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    photosList.Add(new
                    {
                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),
                        UserCode = row["UserCode"].ToString(),
                        Reason = row["Reason"].ToString(),
                        PhotoCode = row["PhotoCode"].ToString(),
                        PhotoId = !Convert.IsDBNull(row["PhotoId"]) ? Convert.ToInt32(row["PhotoId"]) : 0,
                        Status = row["Status"].ToString(),
                        Date = !Convert.IsDBNull(row["Date"]) ? (DateTime?)Convert.ToDateTime(row["Date"]) : null,
                        Startdate = !Convert.IsDBNull(row["VerifiedDate"]) ? (DateTime?)Convert.ToDateTime(row["VerifiedDate"]) : null,
                        Photo = row["Photo"].ToString()
                    });
                }
            }
            return Json(photosList, JsonRequestBehavior.AllowGet);
        }

        // for the successstory verfication 
        [HttpGet]
        public async Task<JsonResult> GetSuccessStoryData()
        {
            var successStoryList = new List<object>();
            var bal = new AdminBal ();
            DataSet ds = await bal.GetSuccessStories();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    successStoryList.Add(new
                    {
                        FullName = row["FullName"].ToString(),
                        StoryId = !Convert.IsDBNull(row["StoryId"]) ? Convert.ToInt32(row["StoryId"]) : 0,
                        Description = row["Description"].ToString(),
                        RegisterDate = !Convert.IsDBNull(row["RegisterDate"]) ? (DateTime?)Convert.ToDateTime(row["RegisterDate"]) : null,
                        Media = row["Media"].ToString(),
                        GroomName = row["GroomName"].ToString(),
                        BrideName = row["BrideName"].ToString(),
                        Reason = row["Reason"].ToString(),
                        MediaType = !Convert.IsDBNull(row["MediaType"]) ? Convert.ToInt32(row["MediaType"]) : 0,
                        Status = row["Status"].ToString(),
                        WeddingDate = !Convert.IsDBNull(row["WeddingDate"]) ? (DateTime?)Convert.ToDateTime(row["WeddingDate"]) : null,
                        Startdate = !Convert.IsDBNull(row["VerifiedDate"]) ? (DateTime?)Convert.ToDateTime(row["VerifiedDate"]) : null
                    });
                }
            }
            return Json(successStoryList, JsonRequestBehavior.AllowGet);
        }


        // for the documet verfication list 
        [HttpGet]
        public async Task<JsonResult> GetDocumentVerificationData()
        {
            var documentList = new List<object>();
            var bal = new AdminBal ();
            DataSet ds = await bal.GetDocuments();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    documentList.Add(new
                    {
                        //Reason = row["Reason"].ToString(),
                        //UserCode = row["UserCode"].ToString(),
                        //FullName = row["FullName"].ToString(),
                        //Email = row["Email"].ToString(),
                        //DocumentType = row["DocumentType"].ToString(),
                        //DocumnetId = !Convert.IsDBNull(row["DocumnetId"]) ? Convert.ToInt32(row["DocumnetId"]) : 0,
                        //Status = row["Status"].ToString(),
                        //Date = !Convert.IsDBNull(row["RegisterDate"]) ? (DateTime?)Convert.ToDateTime(row["RegisterDate"]) : null,
                        //Startdate = !Convert.IsDBNull(row["VerifiedDate"]) ? (DateTime?)Convert.ToDateTime(row["VerifiedDate"]) : null,
                        //DocumentPDF = row["DocumentPdf"].ToString()



                        Reason = row["Reason"].ToString(),
                        UserCode = row["UserCode"].ToString(),
                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),


                        DocumentType = row["DocumentType"].ToString(),
                        DocumnetId = Convert.ToInt32(row["DocumentId"].ToString()),
                        Status = row["Status"].ToString(),

                        Date = row["RegisterDate"] != DBNull.Value ? Convert.ToDateTime(row["RegisterDate"]).Date : (DateTime?)null,

                        Startdate = row["VerifiedDate"] != DBNull.Value
    ? Convert.ToDateTime(row["VerifiedDate"])
    : DateTime.MinValue,

                        DocumentPDF = row["DocumentPdf"].ToString(),

                    });
                }
            }
            return Json(documentList, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public async Task<JsonResult> GetSuspiciousActivityData()
        {
            List<AdminProperties> SuspeciousActivityList = new List<AdminProperties>();
            AdminBal  bal = new AdminBal ();
            DataSet ds = await bal.GetSuspeciuos();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    SuspeciousActivityList.Add(new AdminProperties
                    {
                        ReporterCode = row["ReporterName"].ToString(),
                        // --- FIX START ---
                        // Safely convert ReportId to prevent server errors on NULL values
                        ReportId = row["ReportId"] != DBNull.Value && int.TryParse(Convert.ToString(row["ReportId"]), out int reportId) ? reportId : 0,
                        // --- FIX END ---
                        UserCode = row["ReportedCode"].ToString(),
                        FullName = row["FullName"].ToString(),
                        Gender = row["Gender"].ToString(),
                        MobileNumber = row["MobileNumber"].ToString(),
                        Reason = row["Reason"].ToString(),
                        Status = row["Status"].ToString(),
                        Date = row["Date"] != DBNull.Value ? Convert.ToDateTime(row["Date"]).Date : (DateTime?)null,
                        Startdate = row["ActionDate"] != DBNull.Value ? Convert.ToDateTime(row["ActionDate"]) : DateTime.MinValue,
                    });
                }
            }
            return Json(SuspeciousActivityList, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public async Task<JsonResult> GetPlanDatalist()
        {
            List<AdminProperties> Planlist = new List<AdminProperties>();
            AdminBal  bal = new AdminBal ();
            DataSet ds = await bal.GetallPlans();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    Planlist.Add(new AdminProperties
                    {

                        Duration = row["Duration"].ToString(),
                        Amount = row["Amount"].ToString(),


                        PlanName = row["PlanName"].ToString(),
                        Status = row["Status"].ToString(),

                        Date = row["RegisterDate"] != DBNull.Value ? Convert.ToDateTime(row["RegisterDate"]).Date : (DateTime?)null,
                        UserId = Convert.ToInt32(row["CurrentUsers"].ToString()),
                        PlanId = Convert.ToInt32(row["PlanId"].ToString()),


                        //Duration = row["Duration"].ToString(),
                        //Amount = row["Amount"].ToString(),
                        //PlanName = row["PlanName"].ToString(),
                        //Status = row["Status"].ToString(),
                        //Date = row["RegisterDate"] != DBNull.Value ? Convert.ToDateTime(row["RegisterDate"]).Date : (DateTime?)null,

                        //// --- FIX START ---
                        //// Safely convert any object to string before parsing
                        //UserId = row["CurrentUsers"] != DBNull.Value && int.TryParse(Convert.ToString(row["CurrentUsers"]), out int currentUsers) ? currentUsers : 0,
                        //PlanId = row["PlanId"] != DBNull.Value && int.TryParse(Convert.ToString(row["PlanId"]), out int planId) ? planId : 0
                        // --- FIX END ---
                    });
                }
            }
            return Json(Planlist, JsonRequestBehavior.AllowGet);
        }
        // for the transaction list 
        [HttpGet]
        public async Task<JsonResult> GetTransactionData()
        {
            List<AdminProperties> transactionList = new List<AdminProperties>();
            AdminBal bal = new AdminBal();

            // Fetches all plans and their durations into a dictionary for efficient lookup
            DataSet dsPlans = await bal.GetAllPlansSD(); // Assumes this method exists
            var planDurations = new Dictionary<int, string>();
            if (dsPlans.Tables.Count > 0)
            {
                foreach (DataRow planRow in dsPlans.Tables[0].Rows)
                {
                    int planId = Convert.ToInt32(planRow["PlanId"]);
                    string duration = planRow["Duration"].ToString();
                    if (!planDurations.ContainsKey(planId))
                    {
                        planDurations.Add(planId, duration);
                    }
                }
            }

            DataSet ds = await bal.GetallTransactions();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    var transaction = new AdminProperties
                    {
                        Amount  = row["Amount"].ToString(),
                        PlanId = Convert.ToInt32(row["PlanId"]),
                        UserCode = row["UserCode"].ToString(),
                        Email = row["Email"].ToString(),
                        UserName = row["FullName"].ToString(),
                        PlanName = row["PlanName"].ToString(),
                        TransactionId = row["TransactionId"].ToString(),
                        Date = row["Date"] != DBNull.Value ? Convert.ToDateTime(row["Date"]) : (DateTime?)null,
                        OrderId = row["OrderId"].ToString(),
                        PaymentMethod = row["PaymentMethod"].ToString(),
                    };

                    // Calculate Expiry Date and Status using your provided method
                    if (transaction.Date.HasValue && planDurations.ContainsKey(transaction.PlanId))
                    {
                        string duration = planDurations[transaction.PlanId];

                        // Call your existing helper method
                        object expiryResult = CalculateExpiryDate(transaction.Date.Value, duration);

                        if (expiryResult is DateTime expiry)
                        {
                            transaction.ExpiryDate = expiry.ToString("yyyy-MM-dd"); // Standard format for JS
                            transaction.Status = expiry.Date >= DateTime.Now.Date ? "Active" : "Expired";
                        }
                        else if (expiryResult is string expiryString && expiryString == "Lifetime")
                        {
                            transaction.ExpiryDate = "Lifetime";
                            transaction.Status = "Active";
                        }
                        else // Handles DBNull.Value or other cases
                        {
                            transaction.ExpiryDate = "N/A";
                            transaction.Status = "N/A";
                        }
                    }
                    else
                    {
                        transaction.ExpiryDate = "N/A";
                        transaction.Status = "N/A";
                    }

                    transactionList.Add(transaction);
                }
            }
            return Json(transactionList, JsonRequestBehavior.AllowGet);
        }





        // feedback
        [HttpGet]
        public async Task<JsonResult> GetFeedbackData()
        {
            List<AdminProperties> feedbackList = new List<AdminProperties>();
            AdminBal  bal = new AdminBal ();
            DataSet ds = await bal.GetAllFeedbackGZ();

            if (ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];
                int sr = 1;
                foreach (DataRow row in dt.Rows)
                {
                    feedbackList.Add(new AdminProperties
                    {
                        SrNo = sr++,
                        UserName = row["FullName"].ToString(),
                        Feedback = row["Feedback"].ToString(),
                        Rating = Convert.ToInt32(row["Rating"]),
                        Date = row["Date"] != DBNull.Value ? Convert.ToDateTime(row["Date"]).Date : (DateTime?)null
                    });
                }
            }
            return Json(feedbackList, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<JsonResult> GetUserData()
        {
            var AdminBal  = new AdminBal ();
            var users = await AdminBal .GetAllUsers();

            // Manually create a list of objects to ensure data is clean for JSON serialization
            var safeUsers = users.Select(u => new
            {
                u.UserCode,
                u.FullName,
                u.Email,
                u.Gender,
                u.MobileNumber,
                // --- FIX START ---
                // Use Convert.IsDBNull() for a safe check against DBNull.Value
                Age = Convert.IsDBNull(u.Age) ? (int?)null : Convert.ToInt32(u.Age),
                // --- FIX END ---
                u.ProfileCreatedDate,
                u.MaritalStatus
            }).ToList();

            return Json(safeUsers, JsonRequestBehavior.AllowGet);
        }

    }
    public class BroadcastViewModel
    {
        public string Subject { get; set; }
        public string Message { get; set; }
        public string Audience { get; set; }
        public string CustomEmail { get; set; }
    }

}