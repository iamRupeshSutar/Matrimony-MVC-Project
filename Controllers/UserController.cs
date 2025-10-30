using AdminLayer;
using AnshVivah;
using Google.Cloud.Dialogflow.V2;
using GSTLibrary;
using Microsoft.Ajax.Utilities;
using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;

using System.Web.Mvc;

using static GSTLibrary.User;

namespace AnshVivah.Controllers
{
    public class UserController : Controller
    {
        BALUser objbal = new BALUser();
        SendEmail sendEmail = new SendEmail();

        [HttpGet]
        public async Task<ActionResult> Index()
        {
            // Part 1: Get Active Plans for the upgrade list
            DataSet UserUpgrade = await objbal.GetActivePlansSD();
            List<User> Userupgradelist = new List<User>();
            if (UserUpgrade != null && UserUpgrade.Tables.Count > 0 && UserUpgrade.Tables[0].Rows.Count > 0)
            {
                DataTable dt = UserUpgrade.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    Userupgradelist.Add(new User
                    {
                        PlanName = row["PlanName"].ToString(),
                        Amount = row["Amount"].ToString(),
                        Duration = row["Duration"].ToString(),
                        IsbestValue = int.TryParse(row["IsBestValue"]?.ToString(), out var isBestValue) ? isBestValue : 0,
                        PlanId = int.Parse(row["PlanId"].ToString()),
                        InterestSD = int.Parse(row["interest"].ToString()),
                        ProfileCardSD = int.Parse(row["profilecards"].ToString()),
                        MessageLimitSD = int.Parse(row["MessageLimit"].ToString()),
                        ViewProfileSD = int.Parse(row["viewprofile"].ToString()),
                        MessagePersonSD = int.Parse(row["MessagePerson"].ToString()),
                    });
                }
            }
            ViewBag.UserupgradeList = Userupgradelist;


            // for getting the feedback in the index page
            DataSet feedback = await objbal.GetFeedbackSD();
            List<User> feedbacklist = new List<User>();
            if (feedback != null && feedback.Tables.Count > 0 && feedback.Tables[0].Rows.Count > 0)
            {
                DataTable dt = feedback.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    feedbacklist.Add(new User
                    {
                        FullName = row["FullName"].ToString(),
                        Feedback = row["Feedback"].ToString(),
                        Photo = row["Photo"].ToString(),
                        UserCode = row["UserCode"].ToString(),
                        Rating = int.Parse(row["Rating"].ToString()),
                        Startdatestr = row["Date"].ToString(),
                    });
                }
            }
            ViewBag.FeedbackList = feedbacklist;

            // Part 2: Get and process Success Stories
            DataSet ds = await objbal.GetAllSuccessStories();
            DataTable reorderedSuccessStories = null;

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataTable allData = ds.Tables[0];
                var photos = allData.AsEnumerable().Where(r => r["MediaType"].ToString() == "0").ToList();
                var videos = allData.AsEnumerable().Where(r => r["MediaType"].ToString() == "1").ToList();

                reorderedSuccessStories = allData.Clone();
                int max = Math.Max(photos.Count, videos.Count);

                for (int i = 0; i < max; i++)
                {
                    if (i < photos.Count) reorderedSuccessStories.ImportRow(photos[i]);
                    if (i < videos.Count) reorderedSuccessStories.ImportRow(videos[i]);
                }
            }

            // ✅ BADLAV 1: Success Stories ko ViewBag mein daalein
            ViewBag.SuccessStories = reorderedSuccessStories;

            // Part 3: Get Religions list (Yeh Guest Search ke liye zaroori hai)
            ViewBag.Religions = await objbal.GetReligionListAsync();

            // ✅ BADLAV 2: View ko ek naya User object pass karein, na ki DataTable
            return View(new User());
        }

        // GET: User/Login
        // Displays the login/signup page
        public ActionResult Login(string form = "login", string message = null)
        {
            ViewBag.ActiveForm = form; // "login" or "signup"
            ViewBag.LoginMessage = message;

            // If coming from search with login_required message
            if (message == "login_required")
            {
                ViewBag.LoginMessage = "You need to login first to search for matches";
            }

            return View();
        }


        [HttpGet]
        public ActionResult Login(string form = "login")
        {
            // This allows the page to default to the login or signup form based on the URL
            ViewBag.ActiveForm = form;

            // Create an instance of the wrapper view model and pass it to the view
            var model = new LoginRegisterViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginRegisterViewModel wrapperModel)
        {
            var model = wrapperModel.Login;

            if (!ModelState.IsValidField("Login.Email") || !ModelState.IsValidField("Login.Password"))
            {
                ViewBag.ActiveForm = "login";
                return View(wrapperModel);
            }

            // 1. Attempt to log in as a regular user
            DataSet ds = await objbal.LoginUser(model);

            // 2. Analyze the result from the user login attempt
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                string loginStatus = row["LoginStatus"].ToString();

                switch (loginStatus)
                {
                    case "Success":
                        // User is valid, set session and redirect
                        var userModel = new User
                        {
                            UserCode = row["UserCode"].ToString(),
                            FullName = row["FullName"].ToString(),
                            Email = row["Email"].ToString()
                        };

                        Session["UserCode"] = userModel.UserCode;
                        Session["FullName"] = userModel.FullName;
                        Session["Email"] = userModel.Email;
                        Session["UserModel"] = userModel;

                        bool hasPrefs = await objbal.CheckUserPreferencesAsync(userModel.UserCode);
                        Session["HasPreferences"] = hasPrefs;


                        return RedirectToAction("Dashboard");

                    case "Banned":
                    case "Suspended":
                        // IMPORTANT: A specific status was found for the user.
                        // Show the detailed message from the database and STOP.
                        ModelState.AddModelError("", row["Message"].ToString());
                        ViewBag.ActiveForm = "login";
                        return View(wrapperModel); // Exit the method here.

                        // For other cases like "Invalid Password" or "User Not Found",
                        // we do nothing and let the code proceed to the admin check.
                }
            }

            // 3. If user login was not successful (and not Banned/Suspended), try an Admin login
            var adminResult = await objbal.LoginAsync(model);
            if (adminResult != null)
            {
                Session["UserCode"] = adminResult.EmpCode;
                Session["Email"] = adminResult.EmpEmail;
                Session["Name"] = adminResult.EmpFullName;
                Session["UserRole"] = "Admin";
                return RedirectToAction("Dashboard", "Admin");
            }

            // 4. If BOTH user and admin logins have failed, now we show the generic error
            ModelState.AddModelError("", "Invalid email or password.");
            ViewBag.ActiveForm = "login";
            return View(wrapperModel);
        }

        // POST: User/Register
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Register(RegisterViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        ViewBag.ActiveForm = "signup";
        //        // Return the Login view with the model to show validation errors
        //        return View("Login", model);
        //    }

        //    // TODO: Add your user creation logic here

        //    TempData["SuccessMessage"] = "Registration successful! Please log in.";
        //    return RedirectToAction("Login");
        //}


        [HttpGet]
        public ActionResult ForgotPassword()
        {
            ViewBag.CurrentStep = "email"; // Start at the email step
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> SendOTP(ForgotPasswordViewModel model)
        {
            if (string.IsNullOrEmpty(model.Email))
            {
                return Json(new { success = false, message = "Email is required." });
            }

            // Replace with your class name
            DataSet userDataSet = await objbal.ForgotPasswordCheck(model);

            if (userDataSet != null && userDataSet.Tables.Count > 0 && userDataSet.Tables[0].Rows.Count > 0)
            {
                // --- USER FOUND, PREPARE AND SEND OTP EMAIL ---

                // 1. Get user's name and generate OTP
                string fullName = userDataSet.Tables[0].Rows[0]["FullName"].ToString();
                string userCode = userDataSet.Tables[0].Rows[0]["UserCode"].ToString();
                Session["UserCode"] = userCode; // <-- ADD THIS LINE
                string otp = GenerateYourOtp(); // Your OTP generation logic

                // 2. Store the OTP securely for verification in the next step
                Session["OTP"] = otp;
                Session["OTP_Email"] = model.Email;

                // 3. Create the professional email subject and body
                string subject = "Your ANSH Vivah Verification Code";
                string body = $@"
<html>
<body style=""font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4;"">
    <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">
        <tr>
            <td align=""center"" style=""padding: 20px 0;"">
                <table width=""600"" border=""0"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #ffffff; border-radius: 8px; box-shadow: 0 4px 8px rgba(0,0,0,0.1);"">
                    <tr>
                        <td align=""center"" style=""padding: 20px; background-color: #8A2BE2; color: #ffffff; border-top-left-radius: 8px; border-top-right-radius: 8px;"">
                            <h1 style=""margin: 0;"">ANSH Vivah</h1>
                        </td>
                    </tr>
                    <tr>
                        <td style=""padding: 40px 30px;"">
                            <h2 style=""color: #333333;"">Password Reset Request</h2>
                            <p style=""color: #555555; line-height: 1.6;"">Dear {fullName},</p>
                            <p style=""color: #555555; line-height: 1.6;"">We received a request to reset your password. Please use the verification code below to proceed. This code is valid for 10 minutes.</p>
                            <div style=""text-align: center; margin: 30px 0;"">
                                <span style=""display: inline-block; font-size: 24px; font-weight: bold; color: #ffffff; background-color: #8A2BE2; padding: 10px 20px; border-radius: 5px; letter-spacing: 5px;"">
                                    {otp}
                                </span>
                            </div>
                            <p style=""color: #555555; line-height: 1.6;"">If you did not request this code, please ignore this email or contact support if you have concerns.</p>
                        </td>
                    </tr>
                    <tr>
                        <td align=""center"" style=""padding: 20px; font-size: 12px; color: #999999; background-color: #f4f4f4; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px;"">
                            <p>Best regards,<br/>The ANSH Vivah Team</p>
                            <p>&copy; {DateTime.Now.Year} ANSH Vivah. All rights reserved.</p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";

                // 4. Send the email using your existing method

                sendEmail.Emailas(model.Email, body, subject);

                // 5. Return success
                return Json(new { success = true });
            }
            else
            {
                // --- USER NOT FOUND ---
                return Json(new { success = false, message = "No account found with this email address." });
            }
        }

        private string GenerateYourOtp()
        {
            return new Random().Next(100000, 999999).ToString();
        }
        // Add this method to your UserController.cs

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult VerifyOTPSD(ForgotPasswordViewModel model)
        {
            try
            {
                // 1. Retrieve the OTP and Email stored in the session when it was sent
                var sessionOtp = Session["OTP"]?.ToString();
                var sessionEmail = Session["OTP_Email"]?.ToString();

                // 2. Security Check: Ensure the session hasn't expired
                if (sessionOtp == null || sessionEmail == null)
                {
                    return Json(new { success = false, message = "Your session has expired. Please request a new OTP." });
                }

                // 3. Security Check: Verify that the email from the form matches the email in the session
                if (model.Email != sessionEmail)
                {
                    return Json(new { success = false, message = "There was a security issue. Please start over." });
                }

                // 4. Core Logic: Compare the user's submitted OTP with the one stored in the session
                if (model.OTP == sessionOtp)
                {
                    // --- SUCCESS ---
                    // The OTP is correct. We don't clear the session OTP yet because
                    // the ResetPassword step will need it for a final security check.
                    return Json(new { success = true });
                }
                else
                {
                    // --- FAILURE ---
                    // The OTP was incorrect.
                    return Json(new { success = false, message = "Invalid OTP. Please check the code and try again." });
                }
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                System.Diagnostics.Debug.WriteLine($"Error in VerifyOTP: {ex.Message}");
                // Return a generic error message to the user
                return Json(new { success = false, message = "An unexpected server error occurred. Please try again later." });
            }
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ForgotPasswordViewModel model)
        {
            // 1. Security Check: Ensure the OTP and Email are still valid in the session
            var sessionOtp = Session["OTP"]?.ToString();
            var sessionEmail = Session["OTP_Email"]?.ToString();
            if (model.OTP != sessionOtp || model.Email != sessionEmail)
            {
                // If session is invalid, force user to start over for security
                TempData["ErrorMessage"] = "Your session has expired. Please start over.";
                return RedirectToAction("ForgotPassword");
            }

            // 2. Model Validation: Check if NewPassword and ConfirmPassword are valid and match
            if (ModelState.IsValid)
            {
                // 3. Prepare data for your business layer
                User userToUpdate = new User // Assuming a 'User' model class exists
                {
                    UserCode = Session["UserCode"]?.ToString(),
                    Email = model.Email,
                    // CRITICAL: Always hash passwords before storing them!
                    Password = HashYourPassword(model.NewPassword)
                };

                // 4. Call your business access method

                bool isSuccess = await objbal.ChangePasswordSd(userToUpdate);

                // 5. Handle the result
                if (isSuccess)
                {
                    TempData["SuccessMessage"] = "Your password has been changed successfully!";
                    Session.Clear(); // Clear all session data after successful password change
                    return RedirectToAction("Login", "User");
                }
                else
                {
                    // If the database update fails for some reason
                    ModelState.AddModelError("", "Could not update your password. Please try again.");
                }
            }

            // 6. If ModelState is invalid (e.g., passwords don't match), return to the view
            // The view will automatically show the validation errors.
            return View("ForgotPassword", model);
        }

        // IMPORTANT: Placeholder for your password hashing function
        private string HashYourPassword(string plainPassword)
        {
            // Use a strong, modern hashing library like BCrypt.Net or ASP.NET Core Identity's hasher.
            // NEVER store plain text passwords.
            // Example with BCrypt.Net: return BCrypt.Net.BCrypt.HashPassword(plainPassword);
            return plainPassword; // Replace this with a real hashing implementation!
        }

        // Action to show reset password form
        public ActionResult ResetPassword()
        {
            if (TempData["Email"] == null)
            {
                return RedirectToAction("ForgotPassword");
            }

            var model = new ForgotPasswordViewModel
            {
                Email = TempData["Email"].ToString()
            };

            return View(model);
        }



        //public async Task<ActionResult> Dashboard()
        //{
        //    ViewBag.ActiveMainSection = "Dashboard";

        //    if (Session["UserCode"] == null)
        //    {
        //        // If the user's session has expired, redirect them to the login page.
        //        return RedirectToAction("Index"); // Or your login action
        //    }
        //    var usercode = "";
        //    try
        //    {
        //        usercode = Session["UserCode"].ToString(); // Get UserCode from session
        //    }
        //    catch
        //    {
        //        return RedirectToAction("Index"); // Or your login action
        //    }
        //    //dummy usercode 


        //    User u = new User
        //    {
        //        UserCode = usercode
        //    };
        //    User obj = new User(u);

        //    string gender = "";

        //    // for displaying the user profile information
        //    DataSet Userdata = await objbal.GetDashboardInfoUserSD(u);



        //    // for displaying the user chat information
        //    DataSet Userchat = await objbal.GetChatSD(u);


        //    // for getting the chat and intrestlimit for the user 
        //    DataSet CurrentUserFeatures = await objbal.GetFeaturesofCurrentUserSD(u);
        //    // --- Populate ViewBag.UserProfile ---
        //    User userProfile = null; // Initialize to null
        //    if (Userdata != null && Userdata.Tables.Count > 0 && Userdata.Tables[0].Rows.Count > 0)
        //    {
        //        DataRow userRow = Userdata.Tables[0].Rows[0]; // Assuming only one user row for the dashboard

        //        userProfile = new User
        //        {
        //            // Assuming 'userRow' is a DataRow containing the results of your query
        //            // And assuming this is part of creating an instance of a 'User' or 'UserProfile' class

        //            UserId = Convert.ToInt32(userRow["UserId"]),
        //            UserCode = userRow["UserCode"].ToString(),
        //            FullName = userRow["FullName"].ToString(),
        //            Email = userRow["Email"].ToString(),
        //            ProfilePhoto = userRow["Photo"].ToString(), // 'Photo' is still selected via PH.Photo
        //            ProfileStatusId = Convert.ToInt32(userRow["ProfileStatusId"]),
        //            Bio = userRow["Bio"] != DBNull.Value ? userRow["Bio"].ToString() : null,
        //            RegistrationDate = Convert.ToDateTime(userRow["RegistrationDate"]), // Matches SQL 'RegistrationDate'
        //            PlanId = Convert.ToInt32(userRow["PlanId"]),
        //            Gender = userRow["Gender"].ToString(),



        //            DOB = Convert.ToDateTime(userRow["DOB"]),

        //            WorkingAs = userRow["WorkingAs"].ToString(),

        //            PlanName = userRow["PlanName"].ToString(),
        //            Status = userRow["ProfileStatus"].ToString(),

        //            CityName = userRow["CityName"].ToString(),
        //            StateName = userRow["StateName"].ToString(),
        //            CountryName = userRow["CountryName"].ToString(),

        //        };
        //        Session["Photo"] = userRow["Photo"].ToString();
        //        Session["UserName"] = userProfile.FullName; // Store FullName in session for later use
        //        gender = userRow["Gender"].ToString();
        //    }
        //    ViewBag.UserProfile = userProfile;
        //    ViewBag.gender = gender;



        //    // 4. GET ALREADY SENT INTERESTS (Your Existing Logic)
        //    //var interestList = await _bal.GetSentInterestCodesAsync(usercode);
        //    //ViewBag.InterestSentList = interestList;





        //    ///<summary>
        //    /// for testing the activiyt i am going to add another activiyt count in it 
        //    /// </summary>
        //    /// 
        //    DataSet dsCounts = await objbal.GetUserActivityCountsSD1(u);

        //    var activityCountsList = new List<ActivityCountSD>();
        //    if (dsCounts != null && dsCounts.Tables.Count > 0 && dsCounts.Tables[0].Rows.Count > 0)
        //    {
        //        foreach (DataRow row in dsCounts.Tables[0].Rows)
        //        {
        //            activityCountsList.Add(new ActivityCountSD
        //            {
        //                CategorySD = row["Category"].ToString(),
        //                LabelSD = row["Label"].ToString(),
        //                CountSD = Convert.ToInt32(row["Count"]),
        //                HasNewSD = Convert.ToInt32(row["HasNew"])
        //            });
        //        }
        //    }

        //    // This passes the FULL list to the view for the "My Activity" slider
        //    ViewBag.UserActivityCounts = activityCountsList;

        //    // for returning the chat 
        //    List<User> chat = new List<User>();

        //    if (Userchat != null && Userchat.Tables.Count > 0 && Userchat.Tables[0].Rows.Count > 0)
        //    {

        //        DataTable dt = Userchat.Tables[0];
        //        foreach (DataRow row in dt.Rows)
        //        {
        //            chat.Add(new User
        //            {
        //                // Assuming 'userRow' is a DataRow containing the results of your query
        //                // And assuming this is part of creating an instance of a 'User' or 'UserProfile' class
        //                UserCode = row["OtherUserCode"].ToString(),
        //                FullName = row["FullName"].ToString(),
        //                Message = row["Message"].ToString(),
        //                Startdatestr = row["FormattedDate"].ToString(),
        //                Photo = row["Photo"].ToString()



        //            });
        //        }
        //    }
        //    ViewBag.UserChatSD = chat; // A

        //    string totalMatches = "0";
        //    List<User> matches = new List<User>();
        //    DataSet UserMatches = await objbal.GetMatchesSD(u);
        //    DataSet PremiumMatches = await objbal.GetPremiumMatchesSD(u);
        //    // In your Controller Action (this is the final, clean code)

        //    if (UserMatches != null && UserMatches.Tables.Count > 0 && UserMatches.Tables[0].Rows.Count > 0)
        //    {
        //        DataTable dt = UserMatches.Tables[0];
        //        foreach (DataRow row in dt.Rows)
        //        {
        //            User interestCheckUser = new User
        //            {
        //                SenderCode = usercode, // The logged-in user
        //                ReceiverCode = row["UserCode"].ToString() // The user from the match list
        //            };

        //            // This call is now clean and directly returns the string status
        //            string currentInterestStatus = await objbal.DetectIntrestSD(interestCheckUser);

        //            matches.Add(new User
        //            {
        //                Email = row["Email"].ToString(),
        //                FullName = row["FullName"].ToString(),
        //                UserCode = row["UserCode"].ToString(),
        //                Photo = row["Photo"].ToString(),
        //                Height = row["Height"].ToString(),
        //                WorkingAs = row["WorkingAs"].ToString(),
        //                CityName = row["CityName"].ToString(),
        //                CountryName = row["CountryName"].ToString(),
        //                MaxAge = int.TryParse(row["Age"].ToString(), out int maxAge) ? maxAge : 0,
        //                TotalMatchsSD = row["TotalMatches"].ToString(),

        //                // Assign the status to your User object
        //                Status = currentInterestStatus
        //            });
        //            totalMatches = row["TotalMatches"].ToString();
        //        }
        //        ViewBag.UserMatchesSD = matches;
        //        ViewBag.TotalMatchesSD = totalMatches;
        //    }

        //    // For Premium Matches
        //    List<User> premiumMatches = new List<User>();

        //    // In your Controller Action

        //    if (PremiumMatches != null && PremiumMatches.Tables.Count > 0 && PremiumMatches.Tables[0].Rows.Count > 0)
        //    {
        //        DataTable dt = PremiumMatches.Tables[0];
        //        foreach (DataRow row in dt.Rows)
        //        {
        //            // 1. Create the user object for the check.
        //            User interestCheckUser = new User
        //            {
        //                // 'usercode' is the currently logged-in user (the sender)
        //                SenderCode = usercode,
        //                // The UserCode from the current row is the premium match (the receiver)
        //                ReceiverCode = row["UserCode"].ToString()
        //            };

        //            // 2. Directly await the status string from your BAL method.
        //            //    This is clean and efficient.
        //            string currentInterestStatus = await objbal.DetectIntrestSD(interestCheckUser);

        //            // 3. Add the new User to your list, including the correct interest status.
        //            premiumMatches.Add(new User
        //            {
        //                Email = row["Email"].ToString(),
        //                FullName = row["FullName"].ToString(),
        //                UserCode = row["UserCode"].ToString(),
        //                Photo = row["Photo"].ToString(),
        //                Height = row["Height"].ToString(),
        //                WorkingAs = row["WorkingAs"].ToString(),
        //                CityName = row["CityName"].ToString(),
        //                CountryName = row["CountryName"].ToString(),
        //                MaxAge = int.TryParse(row["Age"].ToString(), out int maxAge) ? maxAge : 0,

        //                // ---[ SAVE THE STRING RESULT HERE ]---
        //                Status = currentInterestStatus
        //            });
        //        }
        //        ViewBag.PremiumMatchesSD = premiumMatches;
        //    }


        //    List<UserChatFeatures> CurrentFeatures = new List<UserChatFeatures>();



        //    // for getting the current user features
        //    if (CurrentUserFeatures != null && CurrentUserFeatures.Tables.Count > 0 && CurrentUserFeatures.Tables[0].Rows.Count > 0)
        //    {
        //        DataTable dt = CurrentUserFeatures.Tables[0];

        //        foreach (DataRow row in dt.Rows)
        //        {
        //            CurrentFeatures.Add(new UserChatFeatures
        //            {
        //                // Map the SQL columns to your C# object properties.
        //                // It's crucial to use the column names (aliases) from your SQL SELECT statement.
        //                CansendInterest = row["CanSendInterest"] != DBNull.Value ? Convert.ToInt32(row["CanSendInterest"]) : 0,
        //                CanSendMessagetoPersonLimit = row["CanSendMessageToPersonLimit"] != DBNull.Value ? Convert.ToInt32(row["CanSendMessageToPersonLimit"]) : 0,
        //                PerPersonMessageLimit = row["CanSendMessagePerPersonLimit"] != DBNull.Value ? Convert.ToInt32(row["CanSendMessagePerPersonLimit"]) : 0,
        //                InterestCountSinceStartDate = row["InterestCountSinceStartDate"] != DBNull.Value ? Convert.ToInt32(row["InterestCountSinceStartDate"]) : 0,
        //                MessagedUser = row["MessagedUser"] != DBNull.Value ? row["MessagedUser"].ToString() : null,
        //                MessagesSentToThisUser = row["MessagesSentToUser"] != DBNull.Value ? Convert.ToInt32(row["MessagesSentToUser"]) : 0
        //            });
        //        }
        //        ViewBag.CurrentFeatures = CurrentFeatures; // A
        //    }



        //    return View();
        //}






        /// <summary>
        ///  from this  Sachin Ajax dashboard code 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        /// 

        /// All data will be loaded via AJAX calls to the other actions in this controller.
        /// </summary>
        public ActionResult Dashboard()
        {
            ViewBag.ActiveMainSection = "Dashboard";
            if (Session["UserCode"] == null)
            {
                return RedirectToAction("Index"); // Or your login action
            }
            return View();
        }


        [HttpPost]
        public async Task<JsonResult> CheckProfileCompleteness()
        {
            try
            {
                // --- 2. Call the Business Access Layer (BAL) ---
                User u = new User
                {
                    UserCode = Session["UserCode"].ToString()
                };

                DataSet ds = await objbal.ProfileCheckSD(u);

                // --- 3. Process the DataSet returned from the BAL ---
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];

                    // --- 4. Create a model for the JSON response data ---
                    var responseData = new ProfileCompletenessViewModel
                    {
                        TotalFields = Convert.ToInt32(row["TotalColumns"]),
                        FilledFields = Convert.ToInt32(row["FilledColumns"]),
                        Percentage = Convert.ToDecimal(row["ProfileCompletionPercent"])
                    };

                    // Returns a JSON object with success status and the data payload
                    return Json(new { success = true, data = responseData });
                }
                else
                {
                    // If the stored procedure returns no rows, indicate failure.
                    return Json(new { success = false, message = $"No profile data found for UserCode:" });
                }
            }
            catch (Exception ex)
            {
                // --- 5. Graceful Error Handling ---
                // In a real application, you should log the exception `ex` here.
                return Json(new { success = false, message = "An internal server error occurred." });
            }

        }

        // NEW ACTION to dynamically load the upgrade partial view
        public ActionResult GetUpgradePlanPartial()
        {
            // This action simply returns the partial view's HTML.
            // The AJAX call in the dashboard will inject this HTML into the page.
            return PartialView("_UpgradePlanPartial");
        }

        /// <summary>
        /// A helper method to get the current user's code from the session.
        /// </summary>
        private string GetCurrentUserCode()
        {
            return Session["UserCode"]?.ToString();
        }

        /// <summary>
        /// Fetches the main user profile card data.
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetUserProfile()
        {
            var usercode = GetCurrentUserCode();
            if (string.IsNullOrEmpty(usercode))
            {
                return Json(new { success = false, message = "Session expired." }, JsonRequestBehavior.AllowGet);
            }

            User u = new User { UserCode = usercode };
            DataSet userdata = await objbal.GetDashboardInfoUserSD(u);

            if (userdata != null && userdata.Tables.Count > 0 && userdata.Tables[0].Rows.Count > 0)
            {
                DataRow userRow = userdata.Tables[0].Rows[0];
                var userProfile = new
                {
                    UserId = Convert.ToInt32(userRow["UserId"]),
                    UserCode = userRow["UserCode"].ToString(),
                    FullName = userRow["FullName"].ToString(),
                    Email = userRow["Email"].ToString(),
                    ProfilePhoto = userRow["Photo"].ToString(),
                    ProfileStatusId = Convert.ToInt32(userRow["ProfileStatusId"]),
                    Bio = userRow["Bio"] != DBNull.Value ? userRow["Bio"].ToString() : null,
                    RegistrationDate = Convert.ToDateTime(userRow["RegistrationDate"]),
                    PlanId = Convert.ToInt32(userRow["PlanId"]),
                    Gender = userRow["Gender"].ToString(),
                    DOB = Convert.ToDateTime(userRow["DOB"]),
                    WorkingAs = userRow["WorkingAs"].ToString(),
                    PlanName = userRow["PlanName"].ToString(),
                    Status = userRow["ProfileStatus"].ToString(),
                    CityName = userRow["CityName"].ToString(),
                    StateName = userRow["StateName"].ToString(),
                    CountryName = userRow["CountryName"].ToString(),
                };

                Session["Photo"] = userProfile.ProfilePhoto;
                Session["UserName"] = userProfile.FullName;

                return Json(new { success = true, profile = userProfile }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { success = false, message = "User not found." }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetches the user's activity counts.
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetActivityCounts()
        {
            var usercode = GetCurrentUserCode();
            if (string.IsNullOrEmpty(usercode)) return Json(new { success = false }, JsonRequestBehavior.AllowGet);

            User u = new User { UserCode = usercode };
            DataSet dsCounts = await objbal.GetUserActivityCountsSD1(u);
            var activityCountsList = new List<ActivityCountSD>();

            if (dsCounts != null && dsCounts.Tables.Count > 0 && dsCounts.Tables[0].Rows.Count > 0)
            {
                activityCountsList = dsCounts.Tables[0].AsEnumerable().Select(row => new ActivityCountSD
                {
                    CategorySD = row["Category"].ToString(),
                    LabelSD = row["Label"].ToString(),
                    CountSD = Convert.ToInt32(row["Count"]),
                    HasNewSD = Convert.ToInt32(row["HasNew"])
                }).ToList();
            }
            return Json(new { success = true, activities = activityCountsList }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetches the user's regular matches and checks interest status for each.
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetMatches()
        {
            var usercode = GetCurrentUserCode();
            if (string.IsNullOrEmpty(usercode)) return Json(new { success = false }, JsonRequestBehavior.AllowGet);

            User u = new User { UserCode = usercode };
            DataSet userMatchesData = await objbal.GetMatchesSD(u);
            List<User> matches = new List<User>();

            if (userMatchesData != null && userMatchesData.Tables.Count > 0 && userMatchesData.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in userMatchesData.Tables[0].Rows)
                {
                    User interestCheckUser = new User
                    {
                        SenderCode = usercode,
                        ReceiverCode = row["UserCode"].ToString()
                    };

                    string currentInterestStatus = await objbal.DetectIntrestSD(interestCheckUser);

                    matches.Add(new User
                    {
                        Email = row["Email"].ToString(),
                        FullName = row["FullName"].ToString(),
                        UserCode = row["UserCode"].ToString(),
                        Photo = row["Photo"].ToString(),
                        Height = row["Height"].ToString(),
                        WorkingAs = row["WorkingAs"].ToString(),
                        CityName = row["CityName"].ToString(),
                        CountryName = row["CountryName"].ToString(),
                        MaxAge = int.TryParse(row["Age"].ToString(), out int maxAge) ? maxAge : 0,
                        Status = currentInterestStatus
                    });
                }
            }
            return Json(new { success = true, matches = matches }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetches the user's premium matches and checks interest status for each.
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetPremiumMatches()
        {
            var usercode = GetCurrentUserCode();
            if (string.IsNullOrEmpty(usercode)) return Json(new { success = false }, JsonRequestBehavior.AllowGet);

            User u = new User { UserCode = usercode };
            DataSet premiumMatchesData = await objbal.GetPremiumMatchesSD(u);
            List<User> premiumMatches = new List<User>();

            if (premiumMatchesData != null && premiumMatchesData.Tables.Count > 0 && premiumMatchesData.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in premiumMatchesData.Tables[0].Rows)
                {
                    User interestCheckUser = new User
                    {
                        SenderCode = usercode,
                        ReceiverCode = row["UserCode"].ToString()
                    };

                    string currentInterestStatus = await objbal.DetectIntrestSD(interestCheckUser);

                    premiumMatches.Add(new User
                    {
                        Email = row["Email"].ToString(),
                        FullName = row["FullName"].ToString(),
                        UserCode = row["UserCode"].ToString(),
                        Photo = row["Photo"].ToString(),
                        Height = row["Height"].ToString(),
                        WorkingAs = row["WorkingAs"].ToString(),
                        CityName = row["CityName"].ToString(),
                        CountryName = row["CountryName"].ToString(),
                        MaxAge = int.TryParse(row["Age"].ToString(), out int maxAge) ? maxAge : 0,
                        Status = currentInterestStatus
                    });
                }
            }
            return Json(new { success = true, premiumMatches = premiumMatches }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetches the user's recent chats.
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetChats()
        {
            var usercode = GetCurrentUserCode();
            if (string.IsNullOrEmpty(usercode)) return Json(new { success = false }, JsonRequestBehavior.AllowGet);

            User u = new User { UserCode = usercode };
            DataSet userChatData = await objbal.GetChatSD(u);
            List<User> chats = new List<User>();

            if (userChatData != null && userChatData.Tables.Count > 0 && userChatData.Tables[0].Rows.Count > 0)
            {
                chats = userChatData.Tables[0].AsEnumerable().Select(row => new User
                {
                    UserCode = row["OtherUserCode"].ToString(),
                    FullName = row["FullName"].ToString(),
                    Message = row["Message"].ToString(),
                    Startdatestr = row["FormattedDate"].ToString(),
                    Photo = row["Photo"].ToString()
                }).ToList();
            }
            return Json(new { success = true, chats = chats }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetches the user's plan features (e.g., interest limits).
        /// </summary>
        /// Fetches the user's plan features (e.g., interest limits).
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetUserFeatures()
        {
            var usercode = GetCurrentUserCode();
            if (string.IsNullOrEmpty(usercode)) return Json(new { success = false }, JsonRequestBehavior.AllowGet);

            User u = new User { UserCode = usercode };
            DataSet featuresData = await objbal.GetFeaturesofCurrentUserSD(u);
            UserChatFeatures features = null;

            if (featuresData != null && featuresData.Tables.Count > 0 && featuresData.Tables[0].Rows.Count > 0)
            {
                DataRow row = featuresData.Tables[0].Rows[0];
                features = new UserChatFeatures
                {
                    CansendInterest = row["CanSendInterest"] != DBNull.Value ? Convert.ToInt32(row["CanSendInterest"]) : 0,
                    CanSendMessagetoPersonLimit = row["CanSendMessageToPersonLimit"] != DBNull.Value ? Convert.ToInt32(row["CanSendMessageToPersonLimit"]) : 0,
                    PerPersonMessageLimit = row["CanSendMessagePerPersonLimit"] != DBNull.Value ? Convert.ToInt32(row["CanSendMessagePerPersonLimit"]) : 0,
                    InterestCountSinceStartDate = row["InterestCountSinceStartDate"] != DBNull.Value ? Convert.ToInt32(row["InterestCountSinceStartDate"]) : 0,
                };
            }
            return Json(new { success = true, features = features }, JsonRequestBehavior.AllowGet);
        }
        ///<summary>
        ///Till Now sachin made this
        /// 
        /// </summary>

        /// <summary>
        /// This new action is called via AJAX from the Dashboard to populate the activity modal.
        /// It fetches a specific list of users based on the activity type.
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetActivityListByType(string type)
        {
            if (Session["UserCode"] == null)
            {
                Response.StatusCode = 401; // Unauthorized
                return Json(new { success = false, message = "Session expired." }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                string usercode = Session["UserCode"].ToString();
                string activityType = string.IsNullOrEmpty(type) ? "Profile Views" : type;

                // Call your existing BAL method to get the user list
                DataSet dsUsers = await objbal.GetUsersByActivityTypeSD(usercode, activityType);

                // Use your existing helper method to process the DataSet
                var userList = ProcessUserList(dsUsers); // Assuming ProcessUserList is accessible here

                return Json(new { success = true, users = userList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Log the exception ex
                Response.StatusCode = 500;
                return Json(new { success = false, message = "An error occurred." }, JsonRequestBehavior.AllowGet);
            }
        }







        public ActionResult Activity(string type)
        {
            // Set a default type if none is provided in the URL
            ViewBag.InitialType = string.IsNullOrEmpty(type) ? "Profile Views" : type;
            ViewBag.ActiveMainSection = "Activity";
            if (Session["UserCode"] == null)
            {
                // If session expired, send an unauthorized status
                Response.StatusCode = 401; // Unauthorized

                return RedirectToAction("Index");
            }

            return View();
        }

        /// <summary>
        /// This new action will be called by AJAX to fetch all necessary data for the page.
        /// It returns data in JSON format.
        /// </summary>
        [HttpGet] // Use HttpGet since we are retrieving data
        public async Task<JsonResult> GetActivityData(string type)
        {
            if (Session["UserCode"] == null)
            {
                // If session expired, send an unauthorized status
                Response.StatusCode = 401; // Unauthorized
           
                return Json(new { success = false, message = "Session expired. Please log in again." }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                string usercode = Session["UserCode"].ToString();
                string activityType = string.IsNullOrEmpty(type) ? "Profile Views" : type;

                User u = new User { UserCode = usercode };

                // --- EFFICIENT DATA FETCHING (same as before) ---
                var profileTask = objbal.GetDashboardInfoUserSD(u);
                var countsTask = objbal.GetUserActivityCountsSD1(u);
                var userListTask = objbal.GetUsersByActivityTypeSD(usercode, activityType);
                var matchesTask = objbal.GetMatchesSD(u);

                await Task.WhenAll(profileTask, countsTask, userListTask, matchesTask);

                // --- PROCESS RESULTS (same as before) ---

                // a) Process User Profile
                DataSet dsUser = await profileTask;
                User userProfile = ProcessUserProfile(dsUser);

                // b) Process Activity Counts
                DataSet dsCounts = await countsTask;
                var userActivityCounts = ProcessActivityCounts(dsCounts);

                // c) Process the specific list of users
                DataSet dsUsers = await userListTask;
                var userList = ProcessUserList(dsUsers);

                // d) Process Total Matches
                DataSet dsMatches = await matchesTask;
                string totalMatches = "0";
                if (dsMatches != null && dsMatches.Tables.Count > 0 && dsMatches.Tables[0].Rows.Count > 0)
                {
                    totalMatches = dsMatches.Tables[0].Rows[0]["TotalMatches"].ToString();
                }

                // --- RETURN ALL DATA AS A SINGLE JSON OBJECT ---
                return Json(new
                {
                    success = true,
                    userProfile,
                    userActivityCounts,
                    userList,
                    totalMatchesSD = totalMatches,
                    selectedType = activityType
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Log the exception details for debugging
                Response.StatusCode = 500; // Internal Server Error
                return Json(new { success = false, message = "An error occurred while fetching data." }, JsonRequestBehavior.AllowGet);
            }
        }

        // --- HELPER METHODS TO PROCESS DATASETS (extracted for clarity) ---

        private User ProcessUserProfile(DataSet dsUser)
        {
            if (dsUser != null && dsUser.Tables.Count > 0 && dsUser.Tables[0].Rows.Count > 0)
            {
                DataRow row = dsUser.Tables[0].Rows[0];
                return new User
                {
                    PlanId = Convert.ToInt32(row["PlanId"]),
                    FullName = row["FullName"].ToString(),
                    UserCode = row["UserCode"].ToString(),
                    WorkingAs = row["WorkingAs"].ToString(),
                    CityName = row["CityName"].ToString(),
                    CountryName = row["CountryName"].ToString(),
                    ProfilePhoto = row["Photo"].ToString(),
                    PlanName = row["PlanName"].ToString(),
                };
            }
            return null;
        }

        private List<User> ProcessUserList(DataSet dsUsers)
        {
            var list = new List<User>();
            if (dsUsers != null && dsUsers.Tables.Count > 0 && dsUsers.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in dsUsers.Tables[0].Rows)
                {
                    list.Add(new User
                    {
                        FullName = row["FullName"].ToString(),
                        UserCode = row["UserCode"].ToString(),
                        Photo = row["Photo"].ToString(),
                        Status = row["InterestStatus"].ToString(),
                        Email = row["Email"].ToString()
                    });
                }
            }
            return list;
        }



        // Helper method to process the activity counts DataSet
        private List<ActivityCountSD> ProcessActivityCounts(DataSet dsCounts)
        {
            var list = new List<ActivityCountSD>();
            if (dsCounts != null && dsCounts.Tables.Count > 0 && dsCounts.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in dsCounts.Tables[0].Rows)
                {
                    list.Add(new ActivityCountSD
                    {
                        CategorySD = row["Category"].ToString(),
                        LabelSD = row["Label"].ToString(),
                        CountSD = Convert.ToInt32(row["Count"]),
                        HasNewSD = Convert.ToInt32(row["HasNew"])
                    });
                }
            }
            return list;
        }


        ///<summary>
        /// for sending the intrest and block and other things sachin made this 
        /// </summary>
        /// \
        /// \
        /// 
        ///<summary>
        /// for sending the interest common method with mail functionality sachin 
        /// </summary>
        /// 
        [HttpPost]
        public async Task<JsonResult> SendInterest(InterestData data)
        {
            try
            {
                if (data == null || string.IsNullOrEmpty(data.SenderCode) || string.IsNullOrEmpty(data.ReceiverCode))
                {
                    return Json(new { success = false, message = "Invalid data received." });
                }

                // --- ✅ ADDED: Server-Side Validation for Interest Limit ---
                User sender = new User { UserCode = data.SenderCode };
                DataSet dsFeatures = await objbal.GetFeaturesofCurrentUserSD(sender);

                if (dsFeatures != null && dsFeatures.Tables.Count > 0 && dsFeatures.Tables[0].Rows.Count > 0)
                {
                    DataRow featureRow = dsFeatures.Tables[0].Rows[0];
                    int interestLimit = Convert.ToInt32(featureRow["CanSendInterest"]);
                    int interestsSent = Convert.ToInt32(featureRow["InterestCountSinceStartDate"]);


                    var permissions = await _bal.GetUserPermissionsAsync(data.SenderCode);

                    // A limit of 0 means unlimited interests
                    if (permissions.InterestLimit > 0 && permissions.InterestSentCount >= permissions.InterestLimit)
                    {
                        return Json(new { success = false, message = "Your interest limit has been reached. Please upgrade your plan." });
                    }

                    if (interestsSent >= interestLimit)
                    {
                        // If the limit is reached, stop and return an error message.
                        return Json(new { success = false, message = "Your interest limit has been reached. Please upgrade your plan." });
                    }
                }
                // --- End of Validation ---

                // If validation passes, proceed to send the interest.
                User interestToSend = new User
                {
                    SenderCode = data.SenderCode,
                    ReceiverCode = data.ReceiverCode
                };

                DataSet dsCheck = await objbal.ChecktheUserblockSD(interestToSend);

                // 2. If the DataSet has any rows, it means there's a block. Stop and return an error.
                if (dsCheck != null && dsCheck.Tables.Count > 0 && dsCheck.Tables[0].Rows.Count > 0)
                {
                    // You can customize this message if you want to be more specific
                    return Json(new { success = false, message = "You cannot send an interest to this user." });
                }

                bool isInterestSent = await objbal.SendIntrest(interestToSend);
                if (isInterestSent)
                {
                    string subject = $"Someone is interested in your ANSH Vivah profile!";
                    string body = $@"
          <html>
          <body style=""font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4;"">
              <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">
                  <tr>
                      <td align=""center"" style=""padding: 20px 0;"">
                          <table width=""600"" border=""0"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #ffffff; border-radius: 8px; box-shadow: 0 4px 8px rgba(0,0,0,0.1);"">
                              <!-- Header -->
                              <tr>
                                  <td align=""center"" style=""padding: 20px; background-color: #8A2BE2; color: #ffffff; border-top-left-radius: 8px; border-top-right-radius: 8px;"">
                                      <h1 style=""margin: 0;"">ANSH Vivah</h1>
                                  </td>
                              </tr>
                              <!-- Content -->
                              <tr>
                                  <td style=""padding: 40px 30px;"">
                                      <h2 style=""color: #333333;"">You've Received a New Interest!</h2>
                                      <p style=""color: #555555; line-height: 1.6;"">Dear {data.ReceiverName},</p>
                                      <p style=""color: #555555; line-height: 1.6;"">Great news! <strong>Someone</strong> has shown interest in your profile.</p>
                                      
                                      <p style=""color: #555555; line-height: 1.6;"">Log in to see if it's a match and connect with them today!</p>
                                  </td>
                              </tr>
                              <!-- Footer -->
                              <tr>
                                  <td align=""center"" style=""padding: 20px; font-size: 12px; color: #999999; background-color: #f4f4f4; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px;"">
                                      <p>Best regards,<br/>The ANSH Vivah Team</p>
                                      <p>&copy; {DateTime.Now.Year} ANSH Vivah. All rights reserved.</p>
                                  </td>
                              </tr>
                          </table>
                      </td>
                  </tr>
              </table>
          </body>
          </html>";

                    // Use your custom email sending method with the receiver's email.
                    sendEmail.Emailas(data.ReceiverEmail, body, subject);

                    // If everything is successful, return a success response.
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to send interest." });
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                return Json(new { success = false, message = "An unexpected error occurred." });
            }





        }







        /// <summary>
        ///  for accept intrest method Sachin
        /// </summary>
        //
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> AcceptInterest(ActionData data)
        {
            try
            {
                User u = new User
                {
                    // Note: For accepting, the current user is the receiver
                    ReceiverCode =
                    data.ReceiverCode,
                    SenderCode = data.SenderCode
                };


                User user = new User
                {
                    UserCode = u.SenderCode,
                };

                User user1 = new User
                {
                    UserCode = u.ReceiverCode,
                };

                DataSet Userdata = await objbal.GetEmailndName(user);
                DataSet getname = await objbal.GetEmailndName(user1);
                // --- Populate ViewBag.UserProfile ---


                string Senderemail = "";
                string Sendername = "";
                string Recivername = "";


                // for getting the sender email id

                if (Userdata != null && Userdata.Tables.Count > 0 && Userdata.Tables[0].Rows.Count > 0)
                {
                    DataRow userRow = Userdata.Tables[0].Rows[0]; // Assuming only one user row for the dashboard

                    Senderemail = userRow["Email"].ToString();
                    Sendername = userRow["FullName"].ToString();

                }


                // for getting the reciver name

                if (getname != null && getname.Tables.Count > 0 && getname.Tables[0].Rows.Count > 0)
                {
                    DataRow userRow1 = getname.Tables[0].Rows[0]; // Assuming only one user row for the dashboard
                    Recivername = userRow1["FullName"].ToString();



                }




                bool isSuccess = await objbal.AcceptInterestSD(u);
                if (isSuccess)
                {
                    string subject = $"Congratulations! Someone just accept your interest!";

                    // The body uses the simple, clean format you requested.
                    string body = $@"
<!DOCTYPE html>
<html>
<body style=""font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4;"">
    <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">
        <tr>
            <td align=""center"" style=""padding: 20px 0;"">
                <table width=""600"" border=""0"" cellspacing=""0"" cellpadding=""0"" style=""max-width: 600px; background-color: #ffffff; border-radius: 8px; box-shadow: 0 4px 8px rgba(0,0,0,0.1);"">
                    
                    <!-- Header - Using your site's brand color -->
                    <tr>
                        <td align=""center"" style=""padding: 20px; background-color: #920042; color: #ffffff; border-top-left-radius: 8px; border-top-right-radius: 8px;"">
                            <h1 style=""margin: 0; font-size: 24px;"">ANSH Vivah</h1>
                        </td>
                    </tr>

                    <!-- Content -->
                    <tr>
                        <td style=""padding: 40px 30px;"">
                            <h2 style=""color: #333333;"">Your Interest was Accepted!</h2>
                            <p style=""color: #555555; line-height: 1.6;"">Dear {Sendername},</p>
                            <p style=""color: #555555; line-height: 1.6;"">
                                Great news! <strong>{Recivername}</strong> has accepted your interest and would like to connect with you.
                            </p>
                            <p style=""color: #555555; line-height: 1.6;"">
                                This is a wonderful opportunity to start a conversation. You can view their profile and send a message !:
                            </p>
                           
                        </td>
                    </tr>

                    <!-- Footer -->
                    <tr>
                        <td align=""center"" style=""padding: 20px; font-size: 12px; color: #999999; background-color: #f9f9f9; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px;"">
                            <p style=""margin: 0 0 5px 0;"">Best regards,<br/>The ANSH Vivah Team</p>
                            <p style=""margin: 0;"">&copy; {DateTime.Now.Year} ANSH Vivah. All rights reserved.</p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";


                    // Use your custom email sending method with the receiver's email.
                    sendEmail.Emailas(Senderemail, body, subject);
                    return Json(new { success = isSuccess });
                }
                else
                {
                    return Json(new { success = false, message = "An error occurred." });
                }
            }
            catch (Exception ex)
            {
                // Log the exception ex
                return Json(new { success = false, message = "An error occurred." });
            }
        }


        /// <summary>
        ///  this method is for decline the interest sachin
        /// </summary>
        /// 
        /// <returns></returns>

        [HttpPost]
        public async Task<JsonResult> DeclineInterest(ActionData data)
        {
            try
            {
                User u = new User
                {
                    // Note: For accepting, the current user is the receiver
                    SenderCode =
                    data.ReceiverCode,
                    ReceiverCode = data.SenderCode
                };
                bool isSuccess = await objbal.DeclineInterestSD(u);
                return Json(new { success = isSuccess });
            }
            catch (Exception ex)
            {
                // Log the exception ex
                return Json(new { success = false, message = "An error occurred." });
            }
        }



        /// <summary>
        ///  this method is for remove the interest sachin
        /// </summary>
        /// 
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> RemoveInterest(ActionData data)
        {
            try
            {
                User u = new User
                {
                    // Note: For accepting, the current user is the receiver
                    SenderCode =
                       data.ReceiverCode,
                    ReceiverCode = data.SenderCode
                };
                bool isSuccess = await objbal.RemoveInterestSD(u);
                return Json(new { success = isSuccess });
            }
            catch (Exception ex)
            {
                // Log the exception ex
                return Json(new { success = false, message = "An error occurred." });
            }
        }



        /// <summary>
        ///  this method is for block the user sachin
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> BlockUser(ActionData data)
        {
            try
            {
                User u = new User
                {
                    // Note: For accepting, the current user is the receiver
                    SenderCode =
                   data.ReceiverCode,
                    ReceiverCode = data.SenderCode
                };
                bool isSuccess = await objbal.BlockUserSD(u);
                return Json(new { success = isSuccess });
            }
            catch (Exception ex)
            {
                // Log the exception ex
                return Json(new { success = false, message = "An error occurred." });
            }
        }

        [HttpPost]
        public async Task<JsonResult> UnblockUser(ActionData data)
        {
            try
            {
                User u = new User
                {
                    // Note: For accepting, the current user is the receiver
                    SenderCode =
                   data.ReceiverCode,
                    ReceiverCode = data.SenderCode
                };
                bool isSuccess = await objbal.UnBlockUser(u);
                return Json(new { success = isSuccess });
            }
            catch (Exception ex)
            {
                // Log the exception ex
                return Json(new { success = false, message = "An error occurred." });
            }
        }


        /// <summary>
        ///  this method is for report the user sachin
        /// </summary>
        /// 
        /// <returns></returns>

        [HttpPost]
        public async Task<JsonResult> ReportUser(ReportData data)
        {
            try
            {
                User u = new User
                {
                    SenderCode = data.ReporterCode, // The user filing the report
                    ReceiverCode = data.ReportedCode, // The user being reported
                    Reason = data.Reason
                };
                bool isSuccess = await objbal.ReportUserSD(u);
                return Json(new { success = isSuccess });
            }
            catch (Exception ex)
            {
                // Log the exception ex
                return Json(new { success = false, message = "An error occurred." });
            }
        }




        /// <summary>
        ///  for displaying the messages of the user this fetch form the db and display the messages
        /// </summary>
        /// <returns></returns>
        /// 
        /// 


        [HttpPost]

        public async Task<ActionResult> Message(string receiverId)
        {
            // 1. Get current logged-in user
            

            if (Session["UserCode"] == null)
            {
                // If the user's session has expired, redirect them to the login page.
                return RedirectToAction("Index"); // Or your login action
            }
            string currentUserCode = Session["UserCode"]?.ToString();

            //if (string.IsNullOrEmpty(currentUserCode))
            //{
            //    return RedirectToAction("Login", "Account");
            //}


            //if (Session["UserCode"] == null)
            //{
            //    // If the user's session has expired, redirect them to the login page.
            //    return RedirectToAction("Index"); // Or your login action
            //}
            // 2. Build user object for DB calls
            User u = new User
            {
                ReceiverCode = receiverId,
                UserCode = currentUserCode
            };

            // 3. Load full chat list (left-side)
            DataSet dsChatList = await objbal.GetChatPD(u);
            List<User> chatList = new List<User>();
            if (dsChatList != null && dsChatList.Tables.Count > 0 && dsChatList.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in dsChatList.Tables[0].Rows)
                {
                    chatList.Add(new User
                    {
                        FullName = row["UserName"].ToString(),
                        Message = row["Message"].ToString(),
                        Startdatestr = row["Date"].ToString(),
                        Photo = row["Photo"].ToString(),
                        UserCode = row["Usercode"].ToString(),
                        IsSeen = Convert.ToInt32(row["IsSeen"]),
                        IsSender = Convert.ToInt32(row["Issender"])
                    });
                }
            }
            ViewBag.UserChatPD = chatList;

            // 4. Load specific chat (main chat window)
            // ✅ First check if they already have a chat
            DataSet dsSpecificChat = await objbal.GetSpecificChatPD(u);
            List<User> specificChat = new List<User>();

            if (dsSpecificChat != null && dsSpecificChat.Tables.Count > 0 && dsSpecificChat.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in dsSpecificChat.Tables[0].Rows)
                {
                    specificChat.Add(new User
                    {
                        FullName = row["UserName"].ToString(),
                        Message = row["Message"].ToString(),
                        Startdatestr = row["Date"].ToString(),
                        Photo = row["Photo"].ToString(),
                        UserCode = row["Usercode"].ToString(),
                        IsSeen = Convert.ToInt32(row["IsSeen"]),
                        IsSender = Convert.ToInt32(row["Issender"])
                    });
                }

                ViewBag.SpecificChat = specificChat;
            }
            else
            {
                // ✅ No previous chat → start fresh with only user details
                DataSet dsNewChat = await objbal.StartNewChatSD(u);
                List<User> startNewChat = new List<User>();

                if (dsNewChat != null && dsNewChat.Tables.Count > 0 && dsNewChat.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in dsNewChat.Tables[0].Rows)
                    {
                        startNewChat.Add(new User
                        {
                            FullName = row["FullName"].ToString(),
                            Email = row["Email"].ToString(),
                            Photo = row["Photo"].ToString(),
                            UserCode = row["UserCode"].ToString()
                        });
                    }
                }

                ViewBag.StartNewChat = startNewChat;
            }





            // 5. Load feature limits
            User currentUserForFeatures = new User { UserCode = currentUserCode };
            DataSet dsCurrentUserFeatures = await objbal.GetFeaturesofCurrentUserSD(currentUserForFeatures);

            List<UserChatFeatures> currentFeatures = new List<UserChatFeatures>();
            if (dsCurrentUserFeatures != null && dsCurrentUserFeatures.Tables.Count > 0 && dsCurrentUserFeatures.Tables[0].Rows.Count > 0)
            {
                currentFeatures = dsCurrentUserFeatures.Tables[0].AsEnumerable().Select(row => new UserChatFeatures
                {
                    CansendInterest = row["CanSendInterest"] != DBNull.Value ? Convert.ToInt32(row["CanSendInterest"]) : 0,
                    CanSendMessagetoPersonLimit = row["CanSendMessageToPersonLimit"] != DBNull.Value ? Convert.ToInt32(row["CanSendMessageToPersonLimit"]) : 0,
                    PerPersonMessageLimit = row["CanSendMessagePerPersonLimit"] != DBNull.Value ? Convert.ToInt32(row["CanSendMessagePerPersonLimit"]) : 0,
                    InterestCountSinceStartDate = row["InterestCountSinceStartDate"] != DBNull.Value ? Convert.ToInt32(row["InterestCountSinceStartDate"]) : 0,
                    MessagedUser = row["MessagedUser"] != DBNull.Value ? row["MessagedUser"].ToString() : null,
                    MessagesSentToThisUser = row["MessagesSentToUser"] != DBNull.Value ? Convert.ToInt32(row["MessagesSentToUser"]) : 0
                }).ToList();
            }
            ViewBag.CurrentFeatures = currentFeatures;

            // 6. Pass active chat user
            ViewBag.ActiveChatUserCode = receiverId;

            return View();
        }




        /// <summary>
        ///  for displaying the messages of the user this fetch form the db and display the messages
        /// </summary>
        /// <returns></returns>
        /// 
        [HttpGet]
        public async Task<ActionResult> Message()
        {


            
            ViewBag.ActiveMainSection = "Message";
            string usercode = ""; // Dummy user code for testing

            try
            {
                usercode = Session["UserCode"].ToString(); // Get UserCode from session
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action
            }

           // Session["UserCode"] = usercode; // Store in session for later use
            User u = new User
            {
                UserCode = usercode
            };

            DataSet CurrentUserFeatures = await objbal.GetFeaturesofCurrentUserSD(u);
            List<UserChatFeatures> CurrentFeatures = new List<UserChatFeatures>();
            // for getting the current user features
            if (CurrentUserFeatures != null && CurrentUserFeatures.Tables.Count > 0 && CurrentUserFeatures.Tables[0].Rows.Count > 0)
            {
                DataTable dt = CurrentUserFeatures.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    CurrentFeatures.Add(new UserChatFeatures
                    {
                        // Map the SQL columns to your C# object properties.
                        // It's crucial to use the column names (aliases) from your SQL SELECT statement.
                        CansendInterest = row["CanSendInterest"] != DBNull.Value ? Convert.ToInt32(row["CanSendInterest"]) : 0,
                        CanSendMessagetoPersonLimit = row["CanSendMessageToPersonLimit"] != DBNull.Value ? Convert.ToInt32(row["CanSendMessageToPersonLimit"]) : 0,
                        PerPersonMessageLimit = row["CanSendMessagePerPersonLimit"] != DBNull.Value ? Convert.ToInt32(row["CanSendMessagePerPersonLimit"]) : 0,
                        InterestCountSinceStartDate = row["InterestCountSinceStartDate"] != DBNull.Value ? Convert.ToInt32(row["InterestCountSinceStartDate"]) : 0,
                        MessagedUser = row["MessagedUser"] != DBNull.Value ? row["MessagedUser"].ToString() : null,
                        MessagesSentToThisUser = row["MessagesSentToUser"] != DBNull.Value ? Convert.ToInt32(row["MessagesSentToUser"]) : 0
                    });
                }
                ViewBag.CurrentFeatures = CurrentFeatures; // A
            }
            DataSet Userchat = await objbal.GetChatPD(u);
            List<User> chat = new List<User>();
            if (Userchat != null && Userchat.Tables.Count > 0 && Userchat.Tables[0].Rows.Count > 0)
            {
                DataTable dt = Userchat.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    chat.Add(new User
                    {
                        // Assuming 'userRow' is a DataRow containing the results of your query
                        // And assuming this is part of creating an instance of a 'User' or 'UserProfile' class
                        FullName = row["UserName"].ToString(),
                        Message = row["Message"].ToString(),
                        Startdatestr = row["Date"].ToString(),
                        Photo = row["Photo"].ToString(),
                        UserCode = row["Usercode"].ToString(),
                        IsSeen = Convert.ToInt32(row["IsSeen"]),
                        IsSender = Convert.ToInt32(row["Issender"])



                    });

                }
                ViewBag.UserChatPD = chat; // A

            }

            return View();
        }





        public async Task<JsonResult> GetMessages(string receiverId) // Changed from Recivercode to receiverId
        {
            User u = new User
            {
                ReceiverCode = receiverId, // Use the correctly named parameter here
                UserCode = Session["UserCode"].ToString() // Assuming you have the UserCode in session
            };
            DataSet Userchat = await objbal.GetSpecificChatPD(u);
            List<User> chat = new List<User>();
            if (Userchat != null && Userchat.Tables.Count > 0 && Userchat.Tables[0].Rows.Count > 0)
            {
                DataTable dt = Userchat.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    chat.Add(new User
                    {
                        FullName = row["UserName"].ToString(),
                        Message = row["Message"].ToString(),
                        Startdatestr = row["Date"].ToString(),
                        Photo = row["Photo"].ToString(),
                        UserCode = row["Usercode"].ToString(),
                        IsSeen = int.Parse(row["IsSeen"].ToString()),
                        IsSender = int.Parse(row["Issender"].ToString())
                    });
                }
            }
            return Json(new { success = true, messages = chat }, JsonRequestBehavior.AllowGet); // Added 'success' and 'messages' to match JS success callback
        }


        public class MessageData // Create a new class to represent the incoming data
        {
            public string ReceiverIdPD { get; set; }
            public string ContentPD { get; set; } // Matches the 'Content' key from your AJAX
        }
        /// <summary>
        /// Opens the chat page and automatically activates the conversation
        /// with the specified receiver.
        /// </summary>
        /// <param name="receiverCode">The UserCode of the person to chat with.</param>
        /// <returns>The Message view with the specified chat activated.</returns>
        [HttpPost]

        public async Task<ActionResult> Messagess(StartChatModel model)
        {


            ViewBag.ActiveMainSection = "Message";
            string currentUserCode = Session["UserCode"]?.ToString();

            if (string.IsNullOrEmpty(currentUserCode) || model == null || string.IsNullOrEmpty(model.receiverCode))
            {
                // Redirect if session is lost or if the receiverCode is not provided
                return RedirectToAction("Index", "User"); // Or your login action
            }

            string receiverCode = model.receiverCode;

            // --- 1. Fetch the Current User's Plan Features (CRITICAL for the View) ---
            // The Message.cshtml view requires this data to apply chat limits.
            User currentUserForFeatures = new User { UserCode = currentUserCode };
            DataSet dsCurrentUserFeatures = await objbal.GetFeaturesofCurrentUserSD(currentUserForFeatures);
            List<UserChatFeatures> currentFeatures = new List<UserChatFeatures>();
            if (dsCurrentUserFeatures != null && dsCurrentUserFeatures.Tables.Count > 0 && dsCurrentUserFeatures.Tables[0].Rows.Count > 0)
            {
                currentFeatures = dsCurrentUserFeatures.Tables[0].AsEnumerable().Select(row => new UserChatFeatures
                {
                    CansendInterest = row["CanSendInterest"] != DBNull.Value ? Convert.ToInt32(row["CanSendInterest"]) : 0,
                    CanSendMessagetoPersonLimit = row["CanSendMessageToPersonLimit"] != DBNull.Value ? Convert.ToInt32(row["CanSendMessageToPersonLimit"]) : 0,
                    PerPersonMessageLimit = row["CanSendMessagePerPersonLimit"] != DBNull.Value ? Convert.ToInt32(row["CanSendMessagePerPersonLimit"]) : 0,
                    InterestCountSinceStartDate = row["InterestCountSinceStartDate"] != DBNull.Value ? Convert.ToInt32(row["InterestCountSinceStartDate"]) : 0,
                    MessagedUser = row["MessagedUser"] != DBNull.Value ? row["MessagedUser"].ToString() : null,
                    MessagesSentToThisUser = row["MessagesSentToUser"] != DBNull.Value ? Convert.ToInt32(row["MessagesSentToUser"]) : 0
                }).ToList();
            }
            ViewBag.CurrentFeatures = currentFeatures;


            // --- 2. Fetch all existing chat partners for the sidebar ---
            User userForChatList = new User { UserCode = currentUserCode };
            DataSet dsUserChats = await objbal.GetChatPD(userForChatList); // Fetch all chats for the sidebar
            List<User> chatList = new List<User>();
            if (dsUserChats != null && dsUserChats.Tables.Count > 0 && dsUserChats.Tables[0].Rows.Count > 0)
            {
                chatList = dsUserChats.Tables[0].AsEnumerable().Select(row => new User
                {
                    FullName = row["UserName"].ToString(),
                    Message = row["Message"].ToString(),
                    Startdatestr = row["Date"].ToString(),
                    Photo = row["Photo"].ToString(),
                    UserCode = row["Usercode"].ToString(),
                    IsSeen = Convert.ToInt32(row["IsSeen"]),
                    IsSender = Convert.ToInt32(row["Issender"])
                }).ToList();
            }

            // --- 3. Logic to handle the incoming receiverCode ---
            // Check if a conversation with this user already exists in the list
            bool conversationExists = chatList.Any(u => u.UserCode == receiverCode);

            // If it's a new conversation, fetch the receiver's details to add them to the top of the chat list
            if (!conversationExists)
            {
                User use = new User { UserCode = receiverCode };
                // Assuming you have a method to get a user's profile by their code
                User receiverProfile = await objbal.GetUserProfileByCode(use);
                if (receiverProfile != null)
                {
                    // Add the new contact to the beginning of the list
                    chatList.Insert(0, new User
                    {
                        UserCode = receiverProfile.UserCode,
                        FullName = receiverProfile.FullName,
                        Photo = receiverProfile.Photo,
                        Message = "Start a new conversation!" // Placeholder message
                    });
                }
            }

            // Pass the target user's code to the view to activate their chat window
            ViewBag.ActiveChatUserCode = receiverCode;
            ViewBag.UserChatPD = chatList;

            // Return the main "Message" view with all the prepared data
            return View("Message");
        }

        public async Task<JsonResult> SendMessage(MessageData data)
        {
            try
            {
                // 1. Basic Input Validation (You already had this - good!)
                if (data == null || string.IsNullOrWhiteSpace(data.ContentPD))
                {
                    return Json(new { success = false, message = "Message content cannot be empty." });
                }

                string senderCode = Session["UserCode"]?.ToString();
                if (string.IsNullOrEmpty(senderCode))
                {
                    return Json(new { success = false, message = "Your session has expired. Please log in again." });
                }

                // 2. Fetch Current User's Plan Features & Usage (CRITICAL VALIDATION STEP)
                // This query gets the limits and counts how many messages/people you've contacted.
                User currentUser = new User { UserCode = senderCode };
                DataSet dsFeatures = await objbal.GetFeaturesofCurrentUserSD(currentUser);

                if (dsFeatures == null || dsFeatures.Tables.Count == 0 || dsFeatures.Tables[0].Rows.Count == 0)
                {
                    return Json(new { success = false, message = "Could not verify your plan features." });
                }

                // 3. Map the Data for Easier Use
                var featuresData = dsFeatures.Tables[0].AsEnumerable().Select(row => new
                {
                    CanSendMessageToPersonLimit = row.Field<int>("CanSendMessageToPersonLimit"),
                    PerPersonMessageLimit = row.Field<int>("CanSendMessagePerPersonLimit"),
                    MessagedUser = row.Field<string>("MessagedUser"),
                    MessagesSentToThisUser = row.Field<int?>("MessagesSentToUser") ?? 0
                }).ToList();

                // Get the overall plan limits (they are the same for every row)
                int personLimit = featuresData.First().CanSendMessageToPersonLimit;
                int perPersonMessageLimit = featuresData.First().PerPersonMessageLimit;

                // 4. Perform the Limit Checks
                var chatWithReceiver = featuresData.FirstOrDefault(f => f.MessagedUser == data.ReceiverIdPD);

                if (chatWithReceiver != null)
                {
                    // CASE A: It's an existing conversation. Check the per-person message limit.
                    if (chatWithReceiver.MessagesSentToThisUser >= perPersonMessageLimit)
                    {
                        return Json(new { success = false, message = $"Limit reached: You can only send {perPersonMessageLimit} messages to this person." });
                    }
                }
                else
                {
                    // CASE B: It's a new conversation. Check the total people limit.
                    int distinctMessagedUsers = featuresData.Count(f => !string.IsNullOrEmpty(f.MessagedUser));
                    if (distinctMessagedUsers >= personLimit)
                    {
                        return Json(new { success = false, message = $"Limit reached: You can only message {personLimit} different people on your current plan." });
                    }
                }

                // 5. If ALL validations pass, proceed to save the message
                User messageToSave = new User
                {
                    UserCode = senderCode,
                    ReceiverCode = data.ReceiverIdPD,
                    Message = data.ContentPD
                };

                await objbal.SaveChatPD(messageToSave);
                return Json(new { success = true, message = "Message sent successfully." });
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                System.Diagnostics.Debug.WriteLine($"Error in SendMessage: {ex.Message}");
                return Json(new { success = false, message = "A server error occurred while sending the message." });
            }
        }




        /// <summary>
        ///  for displaying the upgrade plans of the user this fetch form the db and display the plans
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> Upgrade()
        {
            User u = new User();
            //u.UserCode = "AUS291";

            try
            {
                u.UserCode = Session["UserCode"]?.ToString(); // Get UserCode from session
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action u.UserCode = "AUS291"; // Fallback to a dummy user code for testing
            }


            DataSet plans = await objbal.GetUserActiveplan(u);
            List<User> CurrentActivePlans = new List<User>();
            if (plans != null && plans.Tables.Count > 0 && plans.Tables[0].Rows.Count > 0)
            {
                DataTable dt = plans.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    CurrentActivePlans.Add(new User
                    {
                        // Assuming 'userRow' is a DataRow containing the results of your query
                        // And assuming this is part of creating an instance of a 'User' or 'UserProfile' class
                        PlanName = row["PlanName"].ToString(),

                        PlanId = int.Parse(row["PlanId"].ToString())
                    });
                }
            }

            ViewBag.CurrentActivePlans = CurrentActivePlans; // A



            DataSet UserUpgrade = await objbal.GetActivePlansSD();
            List<User> Userupgradelist = new List<User>();
            if (UserUpgrade != null && UserUpgrade.Tables.Count > 0 && UserUpgrade.Tables[0].Rows.Count > 0)
            {
                DataTable dt = UserUpgrade.Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    Userupgradelist.Add(new User
                    {
                        // Assuming 'userRow' is a DataRow containing the results of your query
                        // And assuming this is part of creating an instance of a 'User' or 'UserProfile' class

                        PlanName = row["PlanName"].ToString(),
                        //Feature = row["Feature"].ToString(),
                        Amount = row["Amount"].ToString(),
                        Duration = row["Duration"].ToString(),
                        IsbestValue = int.TryParse(row["IsBestValue"]?.ToString(), out var isBestValue) ? isBestValue : 0,


                        //StatusId = int.Parse(row["Status"].ToString()),
                        PlanId = int.Parse(row["PlanId"].ToString()),



                        ////Due to changes in feature table  i have to Modify this code 

                        InterestSD = int.Parse(row["interest"].ToString()), // can send upto interest
                        ProfileCardSD = int.Parse(row["profilecards"].ToString()), // can see upto matches
                        MessageLimitSD = int.Parse(row["MessageLimit"].ToString()), // can chat upto message perperson
                        ViewProfileSD = int.Parse(row["viewprofile"].ToString()), // can view upto details Profile
                        MessagePersonSD = int.Parse(row["MessagePerson"].ToString()), // can chat with upto person







                    });
                }
            }

            ViewBag.UserupgradeList = Userupgradelist; // A
            ViewBag.ActiveMainSection = "Upgrade";
            return View();
        }



        /// <summary>
        ///  form this GOpal mthhod7-8-25
        /// </summary>
        /// <returns></returns>
        /// <summary>
        /// Date: Thursday, 7/5/2025  
        /// This action method fetches all success stories from the database using the BALUser layer.
        /// It separates the stories by MediaType: '0' for photos and '1' for videos,  
        /// and then merges them in alternating order for display.
        /// The final result is passed to the view.  
        /// If no stories are found, a message is shown.
        /// </summary>
        /// 
        [HttpGet]
        public async Task<ActionResult> MyStoryPartial()
        {
            string userCode = Session["UserCode"]?.ToString();
            BALUser bal = new BALUser();
            DataTable dt = await bal.GetMySuccessStoryAsync(userCode);

            if (dt != null && dt.Rows.Count > 0)
                return PartialView("_MyStoryPartial", dt);
            else
                return PartialView("_MyStoryPartial", null);
        }
        [HttpGet]
        public async Task<ActionResult> SuccessStories()
        {


            // comment this code for individual task runs
            if (Session["UserCode"] == null)
            {
                // If the user's session has expired, redirect them to the login page.
                return RedirectToAction("Index"); // Or your login action
            }


            ViewBag.ActiveMainSection = "SuccessStories";

            BALUser obj = new BALUser();
            DataSet ds = await obj.GetAllSuccessStories();

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataTable allData = ds.Tables[0];

                // Filter by MediaType
                var photos = allData.AsEnumerable().Where(r => r["MediaType"].ToString() == "0").ToList();
                var videos = allData.AsEnumerable().Where(r => r["MediaType"].ToString() == "1").ToList();

                // Create new datatable with same schema
                DataTable reordered = allData.Clone();
                int max = Math.Max(photos.Count, videos.Count);

                for (int i = 0; i < max; i++)
                {
                    if (i < photos.Count) reordered.ImportRow(photos[i]);
                    if (i < videos.Count) reordered.ImportRow(videos[i]);
                }

                return View(reordered);
            }

            ViewBag.Message = "No success stories found.";
            return View();
        }

        /// <summary>
        /// Date: Thursday, 7/3/2025    
        /// This [HttpPost] method handles the submission of a success story by the user.  
        /// It receives the story data and media file from the form.  
        /// 1. Assigns a fixed UserCode (should be from Session in real app).  
        /// 2. Saves uploaded media to the server folder `/Content/Assets/Media1/`.  
        /// 3. Updates the `Media` property of the user with the file name.  
        /// 4. Calls the BAL method to save the success story in the database.  
        /// 5. Sets a success or error message in TempData and redirects to the "SuccessStories" view.  
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> SubmitStory(User user, HttpPostedFileBase Media)
        {
            try
            {
                //  user.UserCode = "AUS005"; // You can keep this hardcoded for now

                try
                {
                    user.UserCode = Session["UserCode"].ToString();
                }
                catch
                {
                    return RedirectToAction("Index"); // Or your login action
                }
                BALUser bal = new BALUser();

                // ✅ ADD THIS CHECK BEFORE INSERT
                if (await bal.HasSubmittedStory(user.UserCode))
                {
                    TempData["Msg"] = "You have already submitted a success story.";
                    TempData["MsgType"] = "warning";
                    return RedirectToAction("SuccessStories");
                }

                if (Media != null && Media.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(Media.FileName);
                    //string folderPath = Server.MapPath("~/Content/Assets/Media1/");
                    string folderPath = Server.MapPath("~/Content/Gopal/SuccessStory/");
                    Directory.CreateDirectory(folderPath);

                    string fullPath = Path.Combine(folderPath, fileName);
                    Media.SaveAs(fullPath);

                    user.Media = fileName;
                }

                await bal.SaveSuccessStory(user);

                TempData["Msg"] = "Story submitted successfully!";
                TempData["MsgType"] = "success";
                return RedirectToAction("SuccessStories");
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Error: " + ex.Message;
                TempData["MsgType"] = "error";
                return RedirectToAction("SuccessStories");
            }
        }


        public ActionResult BasicSearch()
        {
            ViewBag.ActiveMainSection = "BasicSearch";
            return View();
        }
        public ActionResult AdvancedSearch()
        {
            ViewBag.ActiveMainSection = "AdvancedSearch";
            return View();
        }
        public ActionResult IDSearch()
        {
            ViewBag.ActiveMainSection = "IDSearch";
            return View();
        }


        //public async Task<ActionResult> Matches()
        //{
        //    ViewBag.ActiveMainSection = "Matches";
        //    string usercode = "AUS291"; // Dummy user code for testing
        //    Session["UserCode"] = usercode; // Store in session for later use
        //    User u = new User
        //    {
        //        UserCode = usercode
        //    };  
        //    DataSet UserMatches = await objbal.GetMatchesRS(u);
        //    List<User> matches = new List<User>();
        //    if (UserMatches != null && UserMatches.Tables.Count > 0 && UserMatches.Tables[0].Rows.Count > 0)
        //    {
        //        DataTable dt = UserMatches.Tables[0];
        //        foreach (DataRow row in dt.Rows)
        //        {
        //            matches.Add(new User
        //            {
        //                FullName = row["FullName"].ToString(),
        //                UserCode = row["UserCode"].ToString(),
        //                Photo = row["Photo"].ToString(),
        //                Height = row["Height"].ToString(),
        //                Startdatestr = row["DOB"].ToString(),
        //                CityName = row["CityName"].ToString(),
        //                CountryName = row["CountryName"].ToString(),
        //                Qualification = row["Qualification"].ToString(),
        //                Diet = row["Diet"].ToString(), // Assuming TotalMatches is a column in the UserMatches dataset
        //                //MobileNumber = row["MobileNumber"].ToString() // Assuming you want to store MobileNumber as well
        //                Religion = row["Religion"].ToString(),
        //                MotherTounge = row["MotherTongue"].ToString(),
        //                IncomeRange = row["IncomeRange"].ToString(),
        //                StatusId = Convert.ToInt32(row["ProfileStatusId"]),




        //            });
        //        }
        //        ViewBag.UserMatchesSD = matches; // A
        //    }


        //    return View();
        //}
        //public ActionResult EditProfile()
        //{
        //    ViewBag.ActiveSection = "EditProfile";
        //    return View();
        //}


        /// <summary>
        ///  from this gopal 7-8-25
        /// </summary>
        /// <returns></returns>
        /// 

        /// <summary>
        /// Date: Thursday, 7/3/2025  
        /// This [HttpPost] action method handles the submission of user feedback.  
        /// It checks whether both rating and feedback are provided.  
        /// If valid, it sets the UserCode (should come from session ideally)  
        /// and calls the BAL method to insert the feedback into the database.  
        /// It uses TempData to show success or error messages and redirects to the Feedback view.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> SubmitFeedback(User user)
        {
            try
            {
                user.UserCode = Session["UserCode"].ToString();
                BALUser bal = new BALUser();
                string result = await bal.InsertFeedbackGZ(user);

                if (result == "Success")
                {
                    TempData["Msg"] = "✅ Thank you for your feedback!";
                    TempData["DisableForm"] = true;
                }
                else if (result.Contains("One user can give only one feedback"))
                {
                    TempData["Msg"] = "⚠ You already submitted feedback.";
                    TempData["DisableForm"] = true;
                }
                else
                {
                    TempData["Msg"] = "❌ Something went wrong.";
                }
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Error: " + ex.Message;
            }

            return RedirectToAction("Feedback");
        }


        //  Page view load karne ke liye
        [HttpGet]
        public ActionResult MyGallery()
        {
            // comment this code for the individual task run
            if (Session["UserCode"] == null)
            {
                // If the user's session has expired, redirect them to the login page.
                return RedirectToAction("Index"); // Or your login action
            }


            ////  Check if session is not already set
            //if (Session["UserCode"] == null)
            //{
            //    // Default UserCode (temporary for development)
            //    Session["UserCode"] = "AUS012";
            //}

            // 🔄 Pass to View
            ViewBag.UserCode = Session["UserCode"].ToString();

            return View();
        }


        [HttpGet]
        public async Task<JsonResult> MyGalleryPage()
        {
            try
            {


                string userCode = Session["UserCode"]?.ToString();

                if (string.IsNullOrEmpty(userCode))
                {
                    RedirectToAction("Index"); // Or your login action
                    return Json(new { success = false, message = "Session expired. Please log in again." }, JsonRequestBehavior.AllowGet);

                }

                BALUser obj = new BALUser();
                DataSet ds = await obj.GetAllPhotosGZ(userCode); // ✔️ returns PhotoFileName, PhotoCode, IsProfilePhoto

                string profilePhoto = "";
                string profilePhotoCode = "";
                List<object> galleryPhotos = new List<object>();

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        string fileName = row["PhotoFileName"].ToString();
                        string photoCode = row["PhotoCode"].ToString();
                        int isProfile = Convert.ToInt32(row["IsProfilePhoto"]);

                        if (isProfile == 1)
                        {
                            profilePhoto = fileName;
                            profilePhotoCode = photoCode;
                        }
                        else
                        {
                            galleryPhotos.Add(new
                            {
                                fileName = fileName,
                                photoCode = photoCode
                            });
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    profilePhoto,
                    profilePhotoCode,
                    galleryPhotos
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // ✅ Yeh error JS me dikhega via JSON
                return Json(new { success = false, message = "Server Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary> 
        /// Date: Thursday, 7/3/2025  
        /// This [HttpPost] method is used to upload a photo file from the user.  
        /// 1. Validates file and userCode.  
        /// 2. Generates a unique file name.  
        /// 3. Saves the file to the server path `/Content/Assets/Media1/`.  
        /// 4. Calls the BAL method to save photo information into the database using `SavePhotoGZ`.  
        /// 5. Returns a JSON response with upload status and image URL for frontend use.
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> UploadPhoto(HttpPostedFileBase file, string userCode)
        {

            try
            {
                if (file != null && file.ContentLength > 0 && !string.IsNullOrWhiteSpace(userCode))
                {
                    string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    string extension = Path.GetExtension(file.FileName);
                    string uniqueFileName = fileName + "_" + Guid.NewGuid().ToString("N").Substring(0, 6) + extension;
                    string savePath = Server.MapPath("~/Content/Assets/Media/" + uniqueFileName);
                    file.SaveAs(savePath);

                    User user = new User
                    {
                        UserCode = userCode,
                        Photo = uniqueFileName
                    };

                    BALUser bal = new BALUser();
                    await bal.SavePhotoGZ(user);

                    return Json(new
                    {
                        success = true,
                        message = "Photo Uploaded Successfully!",
                        imageUrl = Url.Content("~/Content/Assets/Media/" + uniqueFileName)
                    });
                }

                return Json(new { success = false, message = "No file or user code found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        /// <summary> 
        /// Date: Thursday, 7/3/2025  
        /// This [HttpPost] method is used to update the user's profile photo.  
        /// It receives the uploaded image file and photoCode from the client-side.  
        /// 1. Validates file and session UserCode.  
        /// 2. Saves the new image to the server folder `/Content/Assets/Media1/`.  
        /// 3. Calls the BAL method `UpdateProfilePhotoGZ()` to update the photo record in the database.  
        /// 4. Returns a JSON response with status, message, and image URL.
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> UpdateProfilePhoto(string photoCode)
        {
            try
            {
                var file = Request.Files[0]; //  manually fetch file
                string userCode = Session["UserCode"]?.ToString();
                if (userCode.IsNullOrWhiteSpace())
                {
                    RedirectToAction("Index"); // Or your login action
                }

                if (file != null && file.ContentLength > 0 && !string.IsNullOrEmpty(userCode))
                {
                    if (!string.IsNullOrEmpty(photoCode))
                    {
                        string fileName = Path.GetFileName(file.FileName);
                        string savePath = Server.MapPath("~/Content/Assets/Media/" + fileName);
                        file.SaveAs(savePath);

                        User user = new User
                        {
                            PhotoCode = photoCode,
                            Photo = fileName
                        };

                        BALUser bal = new BALUser();
                        await bal.UpdateProfilePhotoGZ(user);

                        return Json(new
                        {
                            success = true,
                            message = "Profile Photo Updated Successfully!",
                            imageUrl = Url.Content("~/Content/Assets/Media/" + fileName)
                        });
                    }

                    return Json(new { success = false, message = "PhotoCode not found" });
                }

                return Json(new { success = false, message = "Invalid file or session expired." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }
        /// <summary>
        /// Date: Thursday, 7/3/2025  
        /// This [HttpPost] controller method is used to delete a specific photo using its PhotoCode.  
        /// It checks for a valid PhotoCode and then calls the BAL method DeletePhotoByNameGZ()  
        /// to remove the photo from the database.  
        /// Returns a JSON response with success or error message for frontend feedback.
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> DeletePhoto(string photocode)
        {
            if (string.IsNullOrWhiteSpace(photocode))
                return Json(new { success = false, message = "PhotoCode missing!" });

            try
            {
                BALUser obj = new BALUser();

                // First get photo file name from database
                string fileName = await obj.GetPhotoPathByCodeGZ(photocode);

                if (!string.IsNullOrEmpty(fileName))
                {
                    // Create full path for delete
                    string fullPath = Server.MapPath("~/Content/Assets/Media/" + fileName);

                    // Delete file from folder
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }

                // ✅ Step 4: Delete record from database
                await obj.DeletePhotoByNameGZ(photocode);

                return Json(new { success = true, message = "Photo deleted successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Server Error: " + ex.Message });
            }
        }
        public ActionResult _AddToStory()
        {
            return PartialView(); // absolute path to view
        }


        public ActionResult Settings()
        {
            User u = new User();
            try
            {
                u.UserCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action

            }


            ViewBag.ActiveSection = "Settings";
            return View();
        }
        public ActionResult Terms()
        {
            ViewBag.ActiveSection = "Terms";
            return View();
        }
        public ActionResult ContactUs()
        {
            ViewBag.ActiveSection = "ContactUs";
            return View();
        }
        [HttpGet]
        public async Task<ActionResult> Feedback()
        {
            // 1. Check for the session variable first.
            if (Session["UserCode"] == null)
            {
                // If the session doesn't exist, redirect to the login/home page.
                return RedirectToAction("Index");
            }

            // 2. Get the user code from the session once.
            string userCode = Session["UserCode"].ToString();

            // 3. Perform your async database check.
            BALUser bal = new BALUser();
            bool hasFeedback = await bal.CheckFeedbackExists(userCode);

            // 4. Pass the result to the view using ViewBag.
            ViewBag.HasFeedback = hasFeedback;
            ViewBag.ActiveSection = "Feedback";

            // 5. Return the view.
            return View();
        }
        public ActionResult Logout()
        {
            User u = new User();
            try
            {
                u.UserCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index"); // Or your
                                                  // action

            }
            ViewBag.ActiveSection = "Logout";
            return View();
        }


        /// <summary>
        ///  for verifiying the payement  and saving the transaction in the transaction table 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<JsonResult> VerifyPayment(PaymentVerificationModel model)
        {
            string razorpayKeyId = "rzp_test_SuiD6rSu96655f";
            string razorpayKeySecret = "0kP1YqIwpGnIlUgCIQWnoamx";
            string paymentMethodType = "Unknown"; // Default value

            try
            {
                // 1. Verify Signature (Security First)
                Dictionary<string, string> attributes = new Dictionary<string, string>
        {
            { "razorpay_payment_id", model.razorpay_payment_id },
            { "razorpay_order_id", model.razorpay_order_id },
            { "razorpay_signature", model.razorpay_signature }
        };
                Utils.verifyPaymentSignature(attributes);

                // --- NEW: Fetch payment details from Razorpay to get the method ---
                try
                {
                    RazorpayClient client = new RazorpayClient(razorpayKeyId, razorpayKeySecret);
                    Payment payment = client.Payment.Fetch(model.razorpay_payment_id);

                    // Get the primary payment method (e.g., "card", "upi", "netbanking")
                    string method = payment["method"];

                    if (!string.IsNullOrEmpty(method))
                    {
                        paymentMethodType = method;
                    }
                }
                catch (Exception ex)
                {
                    // Log if fetching details fails, but don't stop the transaction
                    Console.WriteLine($"Could not fetch payment details for {model.razorpay_payment_id}: {ex.Message}");
                }
                // --- End of new block ---

                // 2. Save Transaction to your Database
                // Ensure your BAL method can accept the 'paymentMethodType' string
                bool saveSuccess = await objbal.SavePaymentTransactionSD(
                    model.razorpay_payment_id,
                    model.userCode,
                    model.selectedPlanId,
                    model.razorpay_order_id,
                    paymentMethodType // Pass the simplified payment method string
                );

                if (saveSuccess)
                {
                    // --- START: Code to send detailed confirmation email ---
                    try
                    {
                        // 1. --- Fetch Current User Details ---
                        User userModelForQuery = new User { UserCode = model.userCode };
                        DataSet userdata = await objbal.GetDashboardInfoUserSD(userModelForQuery);
                        User currentUserProfile = null;

                        if (userdata != null && userdata.Tables.Count > 0 && userdata.Tables[0].Rows.Count > 0)
                        {
                            DataRow userRow = userdata.Tables[0].Rows[0];
                            currentUserProfile = new User
                            {
                                UserCode = userRow["UserCode"].ToString(),
                                FullName = userRow["FullName"].ToString(),
                                Email = userRow["Email"].ToString()
                            };
                        }

                        // 2. --- Fetch Selected Plan Details ---
                        User planModelForQuery = new User { PlanId = model.selectedPlanId };
                        DataSet userUpgradeDataSet = await objbal.GetSpecificPlanSD(planModelForQuery);
                        User selectedPlan = null;

                        if (userUpgradeDataSet != null && userUpgradeDataSet.Tables.Count > 0 && userUpgradeDataSet.Tables[0].Rows.Count > 0)
                        {
                            // Assuming the PlanId returns only one plan, we take the first row.
                            DataRow row = userUpgradeDataSet.Tables[0].Rows[0];
                            selectedPlan = new User
                            {
                                PlanName = row["PlanName"].ToString(),
                                AmountSD = Convert.ToDecimal(row["Amount"]),
                                Duration = row["Duration"].ToString(), // e.g., "3 Months"
                                InterestSD = int.Parse(row["interest"].ToString()),
                                ProfileCardSD = int.Parse(row["profilecards"].ToString()),
                                MessageLimitSD = int.Parse(row["MessageLimit"].ToString()),
                                ViewProfileSD = int.Parse(row["viewprofile"].ToString()),
                                MessagePersonSD = int.Parse(row["MessagePerson"].ToString())
                            };
                        }

                        // 3. --- Proceed only if we have all details ---
                        if (currentUserProfile != null && selectedPlan != null)
                        {
                            // 4. --- Calculate Start and Expiration Dates ---
                            DateTime startDate = DateTime.Now;
                            DateTime expirationDate = startDate; // Default to start date
                            string durationString = selectedPlan.Duration; // e.g., "3 Months"

                            var durationParts = durationString.Split(' ');
                            if (durationParts.Length == 2 && int.TryParse(durationParts[0], out int number))
                            {
                                string unit = durationParts[1].ToLower();
                                switch (unit)
                                {
                                    case "day":
                                    case "days":
                                        expirationDate = startDate.AddDays(number);
                                        break;
                                    case "month":
                                    case "months":
                                        expirationDate = startDate.AddMonths(number);
                                        break;
                                    case "year":
                                    case "years":
                                        expirationDate = startDate.AddYears(number);
                                        break;
                                }
                            }

                            // 5. --- Create the detailed email body ---
                            string subject = $"Purchase Confirmation: Your {selectedPlan.PlanName}";
                            string body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h1 style='color: #004d00;'>Thank You, {currentUserProfile.FullName}!</h1>
                    <p>Your subscription to the <strong>{selectedPlan.PlanName}</strong> has been successfully processed. Your new benefits are now active.</p>
                    
                    <h2 style='color: #333;'>Receipt Details</h2>
                    <table border='1' cellpadding='10' cellspacing='0' style='border-collapse: collapse; width: 100%;'>
                        <tr style='background-color: #f2f2f2;'><td colspan='2'><strong>User Information</strong></td></tr>
                        <tr><td><strong>Full Name</strong></td><td>{currentUserProfile.FullName}</td></tr>
                        <tr><td><strong>Email</strong></td><td>{currentUserProfile.Email}</td></tr>

                        <tr style='background-color: #f2f2f2;'><td colspan='2'><strong>Subscription Details</strong></td></tr>
                        <tr><td><strong>Plan Name</strong></td><td>{selectedPlan.PlanName}</td></tr>
                        <tr><td><strong>Amount Paid</strong></td><td>{selectedPlan.AmountSD:C}</td></tr>
                        <tr><td><strong>Subscription Start</strong></td><td>{startDate:dddd, MMMM dd, yyyy}</td></tr>
                        <tr><td><strong>Subscription Ends</strong></td><td>{expirationDate:dddd, MMMM dd, yyyy}</td></tr>
                        
                        <tr style='background-color: #f2f2f2;'><td colspan='2'><strong>Transaction Information</strong></td></tr>
                        <tr><td><strong>Payment ID</strong></td><td>{model.razorpay_payment_id}</td></tr>
                        <tr><td><strong>Order ID</strong></td><td>{model.razorpay_order_id}</td></tr>
                        <tr><td><strong>Payment Method</strong></td><td>{paymentMethodType}</td></tr>
                    </table>

                    <h2 style='color: #333;'>Your Plan Features</h2>
                    <ul>
                        <li>Send up to <strong>{selectedPlan.InterestSD}</strong> interests.</li>
                        <li>View up to <strong>{selectedPlan.ProfileCardSD}</strong> matching profiles.</li>
                        <li>Send up to <strong>{selectedPlan.MessageLimitSD}</strong> messages per person.</li>
                        <li>Chat with up to <strong>{selectedPlan.MessagePersonSD}</strong> new people.</li>
                        <li>View <strong>{selectedPlan.ViewProfileSD}</strong> detailed profiles.</li>
                    </ul>

                    <p>Thank you for choosing us!<br/><strong>Your Application Team</strong></p>
                </body>
                </html>";

                            // 6. --- Call your email function ---
                            // Ensure your Emailas function's body parameter is set to handle HTML.
                            // MailMessage mail = new MailMessage(); mail.IsBodyHtml = true;
                            sendEmail.Emailas(currentUserProfile.Email, body, subject);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the email error, but don't fail the transaction.
                        Console.WriteLine($"Failed to send confirmation email for order {model.razorpay_order_id}. Error: {ex.Message}");
                    }
                    // --- END: Code to send email ---

                    return Json(new { success = true, message = "Payment verified.", redirectUrl = Url.Action("Dashboard", "User") });
                }
                else
                {
                    return Json(new { success = false, message = "Payment verified, but failed to save transaction." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Payment verification failed: " + ex.Message });
            }
        }



        // POST: User/VerifyPayment

        // for just testing purpose
        [HttpPost]
        public async Task<ActionResult> ProceedToPayment(int planId)
        {
            // --- IMPORTANT: Replace with your actual Razorpay Key ID and Key Secret ---
            string razorpayKeyId = "rzp_test_SuiD6rSu96655f";
            string razorpayKeySecret = "0kP1YqIwpGnIlUgCIQWnoamx";

            try
            {
                // 1. --- Verify User Session ---
                //if (Session["UserCode"] == null)
                //{
                //    // If the user's session has expired, redirect them to the login page.
                //    return RedirectToAction("Login", "Account"); // Or your login action
                //}


                string userSessionCode = string.Empty;


                try
                {
                    userSessionCode = Session["UserCode"].ToString();
                }
                catch
                {
                    return RedirectToAction("Index"); // Or your login action

                }

                // 2. --- Fetch Current User Details ---
                User userModelForQuery = new User { UserCode = userSessionCode };
                DataSet userdata = await objbal.GetDashboardInfoUserSD(userModelForQuery);
                User currentUserProfile = null;

                if (userdata != null && userdata.Tables.Count > 0 && userdata.Tables[0].Rows.Count > 0)
                {
                    DataRow userRow = userdata.Tables[0].Rows[0];
                    currentUserProfile = new User
                    {
                        UserCode = userRow["UserCode"].ToString(),
                        FullName = userRow["FullName"].ToString(),
                        Email = userRow["Email"].ToString()
                        // Add any other user properties you might need
                    };
                }

                if (currentUserProfile == null)
                {
                    // Handle case where user data could not be fetched
                    TempData["ErrorMessage"] = "Could not verify user session. Please log in again.";
                    return RedirectToAction("Login", "Account");
                }

                // 3. --- Fetch Selected Plan Details ---
                User planModelForQuery = new User { PlanId = planId };
                DataSet userUpgradeDataSet = await objbal.GetSpecificPlanSD(planModelForQuery);
                List<User> selectedPlanFeatures = new List<User>();

                if (userUpgradeDataSet != null && userUpgradeDataSet.Tables.Count > 0 && userUpgradeDataSet.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in userUpgradeDataSet.Tables[0].Rows)
                    {
                        selectedPlanFeatures.Add(new User
                        {
                            PlanName = row["PlanName"].ToString(),
                            //Feature = row["Feature"].ToString(),
                            AmountSD = Convert.ToDecimal(row["Amount"]),
                            Duration = row["Duration"].ToString(),
                            IsbestValueSD = Convert.ToInt32(row["IsBestValue"]),
                            //StatusId = Convert.ToInt32(row["Status"]),
                            PlanId = Convert.ToInt32(row["PlanId"]),


                            ////Due to changes in feature table  i have to Modify this code 

                            InterestSD = int.Parse(row["interest"].ToString()), // can send upto interest
                            ProfileCardSD = int.Parse(row["profilecards"].ToString()), // can see upto matches
                            MessageLimitSD = int.Parse(row["MessageLimit"].ToString()), // can chat upto message perperson
                            ViewProfileSD = int.Parse(row["viewprofile"].ToString()), // can view upto details Profile
                            MessagePersonSD = int.Parse(row["MessagePerson"].ToString()), // can chat with upto person




                        });
                    }
                }

                if (!selectedPlanFeatures.Any())
                {
                    // Handle case where plan details could not be found
                    TempData["ErrorMessage"] = "The selected plan could not be found. Please try again.";
                    return RedirectToAction("Upgrade");
                }

                // 4. --- Create Razorpay Order ---
                var planDetails = selectedPlanFeatures.First();
                var amountInPaisa = (int)(planDetails.AmountSD * 100);

                RazorpayClient client = new RazorpayClient(razorpayKeyId, razorpayKeySecret);

                // --- FIX: Create a shorter, unique receipt ID ---
                string shortGuid = Guid.NewGuid().ToString().Substring(0, 8);
                string receiptId = $"receipt_{planId}_{shortGuid}"; // Example: "receipt_2_a1b2c3d4" - this is well under 40 chars

                Dictionary<string, object> options = new Dictionary<string, object>
        {
            { "amount", amountInPaisa },
            { "currency", "INR" },
            { "receipt", receiptId }, // Use the new, shorter receipt ID
            { "payment_capture", 1 }
        };

                Order order = client.Order.Create(options);
                string razorpayOrderId = order["id"].ToString();

                // 5. --- Populate ViewBag for the Checkout View ---
                ViewBag.RazorpayKeyIdSD = razorpayKeyId;
                ViewBag.RazorpayOrderIdSD = razorpayOrderId;
                ViewBag.SelectedPlanId = planId;
                ViewBag.UserCodeSD = currentUserProfile.UserCode;
                ViewBag.UserupgradeList = selectedPlanFeatures; // Pass the full list of plan features

                // Pass user details for pre-filling payment form (optional but recommended)
                ViewBag.UserEmail = currentUserProfile.Email;
                ViewBag.UserFullName = currentUserProfile.FullName;


                // 6. --- Render the Checkout view ---
                return View("Checkout");
            }
            catch (Exception ex)
            {
                // Log the detailed exception for debugging purposes
                Console.WriteLine($"Error in ProceedToPayment: {ex.Message}");
                // Provide a generic error message to the user
                TempData["ErrorMessage"] = "An unexpected error occurred while preparing your order. Please try again.";
                return RedirectToAction("Upgrade");
            }
        }



        //////
        /// from this prasad method for registration 7-8-25 and new mergr 13-09-25
        /// 

        /// 
        BALUser bal = new BALUser();
        private readonly BALUser _balUser = new BALUser();

        //get register
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        //get posted by
        [HttpGet]
        public async Task<JsonResult> GetPostedBy()
        {
            var postedByList = await _balUser.GetPostedByListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OTP()
        {
            return View();
        }



        [HttpGet]
        public ActionResult PersonalDetail()
        {

            ViewBag.Step = 1;
            return View();
        }

        //get body type
        [HttpGet]
        public async Task<JsonResult> GetBodyType()
        {
            var postedByList = await bal.GetBodyTypeListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //getmaritial status
        [HttpGet]
        public async Task<JsonResult> GetMaritialStatus()
        {
            var postedByList = await bal.GetMaritialStatusListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //getpersonal maritial status
        [HttpGet]
        public async Task<JsonResult> PersonalGetMaritialStatus()
        {
            var postedByList = await bal.PersonalGetMaritialStatusListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //get mother toungue
        [HttpGet]
        public async Task<JsonResult> GetMotherTounge()
        {
            var postedByList = await bal.GetMotherToungeListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //get diet
        [HttpGet]
        public async Task<JsonResult> GetDiet()
        {
            var postedByList = await bal.GetDietListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //get blood group
        [HttpGet]
        public async Task<JsonResult> GetBloodGroup()
        {
            var postedByList = await bal.GetBloodGroupListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //get height
        [HttpGet]
        public async Task<JsonResult> GetHeight()
        {
            var postedByList = await bal.GetHeightListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //get country
        [HttpGet]
        public async Task<JsonResult> GetCountry()
        {
            var postedByList = await bal.GetCountryListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //get state
        [HttpGet]
        public async Task<JsonResult> GetState(int countryId)
        {
            var list = await bal.GetStateListAsync(countryId);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        //get city
        [HttpGet]
        public async Task<JsonResult> GetCity(int stateId)
        {
            var list = await bal.GetCityListAsync(stateId);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        //get occupation
        [HttpGet]
        public async Task<JsonResult> Getoccupation()
        {
            var postedByList = await bal.GetoccupationListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //get mother ocuupation
        [HttpGet]
        public async Task<JsonResult> Getmotheroccupation()
        {
            var postedByList = await bal.GetmotheroccupationListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //get income
        [HttpGet]
        public async Task<JsonResult> Getincome()
        {
            var postedByList = await bal.GetincomeListAsync();
            return Json(postedByList, JsonRequestBehavior.AllowGet);
        }

        //get religion
        [HttpGet]
        public async Task<JsonResult> GetReligion()
        {
            var religions = await bal.GetReligionListAsync();
            return Json(religions, JsonRequestBehavior.AllowGet);
        }

        //get cast
        [HttpGet]
        public async Task<JsonResult> GetCast(int religionId)
        {
            var castList = await bal.GetCastListAsync(religionId);
            return Json(castList, JsonRequestBehavior.AllowGet);
        }

        //get document type
        [HttpGet]
        public async Task<JsonResult> GetDocumentType()
        {
            var document = await bal.GetDocumentTypeListAsync();
            return Json(document, JsonRequestBehavior.AllowGet);
        }

        //get gotra
        [HttpGet]
        public async Task<JsonResult> GetGotra()
        {
            var religions = await bal.GetGotraListAsync();
            return Json(religions, JsonRequestBehavior.AllowGet);
        }

        //get skin
        [HttpGet]
        public async Task<JsonResult> GetSkin()
        {
            var skins = await bal.GetSkinListAsync();
            return Json(skins, JsonRequestBehavior.AllowGet);
        }

        //get habit
        //get habit
        [HttpGet]
        public async Task<JsonResult> GetHabit()   // Smoking Habits
        {
            var habits = await bal.GetHabitListAsync();
            return Json(habits, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<JsonResult> GetHabits()  // Drinking Habits
        {
            var habits = await bal.GetHabitListdAsync();
            return Json(habits, JsonRequestBehavior.AllowGet);
        }

        //get partner prefences
        [HttpGet]
        public ActionResult PartnerPrefernces()
        {
            ViewBag.Step = 4;
            return View();
        }

        //get qualification
        [HttpGet]
        public async Task<JsonResult> GetQualification()
        {
            var religions = await bal.GetQualificationListAsync();
            return Json(religions, JsonRequestBehavior.AllowGet);
        }

        //get course
        [HttpGet]
        public async Task<JsonResult> GetCourse(int qualificationid)
        {
            var list = await bal.GetCourseListAsync(qualificationid);
            return Json(list, JsonRequestBehavior.AllowGet);
        }


        //Save religion
        [HttpPost]
        public JsonResult SaveReligion(User model)
        {
            Session["Religion"] = model;
            return Json(new { success = true });
        }


        //load carrier data
        [HttpGet]
        public JsonResult LoadCarrier() =>
        Json(Session["Carrier"] as User ?? new User(), JsonRequestBehavior.AllowGet);

        // Save carrier data in session
        [HttpPost]
        public JsonResult SaveCarrier(User model)
        {
            Session["Carrier"] = model;
            return Json(new { success = true });
        }

        // ----------------- Personal Details -----------------
      
            public JsonResult LoadPersonalDetail()
            {
                var user = Session["UserModel"] as User;
                return Json(user, JsonRequestBehavior.AllowGet);
            }
        [HttpPost]
        public async Task<JsonResult> SavePersonalDetail(User model)
        {
            // Step 1: Check session
            if (Session["UserModel"] == null)
            {
                return Json(new { success = false, message = "Your session has expired. Please start over." });
            }

            var sessionUser = (User)Session["UserModel"];

            // Step 2: Ensure UserCode exists (should come from VerifyOTP step)
            if (string.IsNullOrEmpty(sessionUser.UserCode))
            {
                return Json(new { success = false, message = "A critical error occurred: User identity is missing. Please try again." });
            }

            // Assign the existing session UserCode to model (to keep consistency)
            model.UserCode = sessionUser.UserCode;

            // Step 3: Save formatted MobileNumber
            if (!string.IsNullOrWhiteSpace(model.PhoneCode) && !string.IsNullOrWhiteSpace(model.MobileNumber))
                sessionUser.MobileNumber = $"{model.PhoneCode} {model.MobileNumber}";
            else
                sessionUser.MobileNumber = model.MobileNumber;

            // Step 4: Save formatted Alternate MobileNumber
            if (!string.IsNullOrWhiteSpace(model.PhoneCode) && !string.IsNullOrWhiteSpace(model.AltMobileNumber))
                sessionUser.AltMobileNumber = $"{model.PhoneCode} {model.AltMobileNumber}";
            else
                sessionUser.AltMobileNumber = model.AltMobileNumber;

            // Step 5: Save IDs (avoid null City/State/Country)
            sessionUser.PersonalCountryName = model.PersonalCountryName;
            sessionUser.PersonalStateName = model.PersonalStateName;
            sessionUser.PersonalCityName = model.PersonalCityName;

            // Step 6: Save names (for display)
            sessionUser.PersonalCountryName = model.PersonalCountryName;
            sessionUser.PersonalStateName = model.PersonalStateName;
            sessionUser.PersonalCityName = model.PersonalCityName;

            // Step 7: Save remaining details
            sessionUser.BodyType = model.BodyType;
            sessionUser.PermanentAddress = model.PermanentAddress;
            sessionUser.CorrespondAddress = model.CorrespondAddress;
            sessionUser.PersonalMaritialStatus = model.PersonalMaritialStatus;
            sessionUser.PersonalMotherToungue = model.PersonalMotherToungue;
            sessionUser.PersonalSkin = model.PersonalSkin;
            sessionUser.PersonalSmoke = model.PersonalSmoke;
            sessionUser.PersonalDrink = model.PersonalDrink;
            sessionUser.Bio = model.Bio;
            sessionUser.DisabilityName = model.DisabilityName;
            sessionUser.DiseaseName = model.DiseaseName;
            sessionUser.PersonalDiet = model.PersonalDiet;
            sessionUser.PersonalBloodGroup = model.PersonalBloodGroup;
            sessionUser.PersonalHeight = model.PersonalHeight;
            sessionUser.Disability = model.Disability;

            // Step 8: Update Session again
            Session["UserModel"] = sessionUser;
            Session["UserCode"] = sessionUser.UserCode; // optional but safe

            // Step 9: Return success
            return Json(new { success = true, userCode = sessionUser.UserCode });
        }


        //[HttpPost]

        //public async Task<JsonResult> SavePersonalDetail(User model) // 'model' madhe View/Form madhun alela data ahe

        //{

        //    // Step 1: Session madhun 'master' user object kadha.

        //    // Jar session nasela tar process pudhe vadhvun kahihi fayda nahi.

        //    if (Session["UserModel"] == null)

        //    {

        //        return Json(new { success = false, message = "Your session has expired. Please start over." });

        //    }



        //    var sessionUser = (User)Session["UserModel"];



        //    // Step 2: Session madhil UserCode ahe ka te check kara. He critical ahe.

        //    if (string.IsNullOrEmpty(sessionUser.UserCode))

        //    {

        //        // He vhaylach nako. Jar zale tar mhanje VerifyOTP step barobar zali nahi.

        //        // Ithe navin code generate karu naka. Error dakhva.

        //        return Json(new { success = false, message = "A critical error occurred: User identity is missing. Please try again." });

        //    }



        //    // Step 3: View madhun alelya navin mahitine session object la update kara.

        //    // UserCode la KADHIHI update karu naka. To VerifyOTP madhe final zala ahe.



        //    // Mobile Number logic (he adhipasunach barobar ahe)

        //    if (!string.IsNullOrWhiteSpace(model.PhoneCode) && !string.IsNullOrWhiteSpace(model.MobileNumber))

        //    {

        //        sessionUser.MobileNumber = $"{model.PhoneCode} {model.MobileNumber}";

        //    }

        //    else

        //    {

        //        sessionUser.MobileNumber = model.MobileNumber;

        //    }



        //    // Alternate Mobile Number logic

        //    if (!string.IsNullOrWhiteSpace(model.PhoneCode) && !string.IsNullOrWhiteSpace(model.AltMobileNumber))

        //    {

        //        sessionUser.AltMobileNumber = $"{model.PhoneCode} {model.AltMobileNumber}";

        //    }

        //    else

        //    {

        //        sessionUser.AltMobileNumber = model.AltMobileNumber;

        //    }



        //    // Baki sarva personal details update kara

        //    sessionUser.BodyType = model.BodyType;

        //    sessionUser.PermanentAddress = model.PermanentAddress;

        //    sessionUser.CorrespondAddress = model.CorrespondAddress;

        //    sessionUser.PersonalMaritialStatus = model.PersonalMaritialStatus;

        //    sessionUser.PersonalMotherToungue = model.PersonalMotherToungue;

        //    sessionUser.PersonalCountryName = model.PersonalCountryName;

        //    sessionUser.PersonalStateName = model.PersonalStateName;

        //    sessionUser.PersonalCityName = model.PersonalCityName;

        //    sessionUser.PersonalSkin = model.PersonalSkin;

        //    sessionUser.PersonalSmoke = model.PersonalSmoke;

        //    sessionUser.PersonalDrink = model.PersonalDrink;

        //    sessionUser.Bio = model.Bio;

        //    sessionUser.DisabilityName = model.DisabilityName;

        //    sessionUser.DiseaseName = model.DiseaseName;

        //    sessionUser.PersonalDiet = model.PersonalDiet;

        //    sessionUser.PersonalBloodGroup = model.PersonalBloodGroup;

        //    sessionUser.PersonalHeight = model.PersonalHeight;

        //    sessionUser.Disability = model.Disability;



        //    // Step 4: Update kelela object parat session madhe theva.

        //    // He mahatvache ahe mhanun pudhil page (Carrier) la updated data milel.

        //    Session["UserModel"] = sessionUser;



        //    // Step 5: Success response pathva. UserCode session madhun ghya, model madhun nahi.

        //    return Json(new { success = true, userCode = sessionUser.UserCode });

        //}


        //[HttpPost]
        //public async Task<JsonResult> SavePersonalDetail(User model)
        //{
        //    if (Session["UserModel"] == null)
        //        Session["UserModel"] = new User();

        //    var sessionUser = (User)Session["UserModel"];

        //    // If UserCode is empty, get the next available one from the database
        //    if (string.IsNullOrEmpty(model.UserCode))
        //    {
        //        string nextCode = await _balUser.GetNextUserCodeAsync(); // BAL call
        //        model.UserCode = nextCode;
        //    }

        //    // Save UserCode in session
        //    Session["UserCode"] = model.UserCode;
        //    sessionUser.UserCode = model.UserCode;

        //    // ✅ CHANGED: Combine PhoneCode, a space, and MobileNumber
        //    if (!string.IsNullOrWhiteSpace(model.PhoneCode) && !string.IsNullOrWhiteSpace(model.MobileNumber))
        //    {
        //        // Using string interpolation for clarity (e.g., "+91" + " " + "9876543210")
        //        sessionUser.MobileNumber = $"{model.PhoneCode} {model.MobileNumber}";
        //    }
        //    else
        //    {
        //        sessionUser.MobileNumber = model.MobileNumber;
        //    }

        //    // ✅ CHANGED: Combine PhoneCode, a space, and Alternate Mobile Number
        //    if (!string.IsNullOrWhiteSpace(model.PhoneCode) && !string.IsNullOrWhiteSpace(model.AltMobileNumber))
        //    {
        //        sessionUser.AltMobileNumber = $"{model.PhoneCode} {model.AltMobileNumber}";
        //    }
        //    else
        //    {
        //        sessionUser.AltMobileNumber = model.AltMobileNumber;
        //    }


        //    // Update the rest of the personal details
        //    sessionUser.BodyType = model.BodyType;
        //    sessionUser.PermanentAddress = model.PermanentAddress;
        //    sessionUser.CorrespondAddress = model.CorrespondAddress;
        //    sessionUser.PersonalMaritialStatus = model.PersonalMaritialStatus;
        //    sessionUser.PersonalMotherToungue = model.PersonalMotherToungue;
        //    sessionUser.PersonalCountryName = model.PersonalCountryName;
        //    sessionUser.PersonalStateName = model.PersonalStateName;
        //    sessionUser.PersonalCityName = model.PersonalCityName;
        //    sessionUser.PersonalSkin = model.PersonalSkin;
        //    sessionUser.PersonalSmoke = model.PersonalSmoke;
        //    sessionUser.PersonalDrink = model.PersonalDrink;
        //    sessionUser.Bio = model.Bio;
        //    sessionUser.DisabilityName = model.DisabilityName;
        //    sessionUser.DiseaseName = model.DiseaseName;
        //    sessionUser.PersonalDiet = model.PersonalDiet;
        //    sessionUser.PersonalBloodGroup = model.PersonalBloodGroup;
        //    sessionUser.PersonalHeight = model.PersonalHeight;
        //    sessionUser.Disability = model.Disability;

        //    Session["UserModel"] = sessionUser;

        //    return Json(new { success = true, userCode = model.UserCode });
        //}
        // ----------------- Family Lifestyle -----------------
        public ActionResult FamilyLifestyle()
            {
                if (Session["UserCode"] == null)
                    return RedirectToAction("Index", "User");

                ViewBag.Step = 2;
                return View((User)Session["UserModel"]);
            }

            public JsonResult LoadFamilyLifestyle()
            {
                var user = Session["UserModel"] as User;
                return Json(user, JsonRequestBehavior.AllowGet);
            }

            [HttpPost]
            public JsonResult FamilyLifestyle(User model) // ✅ SUDHARLELI METHOD
            {
                if (Session["UserModel"] == null)
                {
                    // Session naslyas error pathva. Navin user banavu naka.
                    return Json(new { success = false, message = "Your session has expired. Please reload the page." });
                }

                var sessionUser = (User)Session["UserModel"];

                if (string.IsNullOrEmpty(sessionUser.UserCode))
                {
                    return Json(new { success = false, message = "A critical error occurred: User identity is missing." });
                }

                sessionUser.FatherName = model.FatherName;
                sessionUser.FatherOccupation = model.FatherOccupation;
                sessionUser.MotherName = model.MotherName;
                sessionUser.MotherOccupation = model.MotherOccupation;
                sessionUser.BrotherCount = model.BrotherCount;
                sessionUser.SisterCount = model.SisterCount;
                sessionUser.MarriedCount = model.MarriedCount;

                Session["UserModel"] = sessionUser;

                return Json(new { success = true });
            }

            // ----------------- Religion -----------------
            public ActionResult Religion()
            {
                if (Session["UserCode"] == null)
                    return RedirectToAction("Index", "User");

                ViewBag.Step = 3;
                return View((User)Session["UserModel"]);
            }

            public JsonResult LoadReligion()
            {
                var user = Session["UserModel"] as User;
                return Json(user, JsonRequestBehavior.AllowGet);
            }

            [HttpPost]
            public JsonResult Religion(User model) // ✅ SUDHARLELI METHOD
            {
                if (Session["UserModel"] == null)
                {
                    return Json(new { success = false, message = "Your session has expired. Please reload the page." });
                }

                var sessionUser = (User)Session["UserModel"];

                if (string.IsNullOrEmpty(sessionUser.UserCode))
                {
                    return Json(new { success = false, message = "A critical error occurred: User identity is missing." });
                }

                sessionUser.PersonalReligion = model.PersonalReligion;
                sessionUser.PersonalCast = model.PersonalCast;
                sessionUser.PersonalGotra = model.PersonalGotra;
                sessionUser.ReligionCountry = model.ReligionCountry;
                sessionUser.ReligionState = model.ReligionState;
                sessionUser.ReligionCity = model.ReligionCity;
                sessionUser.MangikId = model.MangikId; // Conversion chi garaj nahi, model binding handle karel
                sessionUser.TimeOfBirth = model.TimeOfBirth;

                Session["UserModel"] = sessionUser;

                return Json(new { success = true });
            }

            // ----------------- Partner Preferences -----------------
            public ActionResult PartnerPreferences()
            {
                if (Session["UserCode"] == null)
                    return RedirectToAction("Index", "User");

                ViewBag.Step = 4;
                return View((User)Session["UserModel"]);
            }

            public JsonResult LoadPartnerPreferences()
            {
                var user = Session["UserModel"] as User;
                return Json(user, JsonRequestBehavior.AllowGet);
            }

            [HttpPost]
            public JsonResult SavePartnerPreferences(User model) // ✅ SUDHARLELI METHOD
            {
                if (Session["UserModel"] == null)
                {
                    return Json(new { success = false, message = "Your session has expired. Please reload the page." });
                }

                var sessionUser = (User)Session["UserModel"];

                if (string.IsNullOrEmpty(sessionUser.UserCode))
                {
                    return Json(new { success = false, message = "A critical error occurred: User identity is missing." });
                }

                // Sarva partner preference properties update kara
                sessionUser.PartnerMotherTongueIds = model.PartnerMotherTongueIds;
                sessionUser.PartnerReligionIds = model.PartnerReligionIds;
                sessionUser.PartnerCastIds = model.PartnerCastIds;
                sessionUser.PartnerMaritialStatusIds = model.PartnerMaritialStatusIds;
                sessionUser.PartnerCountryIds = model.PartnerCountryIds;
                sessionUser.PartnerStateIds = model.PartnerStateIds;
                sessionUser.PartnerCityIds = model.PartnerCityIds;
                sessionUser.PartnerDietIds = model.PartnerDietIds;
                sessionUser.PartnerBodyTypeIds = model.PartnerBodyTypeIds;
                sessionUser.PartnerSectorIds = model.PartnerSectorIds;
                sessionUser.PartnerSkinIds = model.PartnerSkinIds;
                sessionUser.PartnerEducationIds = model.PartnerEducationIds;
                sessionUser.PartnerIncomeIds = model.PartnerIncomeIds;
                sessionUser.PartnerMinAge = model.PartnerMinAge;
                sessionUser.PartnerMaxAge = model.PartnerMaxAge;
                sessionUser.PartnerMinHeight = model.PartnerMinHeight;
                sessionUser.PartnerMaxHeight = model.PartnerMaxHeight;

                Session["UserModel"] = sessionUser;

                return Json(new { success = true });
            }

            // ----------------- Career -----------------
            public ActionResult Carrier()
            {
                if (Session["UserCode"] == null)
                    return RedirectToAction("Index", "User");

                ViewBag.Step = 5;
                return View((User)Session["UserModel"]);
            }

            [HttpGet]
            public JsonResult LoadCareerData()
            {
                var user = Session["UserModel"] as User;
                return Json(user, JsonRequestBehavior.AllowGet);
            }

            [HttpPost]
            public JsonResult SaveCareerData(User model) // ✅ SUDHARLELI METHOD
            {
                if (Session["UserModel"] == null)
                {
                    return Json(new { success = false, message = "Your session has expired. Please reload the page." });
                }

                var sessionUser = (User)Session["UserModel"];

                if (string.IsNullOrEmpty(sessionUser.UserCode))
                {
                    return Json(new { success = false, message = "A critical error occurred: User identity is missing." });
                }

                sessionUser.CarrierEducation = model.CarrierEducation;
                sessionUser.CarrierCourseName = model.CarrierCourseName;
                sessionUser.CollegeName = model.CollegeName;
                sessionUser.CarrierSector = model.CarrierSector;
                sessionUser.WorkingAs = model.WorkingAs;
                sessionUser.CompanyName = model.CompanyName;
                sessionUser.CarrierCountry = model.CarrierCountry;
                sessionUser.CarrierState = model.CarrierState;
                sessionUser.CarrierCity = model.CarrierCity;
                sessionUser.CarrierSalary = model.CarrierSalary;
                sessionUser.DocumentType = model.DocumentType;
                sessionUser.Photo = model.Photo;
                sessionUser.Document = model.Document;

                Session["UserModel"] = sessionUser;

                return Json(new { success = true });
            }




        //[HttpPost]
        //public async Task<ActionResult> Carrier(HttpPostedFileBase PhotoFile, HttpPostedFileBase DocumentFile, string actionType)
        //{
        //    if (Session["UserModel"] == null)
        //    {
        //        TempData["Error"] = "Session expired. Please re-fill the form.";
        //        return RedirectToAction("PersonalDetail");
        //    }

        //    var user = (User)Session["UserModel"];

        //    // Ensure folder paths exist
        //    string mediaFolder = Server.MapPath("~/Content/Assets/Media");
        //    string docFolder = Server.MapPath("~/Content/Assets/Documents");


        //    if (!Directory.Exists(mediaFolder))
        //        Directory.CreateDirectory(mediaFolder);

        //    if (!Directory.Exists(docFolder))
        //        Directory.CreateDirectory(docFolder);

        //    // Save Photo
        //    if (PhotoFile != null && PhotoFile.ContentLength > 0)
        //    {
        //        string photoFileName = Path.GetFileName(PhotoFile.FileName);
        //        string photoPath = Path.Combine(mediaFolder, photoFileName);
        //        PhotoFile.SaveAs(photoPath);

        //        user.Photo = photoFileName;
        //    }

        //    // Save Document
        //    if (DocumentFile != null && DocumentFile.ContentLength > 0)
        //    {
        //        string docFileName = Path.GetFileName(DocumentFile.FileName);
        //        string docPath = Path.Combine(docFolder, docFileName);
        //        DocumentFile.SaveAs(docPath);

        //        user.Document = docFileName;
        //        user.DocumentPDF = docFileName; // used for DB
        //    }

        //    // Final Submit
        //    if (actionType == "SaveAll")
        //    {
        //        user.UserCode = await BALUser.Instance.GenerateUserCodeAsync();

        //        string photoCode = bal.GeneratePhotoCode();
        //        user.PhotoCode = photoCode;
        //        user.ProfilePhotoCode = photoCode;

        //        bool result = await BALUser.Instance.InsertFullRegistrationAsync(user);

        //        if (result)
        //        {
        //            var emailHelper = new BALUser();
        //            emailHelper.SendRegistrationCompleteEmail(user.Email, user.FullName);

        //            Session.Clear();
        //            TempData["Success"] = "Registration completed successfully!";
        //            return RedirectToAction("Login");
        //        }
        //        else
        //        {
        //            TempData["Error"] = "Error while saving data.";
        //            return View(user);
        //        }
        //    }

        //    return View(user);
        //}
        [HttpPost]
        public async Task<ActionResult> Carrier(HttpPostedFileBase PhotoFile, HttpPostedFileBase DocumentFile, string actionType)
        {
            if (Session["UserModel"] == null)
            {
                TempData["Error"] = "Session expired. Please re-fill the form.";
                return RedirectToAction("PersonalDetail");
            }

            var user = (User)Session["UserModel"];

            // ✅ Use the same UserCode from session (generated during OTP verification)
            user.UserCode = Session["UserCode"]?.ToString();
            if (string.IsNullOrEmpty(user.UserCode))
            {
                TempData["Error"] = "User session invalid. Please re-login.";
                return RedirectToAction("Login");
            }

            // Ensure folder paths exist
            string mediaFolder = Server.MapPath("~/Content/Assets/Media");
            string docFolder = Server.MapPath("~/Content/Assets/Documents");

            if (!Directory.Exists(mediaFolder))
                Directory.CreateDirectory(mediaFolder);
            if (!Directory.Exists(docFolder))
                Directory.CreateDirectory(docFolder);

            // Save Photo
            if (PhotoFile != null && PhotoFile.ContentLength > 0)
            {
                string photoFileName = Path.GetFileName(PhotoFile.FileName);
                string photoPath = Path.Combine(mediaFolder, photoFileName);
                PhotoFile.SaveAs(photoPath);
                user.Photo = photoFileName;
            }

            // Save Document
            if (DocumentFile != null && DocumentFile.ContentLength > 0)
            {
                string docFileName = Path.GetFileName(DocumentFile.FileName);
                string docPath = Path.Combine(docFolder, docFileName);
                DocumentFile.SaveAs(docPath);
                user.Document = docFileName;
                user.DocumentPDF = docFileName; // for DB
            }

            if (actionType == "SaveAll")
            {
                string photoCode = bal.GeneratePhotoCode();
                user.PhotoCode = photoCode;
                user.ProfilePhotoCode = photoCode;

                // ✅ Step 1: Update main user table to fill nulls
                bool userUpdated = await BALUser.Instance.UpdateUserBasicDetailsPPAsync(user);

                // ✅ Step 2: Insert remaining details in respective tables
                bool personalInserted = await BALUser.Instance.InsertPersonalDetailsPPAsync(user);
                bool familyInserted = await BALUser.Instance.InsertFamilyPPAsync(user);
                bool astrologyInserted = await BALUser.Instance.InsertAstrologyPPAsync(user);
                bool educationInserted = await BALUser.Instance.InsertEducationPPAsync(user);
                bool partnerPrefInserted = await BALUser.Instance.InsertPartnerPreferencePPAsync(user);
                bool photoInserted = await BALUser.Instance.InsertPhotoPPAsync(user);
                bool documentInserted = await BALUser.Instance.InsertDocumentPPAsync(user);
                bool profileVerificationInserted = await BALUser.Instance.InsertProfileVerificationPPAsync(user);
                bool profileVerificationLogInserted = await BALUser.Instance.InsertProfileVerificationLogPPAsync(user);
                bool photoVerificationLogInserted = await BALUser.Instance.InsertPhotoVerificationLogPPAsync(user);
                bool documentVerificationLogInserted = await BALUser.Instance.InsertDocumentVerificationLogPPAsync(user);

                // ✅ Step 3: Check all updates/inserts
                if (personalInserted && familyInserted && astrologyInserted &&
                    educationInserted && partnerPrefInserted && photoInserted && documentInserted &&
                    profileVerificationInserted && profileVerificationLogInserted &&
                    photoVerificationLogInserted && documentVerificationLogInserted)
                {
                    // Send registration complete email
                    var emailHelper = new BALUser();
                    emailHelper.SendRegistrationCompleteEmail(user.Email, user.FullName);

                    Session.Clear();
                    TempData["Success"] = "Profile completed successfully!";
                    return RedirectToAction("Login"); // Or Login
                }
                else
                {
                    TempData["Error"] = "Error while saving data. Please try again.";
                    return View(user);
                }
            }

            return View(user);
        }

        [HttpPost]
        public ActionResult Register(User model)
        {
            if (ModelState.IsValid)
            {
                model.OTPCode = new Random().Next(100000, 999999).ToString();

                // Store OTP generation time
                Session["OTPCreationTime"] = DateTime.Now;

                // Store user temporarily
                Session["TempUser"] = model;

                try
                {
                    // Send Email - this method returns void
                    BALUser.Instance.SendEmail(model.Email, model.FullName, model.OTPCode);

                    TempData["Email"] = model.Email;
                    TempData["VerificationSent"] = true;
                    TempData.Keep("VerificationSent");
                    return RedirectToAction("OTP");
                }
                catch (Exception ex)
                {
                    // Log the error
                    ModelState.AddModelError("", "Failed to send verification email. Please try again.");
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> VerifyOTP(string enteredOtp)
        {
            var user = Session["TempUser"] as User;
            var otpTime = Session["OTPCreationTime"] as DateTime?;

            if (user == null || otpTime == null)
                return Json(new { success = false, message = "Your session has expired. Please register again." });

            // ✅ OTP expiry check (2 minutes)
            if (DateTime.Now > otpTime.Value.AddMinutes(2))
                return Json(new { success = false, message = "OTP has expired. Please click 'Resend Code' to get a new one." });

            // ✅ Invalid OTP check
            if (user.OTPCode != enteredOtp)
                return Json(new { success = false, message = "Invalid OTP. Please check the code and try again." });

            try
            {
                // ✅ Step 1: Generate UserCode (only once)
                user.UserCode = await BALUser.Instance.GenerateUserCodeAsync();

                // ✅ Step 2: Insert user basic details
                bool userInserted = await BALUser.Instance.InsertUserPPAsync(user);

                if (!userInserted)
                    return Json(new { success = false, message = "An error occurred while creating your account. Please try again." });

                // ✅ Step 3: Save to session
                Session["UserCode"] = user.UserCode;
                Session["UserModel"] = user;

                // ✅ Step 4: Remove temporary session data
                Session.Remove("TempUser");
                Session.Remove("OTPCreationTime");

                // ✅ Step 5: Send account creation email
                try
                {
                    var emailHelper = new BALUser();

                    emailHelper.SendAccountDetailsEmail(user.Email, user.FullName, user.UserCode, user.Password);
                    System.Diagnostics.Debug.WriteLine("✅ Account creation email sent successfully.");
                }
                catch (Exception emailEx)
                {
                    System.Diagnostics.Debug.WriteLine("❌ Error sending email: " + emailEx.Message);
                }

                // ✅ Step 6: Success response
                return Json(new
                {
                    success = true,
                    message = "Verification successful! Your account has been created.",
                    showOptions = true,
                    completeProfileUrl = Url.Action("PersonalDetail", "User"),
                    loginUrl = Url.Action("Login", "User")
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return Json(new { success = false, message = "A server error occurred. Please contact support." });
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult ResendOTP()
        {
            try
            {
                var user = Session["TempUser"] as User;
                var otpTime = Session["OTPCreationTime"] as DateTime?;

                if (user == null)
                {
                    return Json(new { success = false, message = "Your session has expired. Please register again." });
                }

                // ❗ MAHATVACHE: Hya code madhe badal kelela nahi.
                // Ha 30-second cha timer 'cooldown' sathi ahe, mhanje user satat button dabu shakat nahi.
                // He spam roknyasathi ahe ani he 30 second thevnech yogya ahe.
                if (otpTime != null && DateTime.Now < otpTime.Value.AddSeconds(30))
                {
                    var timeRemaining = (otpTime.Value.AddSeconds(30) - DateTime.Now).TotalSeconds;
                    return Json(new { success = false, message = $"Please wait {Math.Ceiling(timeRemaining)} more seconds before resending." });
                }

                string newOtp = new Random().Next(100000, 999999).ToString();
                user.OTPCode = newOtp;

                // Navin OTP ani navin vel session madhe update kara
                Session["TempUser"] = user;
                Session["OTPCreationTime"] = DateTime.Now;

                // Navin OTP email dware pathva
                BALUser.Instance.SendOTPAgain(user.Email, user.FullName, newOtp);

                return Json(new { success = true, message = "A new OTP has been sent to your email!" });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "An unexpected error occurred while resending the OTP." });
            }
        }
        //get photo code 
        public JsonResult GetNextPhotoCode()
        {
            BALUser bal = new BALUser();
            string photoCode = bal.GeneratePhotoCode();
            return Json(photoCode, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public async Task<JsonResult> IsEmailAvailable(string email)
        {
            bool exists = await BALUser.Instance.CheckEmailExistsAsync(email);
            return Json(new { isTaken = exists });
        }
        public void SendRegistrationSuccessEmail(string toEmail, string userName, string userCode, string password)
        {
            string fromEmail = "anshvivah8@gmail.com";  // Your Gmail address
            string appPassword = "tujc xvjm qjth tshd"; // Gmail App Password

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail, "AnshVivah Matrimonial");
            mail.To.Add(toEmail);
            mail.Subject = "Registration Successful - Your Login Details for AnshVivah";

            // ✅ UserCode आणि Password सह बॉडी अपडेट केली आहे
            mail.Body = $@"
<html>
<body style='font-family: Arial, sans-serif; color: #333;'>
    <h2 style='color:#be185d;'>Welcome, {userName}!</h2>
    <p>Thank you for registering with <strong>AnshVivah Matrimonial</strong>.</p>
    <p>Your registration has been successfully completed. You can now log in using the credentials below:</p>
    
    <div style='background-color: #fce7f3; border-left: 5px solid #be185d; padding: 15px; margin: 20px 0;'>
        <p><strong>User Code:</strong> {userCode}</p>
        <p><strong>Password:</strong> {password}</p>
    </div>

    <p>We recommend you keep these details secure and change your password after your first login.</p>
    <br />
    <p>Best regards,<br/><strong>The AnshVivah Team</strong></p>
</body>
</html>";

            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
            smtp.EnableSsl = true;

            try
            {
                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                // You can log the exception or ignore
                System.Diagnostics.Debug.WriteLine("Email error: " + ex.Message);
            }
        }


        ///<summary>
        /// for sending the interest common method with mail functionality
        /// </summary>
        /// 
        [HttpPost]
        public async Task<JsonResult> SendInterestSD(InterestData data)
        {
            try
            {
                // --- Server-Side Validation ---
                if (data == null || string.IsNullOrEmpty(data.ReceiverCode) || string.IsNullOrEmpty(data.ReceiverEmail))
                {
                    return Json(new { success = false, message = "Invalid data received. Receiver information is missing." });
                }

                // --- Database Logic (Placeholder) ---
                // It's good practice to save the interest to the database *before* sending the email.
                // 1. Check if the sender has interests left.
                // 2. Create and save the new interest record.
                //    var newInterest = new GSTtblInterest { SenderCode = data.SenderCode, ReceiverCode = data.ReceiverCode, Date = DateTime.Now };
                //    db.GSTtblInterest.Add(newInterest);
                //    db.SaveChanges();
                User u = new User
                {
                    SenderCode = data.SenderCode,
                    ReceiverCode = data.ReceiverCode
                };
                bool isInterestSent = await objbal.SendIntrest(u);
                if (isInterestSent)
                {
                    string subject = $"Someone is interested in your ANSH Vivah profile!";
                    string body = $@"
                <html>
                <body style=""font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4;"">
                    <table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">
                        <tr>
                            <td align=""center"" style=""padding: 20px 0;"">
                                <table width=""600"" border=""0"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #ffffff; border-radius: 8px; box-shadow: 0 4px 8px rgba(0,0,0,0.1);"">
                                    <!-- Header -->
                                    <tr>
                                        <td align=""center"" style=""padding: 20px; background-color: #8A2BE2; color: #ffffff; border-top-left-radius: 8px; border-top-right-radius: 8px;"">
                                            <h1 style=""margin: 0;"">ANSH Vivah</h1>
                                        </td>
                                    </tr>
                                    <!-- Content -->
                                    <tr>
                                        <td style=""padding: 40px 30px;"">
                                            <h2 style=""color: #333333;"">You've Received a New Interest!</h2>
                                            <p style=""color: #555555; line-height: 1.6;"">Dear {data.ReceiverName},</p>
                                            <p style=""color: #555555; line-height: 1.6;"">Great news! <strong>SomeOne</strong> has shown interest in your profile.</p>
                                            
                                            <p style=""color: #555555; line-height: 1.6;"">Log in to see if it's a match and connect with them today!</p>
                                        </td>
                                    </tr>
                                    <!-- Footer -->
                                    <tr>
                                        <td align=""center"" style=""padding: 20px; font-size: 12px; color: #999999; background-color: #f4f4f4; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px;"">
                                            <p>Best regards,<br/>The ANSH Vivah Team</p>
                                            <p>&copy; {DateTime.Now.Year} ANSH Vivah. All rights reserved.</p>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </body>
                </html>";

                    // Use your custom email sending method with the receiver's email.
                    sendEmail.Emailas(data.ReceiverEmail, body, subject);

                    // If everything is successful, return a success response.
                    return Json(new { success = true });
                }


                // --- Email Logic ---

            }
            catch (Exception ex)
            {
                // --- Error Handling ---
                // Log the exception for debugging purposes.
                // For example: Log.Error("Error in SendInterest action", ex);

                // Return a generic error message to the user.
                return Json(new { success = false, message = "An unexpected error occurred while sending the interest." });
            }
            return Json(new { success = false });
        }

        /// <summary>
        ///  form this Rupesh Search Methods are thier 
        ///  
        private readonly BALUser _bal = new BALUser();
        public async Task<ActionResult> Search()
        {
            string userCode = ""; // Example User
            try
            {
                userCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action
            }



            await FillLookups();
            ViewBag.Users = new List<User>();
            ViewBag.SearchType = "Basic";

            // Get permissions and sent interests for the logged-in user
            ViewBag.Permissions = await _bal.GetUserPermissionsAsync(userCode);
            ViewBag.InterestSentList = await _bal.GetSentInterestCodesAsync(userCode);

            return View(new User());
        }


        //--------------this below is for seach get method --------------------//
        [HttpPost]
        public async Task<ActionResult> Search(User m, int page = 1)
        {
            string searchType = m.SearchType ?? "Basic";

            string userCode = ""; // Example User
            try
            {
                userCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action
            }
            Session["UserCode"] = userCode;
            m.UserCode = userCode;

            // Get user's permissions first
            var permissions = await _bal.GetUserPermissionsAsync(userCode);
            ViewBag.Permissions = permissions;

            List<User> users;
            int total;

            if (searchType == "ById" && !string.IsNullOrWhiteSpace(m.SearchCode))
            {
                var u = await _bal.GetProfileAsync(m.SearchCode);
                users = u == null ? new List<User>() : new List<User> { u };
            }
            else
            {
                string flag = searchType == "Advanced" ? "GetAdvancedSearchRS" : "GetBasicSearchRS";
                (users, total) = await _bal.SearchAsync(flag, m);
            }

            // Apply Profile Card limit from the user's plan
            // A limit of 0 means unlimited cards
            if (permissions.ProfileCardLimit > 0)
            {
                ViewBag.Users = users.Take(permissions.ProfileCardLimit).ToList();
            }
            else
            {
                ViewBag.Users = users;
            }

            await FillLookups();
            ViewBag.SearchType = searchType;
            ViewBag.InterestSentList = await _bal.GetSentInterestCodesAsync(userCode);

            return View(m);
        }

        ////--------------this is below Guest search action method  --------------------//


        [HttpGet]
        public async Task<ActionResult> GuestSearch()
        {
            // Dropdowns ke liye data fill karein
            ViewBag.Religions = await objbal.GetReligionListAsync(); // objbal ka istemal karein

            return View(new User()); // Khaali form ke saath view return karein
        }

        [HttpPost]
        public async Task<ActionResult> GuestSearch(User model)
        {
            // BAL se guest search method ko call karein
            var (users, total) = await objbal.GuestSearchAsync(model);

            ViewBag.Users = users;
            ViewBag.TotalCount = total;

            // Dropdowns ke liye data dobara fill karein, taaki refine search kaam kare
            ViewBag.Religions = await objbal.GetReligionListAsync(); // objbal ka istemal karein

            return View(model); // Model ko wapas view mein bhejein taaki search criteria bhare rahein
        }


        //}
        ////--------------this is below sendinterest button for search view profile cards! (Search Razor page Interest send button) --------------------//
        [HttpPost]
        public async Task<JsonResult> SendInterestRS(string receiverCode)
        {
            string senderCode = "";
            try
            {
                senderCode = Session["UserCode"]?.ToString();
            }
            catch
            {
                RedirectToAction("Index"); // Or your login action
            }

            if (string.IsNullOrEmpty(senderCode))
            {
                return Json(new { success = false, message = "User not logged in." });
            }

            // Check the user's plan limit before sending
            var permissions = await _bal.GetUserPermissionsAsync(senderCode);

            // A limit of 0 means unlimited interests
            if (permissions.InterestLimit > 0 && permissions.InterestSentCount >= permissions.InterestLimit)
            {
                return Json(new
                {
                    success = false,
                    limitReached = true,
                    message = "You have reached your interest limit. Please upgrade your plan to send more."
                });
            }

            bool result = await _bal.SendInterestAsync(senderCode, receiverCode);
            return Json(new
            {
                success = result,
                message = result ? "Interest sent successfully." : "Interest has already been sent."
            });
        }


        /// <summary>
        /// ///matches below
        /// </summary>
        /// <returns></returns>
        /// 
        //--------------------------------this below is matches razor page view method--------------------------------------------//
        // In UserController.cs

        // ACTION 1: Just returns the page layout. It's fast.
        public async Task<ActionResult> Matches()
        {
            ViewBag.ActiveMainSection = "Matches";
            string usercode = Session["UserCode"]?.ToString();

            if (string.IsNullOrEmpty(usercode))
            {
                // Agar user logged in nahi hai toh login page par redirect karein
                return RedirectToAction("Index");
            }

            ViewBag.ViewerUserCode = usercode;

            // --- 1. NYA LOGIC: Pehle Partner Preference Check Karein ---
            // Yahan hum BAL ka naya method (objbal) call kar rahe hain.
            bool hasPreferences = await objbal.CheckUserPreferencesAsync(usercode);

            // Yeh flag View (CSHTML) me use hoga popup dikhane ke liye.
            ViewBag.ProfileComplete = hasPreferences;

            if (hasPreferences)
            {
                // --- 2. PREFERENCES HAIN: Matches ko normally load karein ---

                var permissions = await _bal.GetUserPermissionsAsync(usercode); // Aap _bal use kar rahe the
                ViewBag.Permissions = permissions;

                User u = new User { UserCode = usercode };
                DataSet UserMatches = await _bal.GetMatchesRS(u); // Aap _bal use kar rahe the
                List<User> matches = new List<User>();

                if (UserMatches != null && UserMatches.Tables.Count > 0 && UserMatches.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = UserMatches.Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        matches.Add(new User
                        {
                            FullName = row["FullName"].ToString(),
                            UserCode = row["UserCode"].ToString(),
                            Photo = row["Photo"].ToString(),
                            Height = row["Height"].ToString(),
                            Age = row["Age"] != DBNull.Value ? Convert.ToInt32(row["Age"]) : 0,
                            CityName = row["CityName"].ToString(),
                            CountryName = row["CountryName"].ToString(),
                            Qualification = row["Qualification"].ToString(),
                            Diet = row["Diet"].ToString(),
                            Religion = row["Religion"].ToString(),
                            MotherTounge = row["MotherTongue"].ToString(),
                            IncomeRange = row["IncomeRange"].ToString(),
                            StatusId = row.Table.Columns.Contains("StatusId") && row["StatusId"] != DBNull.Value ? Convert.ToInt32(row["StatusId"]) : 0,
                            Startdatestr = row["DOB"].ToString()
                        });
                    }
                }

                if (permissions.ProfileCardLimit > 0)
                {
                    ViewBag.UserMatchesSD = matches.Take(permissions.ProfileCardLimit).ToList();
                }
                else
                {
                    ViewBag.UserMatchesSD = matches;
                }

                var interestList = await _bal.GetSentInterestCodesAsync(usercode); // Aap _bal use kar rahe the
                ViewBag.InterestSentList = interestList;
            }
            else
            {
                // --- 3. PREFERENCES NAHI HAIN: Empty lists bhejein ---
                // Isse JavaScript me error nahi aayega.
                ViewBag.UserMatchesSD = new List<User>();
                ViewBag.InterestSentList = new List<string>();
                ViewBag.Permissions = new User(); // Ek default empty permissions object
            }

            return View();
        }


        // ACTION 2: Fetches and returns ALL the data as JSON.
        public async Task<ActionResult> GetUserMatchesData()
        {
            try
            {
                string usercode = Session["UserCode"]?.ToString();
                if (string.IsNullOrEmpty(usercode))
                {
                    return RedirectToAction("Index"); // Or your login action
                }

                // --- Your original data fetching logic is moved here ---
                User u = new User { UserCode = usercode };
                DataSet UserMatches = await _bal.GetMatchesRS(u);
                List<User> matches = new List<User>();
                if (UserMatches != null && UserMatches.Tables.Count > 0 && UserMatches.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = UserMatches.Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        matches.Add(new User
                        {
                            FullName = row["FullName"].ToString(),
                            UserCode = row["UserCode"].ToString(),
                            Photo = row["Photo"].ToString(),
                            Height = row["Height"].ToString(),
                            Age = row["Age"] != DBNull.Value ? Convert.ToInt32(row["Age"]) : 0, // <-- CORRECTED LINE
                            CityName = row["CityName"].ToString(),
                            CountryName = row["CountryName"].ToString(),
                            Qualification = row["Qualification"].ToString(),
                            Diet = row["Diet"].ToString(),
                            Religion = row["Religion"].ToString(),
                            MotherTounge = row["MotherTongue"].ToString(),
                            IncomeRange = row["IncomeRange"].ToString(),
                            // Make sure to include all other properties you need from the other action
                            StatusId = row.Table.Columns.Contains("StatusId") && row["StatusId"] != DBNull.Value ? Convert.ToInt32(row["StatusId"]) : 0,
                            Startdatestr = row["DOB"].ToString() // You can keep this if needed elsewhere, but we won't use it for age
                        });
                    }
                }

                // Also get the interests list
                var interestList = await _bal.GetSentInterestCodesAsync(usercode);

                // Combine both into one object
                var responseData = new
                {
                    profiles = matches,
                    interestsSent = interestList
                };

                return new JsonResult
                {
                    Data = responseData,
                    MaxJsonLength = int.MaxValue, // We still set this high for safety
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                // Log the exception
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.InternalServerError, "An error occurred.");
            }
        }



        //public async Task<ActionResult> ViewProfile(string userCode)
        //{
        //    var profile = await _bal.GetUserFullProfileAsync(userCode);
        //    if (profile == null) return HttpNotFound();

        //    if (Request.IsAjaxRequest())
        //        return PartialView("_ProfileDetailsPartial", profile);

        //    return View("ProfileDetails", profile); // Full layout for direct link
        //}


        // Partial for AJAX


        //----------------------------this is below view profile in partial view code linked to the file name (_ProfileDetailsPartial)----------------------------------------//
        public async Task<ActionResult> ViewProfilePartial(string userCode)
        {
            string viewerUserCode = Session["UserCode"]?.ToString();
            if (viewerUserCode.IsNullOrWhiteSpace())
            {
                return RedirectToAction("Index"); // Or your login action
            }

            // Log the view event if the user is logged in
            if (!string.IsNullOrEmpty(viewerUserCode) && viewerUserCode != userCode)
            {
                await _bal.LogProfileViewAsync(viewerUserCode, userCode);
            }

            var profile = await _bal.GetUserFullProfileAsync(userCode);
            if (profile == null)
                return HttpNotFound();

            return PartialView("_ProfileDetailsPartial", profile);
        }


        [HttpPost]
        public async Task<ActionResult> ViewProfile(string userCode)
        {
            string viewerUserCode = Session["UserCode"]?.ToString();
            if (string.IsNullOrWhiteSpace(viewerUserCode))
            {
                // For an AJAX request, returning an unauthorized status is better than a redirect.
                return new HttpStatusCodeResult(401, "User not authenticated.");
            }

            // Log profile view if viewer is not same as profile owner
            if (viewerUserCode != userCode)
            {
                await _bal.LogProfileViewAsync(viewerUserCode, userCode);
            }

            var permissions = await _bal.GetUserPermissionsAsync(viewerUserCode);

            // --- NEW VALIDATION LOGIC FOR AJAX ---
            // Check if the user has reached their view limit.
            bool hasReachedLimit = (permissions.ViewProfileLimit == 0) ||
                                   (permissions.ViewProfileLimit > 0 && permissions.ProfileViewedCount >= permissions.ViewProfileLimit);

            if (hasReachedLimit)
            {
                // Render your "Upgrade" partial view into an HTML string.
                // Assuming your partial is named "GetUpgradePartial.cshtml" and doesn't need a specific model.
                string partialViewHtml = RenderRazorViewToString("_UpgradePlanPartial", null);

                // --- THIS IS THE FIX ---
                // Set the status code on the Response object directly.
                Response.StatusCode = 402; // Payment Required

                // Return the HTML content.
                return Content(partialViewHtml, "text/html");
            }
            else
            {
                // --- EXISTING SUCCESS LOGIC ---
                // Get user profile
                var profile = await _bal.GetUserFullProfileAsync(userCode);
                if (profile == null)
                    return HttpNotFound();

                // Get photos
                GSTLibrary.BALUser bal = new GSTLibrary.BALUser();
                DataSet ds = await bal.GetUserPhotoGZ(userCode);

                List<User> photos = new List<User>();
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        photos.Add(new User
                        {
                            PhotoFileName = row["PhotoFileName"].ToString(),
                            IsProfilePhoto = Convert.ToBoolean(row["IsProfilePhoto"]),
                            UploadedDate = Convert.ToDateTime(row["UploadedDate"]).ToString("dd MMM yyyy")
                        });
                    }
                }

                User u = profile;
                u.Photos = photos;

                ViewBag.InterestSentList = await _bal.GetSentInterestCodesAsync(viewerUserCode);

                // This returns the main profile view HTML (with a 200 OK status by default)
                return View(u);
            }
        }

        // --- HELPER METHOD TO ADD TO YOUR CONTROLLER ---
        // This method renders a partial view to an HTML string.
        [NonAction]
        public string RenderRazorViewToString(string viewName, object model)
        {
            ViewData.Model = model;
            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);
                var viewContext = new ViewContext(ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(ControllerContext, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
        }



        [HttpPost]
        public async Task<JsonResult> LogProfileView(string viewerUserCode, string viewedUserCode)
        {
            if (string.IsNullOrEmpty(viewerUserCode) || string.IsNullOrEmpty(viewedUserCode))
                return Json(new { success = false, message = "Invalid parameters" });

            bool success = await _bal.LogProfileViewAsync(viewerUserCode, viewedUserCode);

            return Json(new { success });
        }
        [HttpPost]
        public async Task<JsonResult> CheckProfileViewPermission()
        {
            string viewerUserCode = Session["UserCode"]?.ToString();
            if (string.IsNullOrEmpty(viewerUserCode))
            {
                // User not logged in, deny access.
                return Json(new { canView = false, reason = "login" });
            }

            var permissions = await _bal.GetUserPermissionsAsync(viewerUserCode);

            // -- THIS IS THE CORRECTED LOGIC --

            // 1. First, check if the plan's limit is explicitly zero.
            //    If so, they are not allowed to view any profiles.
            if (permissions.ViewProfileLimit == 0)
            {
                return Json(new
                {
                    canView = false,
                    reason = "limit",
                    message = "You have reached the limit of your current plan. Upgrade now to unlock unlimited connections."
                });
            }

            // 2. For plans with a limit > 0, check if the user has reached it.
            if (permissions.ProfileViewedCount >= permissions.ViewProfileLimit)
            {
                return Json(new
                {
                    canView = false,
                    reason = "limit",
                    message = "You have reached your profile view limit for this month. Please upgrade your plan to view more."
                });
            }

            // 3. If neither of the above is true, grant permission.
            return Json(new { canView = true });
        }


        [HttpGet]
        public ActionResult GetUpgradePartial()
        {
            // Make sure the name here EXACTLY matches your partial view file name.
            return PartialView("_UpgradePlanPartial");
        }

        //---------------------------------------------THIS IS PROFILE VIEW LOGIC FOR MATCHES RAZOR VIEW (WHEN I CLCIK ON VIEW BTN)- ------------------------------------------------------------//
        public async Task<JsonResult> GetFullProfileJson(string userCode)
        {
            if (string.IsNullOrEmpty(userCode))
            {
                // Return a bad request status if userCode is missing
                Response.StatusCode = 400;
                return Json(new { success = false, message = "UserCode is required." }, JsonRequestBehavior.AllowGet);
            }

            var profile = await _bal.GetUserFullProfileAsync(userCode);

            if (profile == null)
            {
                // Return a not found status if profile doesn't exist
                Response.StatusCode = 404;
                return Json(new { success = false, message = "Profile not found." }, JsonRequestBehavior.AllowGet);
            }

            // Return the full profile object as JSON
            return Json(profile, JsonRequestBehavior.AllowGet);
        }

        //--------------this is filllookup() in that all are viewbag bags there which i need to pass the list or data from controller to passed the view page --------------------//
        private async Task FillLookups()
        {
            ViewBag.Religions = await _bal.GetReligions();
            ViewBag.Casts = new List<User>(); // AJAX fill
            ViewBag.Status = await _bal.GetMaritalStatuses();
            ViewBag.Countries = await _bal.GetCountries();
            ViewBag.MotherTongues = await _bal.GetMotherTongues();
            ViewBag.Diets = await _bal.GetDiets();
            //ViewBag.Habits = await _bal.GetHabits();
            ViewBag.SkinColors = await _bal.GetSkinColors();
            ViewBag.BodyTypes = await _bal.GetBodyTypes();
            //ViewBag.SmokeHabits = await _bal.GetSmokeHabits();
            //ViewBag.DrinkHabits = await _bal.GetDrinkHabits();
            ViewBag.IncomeRanges = await _bal.GetIncomeRanges();
            ViewBag.Sectors = await _bal.GetSectors();
            ViewBag.Heights = await _bal.GetHeights();


        }




        public async Task<JsonResult> GetStates(int countryId) => Json(await _bal.GetStates(countryId), JsonRequestBehavior.AllowGet);
        public async Task<JsonResult> GetCities(int stateId)
        {
            // First, get the data from your BAL (this part is fine)
            var cities = await _bal.GetCities(stateId);

            // Now, return a new JsonResult with the size limit increased
            return new JsonResult
            {
                Data = cities,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = Int32.MaxValue // This is the fix
            };
        }
        public async Task<JsonResult> GetCasts(int religionId)
        {
            var casts = await _bal.GetCasts(religionId);

            // This creates a new JsonResult object and manually increases the size limit
            return new JsonResult
            {
                Data = casts,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = Int32.MaxValue // The crucial line that removes the limit
            };
        }


        ///<summary>
        /// this is for the change password gopal need this 23-8-25
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePassword(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            string userCode = "";
            try
            {
                userCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(CurrentPassword) ||
                string.IsNullOrWhiteSpace(NewPassword) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                return Json(new { success = false, message = "All fields are required." });
            }

            if (NewPassword == CurrentPassword)
            {
                return Json(new { success = false, message = "Enter a New Password different from the Current Password." });
            }

            if (NewPassword != ConfirmPassword)
            {
                return Json(new { success = false, message = "New Password and Confirm Password must be the same." });
            }

            try
            {
                var bal = new BALUser();
                var rowsAffected = await bal.ChangePasswordGZ(userCode, CurrentPassword, NewPassword);

                if (rowsAffected > 0)
                {
                    return Json(new { success = true, message = "Password updated successfully!" });
                }

                return Json(new { success = false, message = "The current password you entered is incorrect." });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "An unexpected error occurred. Please try again later." });
            }
        }




        ///<summary>
        /// from this  the view code 
        /// f</summary>
        /// 

        //[HttpGet]
        //public async Task<JsonResult> GetMaritalStatus()
        //{
        //    var Maritallist = await bal.GetMaritalStatusAsync();
        //    return Json(Maritallist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetProfileCreatedBy()
        //{
        //    var postedbylist = await bal.GetProfileCreatedByAsync();
        //    return Json(postedbylist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetMotherTongue()
        //{
        //    var MotherTonguelist = await bal.GetMotherTongueAsync();
        //    return Json(MotherTonguelist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetCountry()
        //{
        //    var Countrylist = await bal.GetCountryAsync();
        //    return Json(Countrylist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetState(int countryId)
        //{
        //    var Statelist = await bal.GetStateByCountryAsync(countryId);
        //    return Json(Statelist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetCity(int stateId)
        //{
        //    var Citylist = await bal.GetCityByStateAsync(stateId);
        //    return Json(Citylist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetBloodGroup()
        //{
        //    var BloodGrouplist = await bal.GetBloodGroupListAsync();
        //    return Json(BloodGrouplist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetBodyType()
        //{
        //    var BodyTypelist = await bal.GetBodyTypeListAsync();
        //    return Json(BodyTypelist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetSkinColor()
        //{
        //    var SkinColorlist = await bal.GetSkinColorListAsync();
        //    return Json(SkinColorlist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetHeight()
        //{
        //    var Heightlist = await bal.GetHeightListAsync();
        //    return Json(Heightlist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetHabit()
        //{
        //    var Habitlist = await bal.GetHabitListAsync();
        //    return Json(Habitlist, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public async Task<JsonResult> GetDiet()
        //{
        //    var Dietlist = await bal.GetDietListAsync();
        //    return Json(Dietlist, JsonRequestBehavior.AllowGet);
        //}

        //public async Task<ActionResult> EditProfile()
        //{
        //    string userCode = Session["UserCode"]?.ToString();
        //    userCode = "AUS121";

        //    if (string.IsNullOrEmpty(userCode)) return RedirectToAction("Login");

        //    BALUser bal = new BALUser();
        //    var model = await bal.GetUserByCodeAsync(userCode);
        //    return View(model);
        //}




        public async Task<ActionResult> EditProfile()
        {
            string userCode = "";
            try
            {
                userCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action
            }

          

            var bal = new BALUser();
            var model = await bal.GetUserByCodeAsyncPD(userCode);


            User u = new User
            {
                UserCode = userCode
            };
            DataSet Userdata = await objbal.GetDashboardInfoUserSD(u);
            User userProfile = null; // Initialize to null
            if (Userdata != null && Userdata.Tables.Count > 0 && Userdata.Tables[0].Rows.Count > 0)
            {
                DataRow userRow = Userdata.Tables[0].Rows[0]; // Assuming only one user row for the dashboard

                userProfile = new User
                {
                    // Assuming 'userRow' is a DataRow containing the results of your query
                    // And assuming this is part of creating an instance of a 'User' or 'UserProfile' class

                    UserId = Convert.ToInt32(userRow["UserId"]),
                    UserCode = userRow["UserCode"].ToString(),
                    FullName = userRow["FullName"].ToString(),
                    Email = userRow["Email"].ToString(),
                    ProfilePhoto = userRow["Photo"].ToString(), // 'Photo' is still selected via PH.Photo
                    ProfileStatusId = Convert.ToInt32(userRow["ProfileStatusId"]),
                    Bio = userRow["Bio"] != DBNull.Value ? userRow["Bio"].ToString() : null,
                    RegistrationDate = Convert.ToDateTime(userRow["RegistrationDate"]), // Matches SQL 'RegistrationDate'
                    PlanId = Convert.ToInt32(userRow["PlanId"]),
                    Gender = userRow["Gender"].ToString(),



                    DOB = Convert.ToDateTime(userRow["DOB"]),

                    WorkingAs = userRow["WorkingAs"].ToString(),

                    PlanName = userRow["PlanName"].ToString(),
                    Status = userRow["ProfileStatus"].ToString(),

                    CityName = userRow["CityName"].ToString(),
                    StateName = userRow["StateName"].ToString(),
                    CountryName = userRow["CountryName"].ToString(),

                };
               
            }
            ViewBag.UserProfile = userProfile;
           



            // Populate ViewBag with dropdown lists
            ViewBag.StatusList = new SelectList(await bal.GetMaritalStatusAsyncPD(), "Value", "Text", model.StatusId);
            ViewBag.PostedByList = new SelectList(await bal.GetProfileCreatedByAsyncPD(), "Value", "Text", model.PostedById);
            ViewBag.MotherTongueList = new SelectList(await bal.GetMotherTongueAsyncPD(), "Value", "Text", model.MotherToungeId);
            ViewBag.BloodGroupList = new SelectList(await bal.GetBloodGroupListAsyncPD(), "Value", "Text", model.BloodGroupId);
            ViewBag.BodyTypeList = new SelectList(await bal.GetBodyTypeListAsyncPD(), "Value", "Text", model.BodyTypeId);
            ViewBag.SkinColorList = new SelectList(await bal.GetSkinColorListAsyncPD(), "Value", "Text", model.SkinColorId);
            ViewBag.HeightList = new SelectList(await bal.GetHeightListAsyncPD(), "Value", "Text", model.HeightId);
            ViewBag.SmokingHabitList = new SelectList(await bal.GetHabitListAsyncPD(), "Value", "Text", model.SmokeId);
            ViewBag.DrinkingHabitList = new SelectList(await bal.GetHabitListPD(), "Value", "Text", model.DrinkID);
            ViewBag.DietList = new SelectList(await bal.GetDietListAsyncPD(), "Value", "Text", model.DietId);
            ViewBag.CountryList = new SelectList(await bal.GetCountryAsyncPD(), "Value", "Text", model.CountryId);
            ViewBag.StateList = new SelectList(await bal.GetStateByCountryAsyncPD(model.CountryId), "Value", "Text", model.StateId);
            ViewBag.CityList = new SelectList(await bal.GetCityByStateAsyncPD(model.StateId), "Value", "Text", model.CityId);

            return View(model);
        }
        //Save the updated information
        //Personal Details
        [HttpPost]
        public async Task<ActionResult> EditProfile(User model)
        {
            if (ModelState.IsValid)
            {
                BALUser userBal = new BALUser();
                await userBal.UpdateUserAsyncPD(model);


                TempData["Success"] = "Profile updated successfully.";
                TempData["RedirectUrl"] = Url.Action("FamilyLifestyles", new { userCode = model.UserCode });

                return RedirectToAction("EditProfile", new { userCode = model.UserCode });
            }

            return View(model);
        }


        //Family And Lifestyle
        [HttpGet]
        public async Task<ActionResult> FamilyLifestyles()
        {
            string UserCode = "";
            try
            {
                UserCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action
            }



            User u = new User
            {
                UserCode = UserCode
            };
            DataSet Userdata = await objbal.GetDashboardInfoUserSD(u);
            User userProfile = null; // Initialize to null
            if (Userdata != null && Userdata.Tables.Count > 0 && Userdata.Tables[0].Rows.Count > 0)
            {
                DataRow userRow = Userdata.Tables[0].Rows[0]; // Assuming only one user row for the dashboard

                userProfile = new User
                {
                    // Assuming 'userRow' is a DataRow containing the results of your query
                    // And assuming this is part of creating an instance of a 'User' or 'UserProfile' class

                    UserId = Convert.ToInt32(userRow["UserId"]),
                    UserCode = userRow["UserCode"].ToString(),
                    FullName = userRow["FullName"].ToString(),
                    Email = userRow["Email"].ToString(),
                    ProfilePhoto = userRow["Photo"].ToString(), // 'Photo' is still selected via PH.Photo
                    ProfileStatusId = Convert.ToInt32(userRow["ProfileStatusId"]),
                    Bio = userRow["Bio"] != DBNull.Value ? userRow["Bio"].ToString() : null,
                    RegistrationDate = Convert.ToDateTime(userRow["RegistrationDate"]), // Matches SQL 'RegistrationDate'
                    PlanId = Convert.ToInt32(userRow["PlanId"]),
                    Gender = userRow["Gender"].ToString(),



                    DOB = Convert.ToDateTime(userRow["DOB"]),

                    WorkingAs = userRow["WorkingAs"].ToString(),

                    PlanName = userRow["PlanName"].ToString(),
                    Status = userRow["ProfileStatus"].ToString(),

                    CityName = userRow["CityName"].ToString(),
                    StateName = userRow["StateName"].ToString(),
                    CountryName = userRow["CountryName"].ToString(),

                };

            }
            ViewBag.UserProfile = userProfile;


            BALUser bal = new BALUser();

            // Get user family details
            var model = await bal.GetFamilyLifestylePD(UserCode); // <- fix: assign to user

            // Get dropdowns
            ViewBag.FatherOccupationList = new SelectList(await bal.GetFatherOccupationPD(), "Value", "Text", model.FatherOccupationId);
            ViewBag.MotherOccupationList = new SelectList(await bal.GetMotherOccupationPD(), "Value", "Text", model.MotherOccupationId);
            ViewBag.CityList = new SelectList(await bal.GetCityByStateAsyncPD(model.StateId), "Value", "Text", model.CityId);

            return View(model); // <- fix: return the actual populated object
        }

        //[HttpPost]
        //public async Task<ActionResult> FamilyLifestyle(User model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        BALUser userBal = new BALUser();
        //        await userBal.UpdateFamilyLifestyle(model);
        //        TempData["Success"] = "Family updated successfully.";
        //        // Redirect to FamilyLifestyle page after successful update
        //        return RedirectToAction("ReligionAstrology", new { userCode = model.UserCode });
        //    }

        //    BALUser bal = new BALUser();
        //    ViewBag.FatherOccupationList = new SelectList(await bal.GetFatherOccupation(), "Value", "Text", model.FatherOccupationId);
        //    ViewBag.MotherOccupationList = new SelectList(await bal.GetMotherOccupation(), "Value", "Text", model.MotherOccupationId);
        //    return View(model);
        //}
        [HttpPost]
        public async Task<ActionResult> FamilyLifestyles(User model)
        {
            if (ModelState.IsValid)
            {
                BALUser userBal = new BALUser();
                await userBal.UpdateFamilyLifestylePD(model);

                // Instead of redirecting directly, return JSON response
                return Json(new { success = true, message = "Family updated successfully.", redirectUrl = Url.Action("ReligionAstrology", new { userCode = model.UserCode }) });
            }

            // If invalid, send error response
            return Json(new { success = false, message = "Validation failed. Please check the form." });
        }
        //For Religion and Astro
        //For Religion and Astro
        //For Religion and Astro
        [HttpGet]
        public async Task<ActionResult> ReligionAstrology(string userCode)
        {

            try
            {
                userCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action
            }

            User u = new User
            {
                UserCode = userCode
            };
            DataSet Userdata = await objbal.GetDashboardInfoUserSD(u);
            User userProfile = null; // Initialize to null
            if (Userdata != null && Userdata.Tables.Count > 0 && Userdata.Tables[0].Rows.Count > 0)
            {
                DataRow userRow = Userdata.Tables[0].Rows[0]; // Assuming only one user row for the dashboard

                userProfile = new User
                {
                    // Assuming 'userRow' is a DataRow containing the results of your query
                    // And assuming this is part of creating an instance of a 'User' or 'UserProfile' class

                    UserId = Convert.ToInt32(userRow["UserId"]),
                    UserCode = userRow["UserCode"].ToString(),
                    FullName = userRow["FullName"].ToString(),
                    Email = userRow["Email"].ToString(),
                    ProfilePhoto = userRow["Photo"].ToString(), // 'Photo' is still selected via PH.Photo
                    ProfileStatusId = Convert.ToInt32(userRow["ProfileStatusId"]),
                    Bio = userRow["Bio"] != DBNull.Value ? userRow["Bio"].ToString() : null,
                    RegistrationDate = Convert.ToDateTime(userRow["RegistrationDate"]), // Matches SQL 'RegistrationDate'
                    PlanId = Convert.ToInt32(userRow["PlanId"]),
                    Gender = userRow["Gender"].ToString(),



                    DOB = Convert.ToDateTime(userRow["DOB"]),

                    WorkingAs = userRow["WorkingAs"].ToString(),

                    PlanName = userRow["PlanName"].ToString(),
                    Status = userRow["ProfileStatus"].ToString(),

                    CityName = userRow["CityName"].ToString(),
                    StateName = userRow["StateName"].ToString(),
                    CountryName = userRow["CountryName"].ToString(),

                };

            }
            ViewBag.UserProfile = userProfile;



            BALUser bal = new BALUser();
            var model = await bal.GetReligionAstrologyPD(userCode);

            return View(model);
        }


        // write the jsonresult method whihc sends the partner prefece data of the current user 
        [HttpGet]
        public async Task<JsonResult> PresetPartnerPrefernce()
        {
           

            string userscode = Session["UserCode"].ToString();
            DataSet ds = await objbal.GetPartnerPrefrencePD(userscode);

            PartnerPreference preference = null;

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                preference = new PartnerPreference
                {
                    UserCode = row["UserCode"]?.ToString(),

                    MinAge = row["MinAge"] != DBNull.Value ? Convert.ToInt32(row["MinAge"]) : (int?)null,
                    MaxAge = row["MaxAge"] != DBNull.Value ? Convert.ToInt32(row["MaxAge"]) : (int?)null,

                    HeightFrom = row["HeightFrom"]?.ToString(),
                    HeightTo = row["HeightTo"]?.ToString(),

                    AnnualIncome_IDs = row["AnnualIncome_IDs"]?.ToString(),
                    AnnualIncome_Values = row["AnnualIncome_Values"]?.ToString(),

                    MaritalStatus_IDs = row["MaritalStatus_IDs"]?.ToString(),
                    MaritalStatus_Values = row["MaritalStatus_Values"]?.ToString(),

                    Religion_IDs = row["Religion_IDs"]?.ToString(),
                    Religion_Values = row["Religion_Values"]?.ToString(),

                    Caste_IDs = row["Caste_IDs"]?.ToString(),
                    Caste_Values = row["Caste_Values"]?.ToString(),

                    Diet_IDs = row["Diet_IDs"]?.ToString(),
                    Diet_Values = row["Diet_Values"]?.ToString(),

                    BodyType_IDs = row["BodyType_IDs"]?.ToString(),
                    BodyType_Values = row["BodyType_Values"]?.ToString(),

                    Qualification_IDs = row["Qualification_IDs"]?.ToString(),
                    Qualification_Values = row["Qualification_Values"]?.ToString(),

                    Sector_IDs = row["Sector_IDs"]?.ToString(),
                    Sector_Values = row["Sector_Values"]?.ToString(),

                    City_IDs = row["City_IDs"]?.ToString(),
                    City_Values = row["City_Values"]?.ToString(),

                    State_IDs = row["State_IDs"]?.ToString(),
                    State_Values = row["State_Values"]?.ToString(),

                    Country_IDs = row["Country_IDs"]?.ToString(),
                    Country_Values = row["Country_Values"]?.ToString(),
                };
            }

            return Json(preference, JsonRequestBehavior.AllowGet);
        }
        // ajax methods for the dropdown 
        // Controller method to return religions as JSON
        [HttpGet]
        public async Task<JsonResult> GetAllReligions()
        {
            try
            {
                // Fetch DataTable from your BAL method
                DataTable dt = await objbal.GetReligionPD();

                // Convert DataTable rows to a list of objects
                var religions = dt.AsEnumerable().Select(row => new
                {
                    id = row["ReligionId"].ToString(),
                    name = row["Religion"].ToString()
                }).ToList();

                // Return JSON result
                return Json(new { success = true, data = religions }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Handle errors
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> GetCastByReligion(int religionId)
        {
            try
            {
                // Fetch data from BAL method
                DataTable dt = await objbal.GetCastPD(religionId);

                // Convert DataTable to list
                var castList = dt.AsEnumerable().Select(row => new
                {
                    id = row["CastId"].ToString(),
                    name = row["CastName"].ToString()
                }).ToList();

                // Return JSON response
                return Json(new { success = true, data = castList });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<JsonResult> GetAllMaritalStatus()
        {
            try
            {
                // Fetch data from BAL
                DataTable dt = await objbal.GetMaritalStatusPD();

                // Convert DataTable to a list of anonymous objects
                var statusList = dt.AsEnumerable().Select(row => new
                {
                    id = row["StatusId"].ToString(),
                    name = row["Status"].ToString()
                }).ToList();

                // Return JSON result
                return Json(new { success = true, data = statusList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Handle errors gracefully
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        // ✅ 1. Get all countries
        [HttpGet]
        public async Task<JsonResult> GetAllCountries()
        {
            try
            {
                DataTable dt = await objbal.GetCountryPD();

                var countryList = dt.AsEnumerable().Select(row => new
                {
                    id = row["CountryId"].ToString(),
                    name = row["CountryName"].ToString()
                }).ToList();

                return Json(new { success = true, data = countryList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ✅ 2. Get states by country
        [HttpGet]
        public async Task<JsonResult> GetStatesByCountry(int countryId)
        {
            try
            {
                DataTable dt = await objbal.GetStateByCountryPD(countryId);

                var stateList = dt.AsEnumerable().Select(row => new
                {
                    id = row["StateId"].ToString(),
                    name = row["StateName"].ToString()
                }).ToList();

                return Json(new { success = true, data = stateList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ✅ 3. Get cities by state
        [HttpGet]
        public async Task<JsonResult> GetCitiesByState(int stateId)
        {
            try
            {
                DataTable dt = await objbal.GetCityByStatePD(stateId);

                var cityList = dt.AsEnumerable().Select(row => new
                {
                    id = row["CityId"].ToString(),
                    name = row["CityName"].ToString()
                }).ToList();

                return Json(new { success = true, data = cityList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetSectorsPD()
        {
            BALUser obj = new BALUser();
            DataTable dt = await obj.GetsectorPD();
            var list = dt.AsEnumerable()
                .Select(r => new
                {
                    Id = Convert.ToInt32(r["SectorId"]),
                    Name = r["Sector"].ToString()
                })
                .OrderBy(x => x.Id) // sorted by ID
                .ToList();

            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<JsonResult> GetHeightsPD()
        {
            BALUser obj = new BALUser();
            DataTable dt = await obj.GetHeightPD();
            var list = dt.AsEnumerable()
                .Select(r => new
                {
                    Id = Convert.ToInt32(r["HeightId"]),
                    Name = r["Height"].ToString()
                })
                .OrderBy(x => x.Id) // sorted by ID
                .ToList();

            return Json(list, JsonRequestBehavior.AllowGet);
        }


        // ✅ 1. Get Diet List
        [HttpGet]
        public async Task<JsonResult> GetAllDiets()
        {
            try
            {
                var diets = await objbal.GetDietListAsyncPD();
                var list = diets.Select(x => new { id = x.Value, name = x.Text }).ToList();
                return Json(new { success = true, data = list }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ✅ 2. Get BodyType List
        [HttpGet]
        public async Task<JsonResult> GetAllBodyTypes()
        {
            try
            {
                var bodyTypes = await objbal.GetBodyTypeListAsyncPD();
                var list = bodyTypes.Select(x => new { id = x.Value, name = x.Text }).ToList();
                return Json(new { success = true, data = list }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ✅ 3. Get Income Range List
        [HttpGet]
        public async Task<JsonResult> GetAllIncomeRanges()
        {
            try
            {
                var incomeRanges = await objbal.GetIncomeRangesAsyncPD();
                var list = incomeRanges.Select(x => new { id = x.IncomeRangeId, name = x.IncomeRange }).ToList();
                return Json(new { success = true, data = list }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ✅ 4. Get Courses List
        [HttpGet]
        public async Task<JsonResult> GetAllCourses()
        {
            try
            {
                var courses = await objbal.GetCoursesAsyncPD();
                var list = courses.Select(x => new { id = x.CourseId, name = x.CourseName }).ToList();
                return Json(new { success = true, data = list }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        //For Partner Preference
        [HttpGet]
        public async Task<ActionResult> PartnerPreference()
        {
            string UserCode = "";
            try
            {
                UserCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action
            }


            User u = new User
            {
                UserCode = UserCode
            };
            DataSet Userdata = await objbal.GetDashboardInfoUserSD(u);
            User userProfile = null; // Initialize to null
            if (Userdata != null && Userdata.Tables.Count > 0 && Userdata.Tables[0].Rows.Count > 0)
            {
                DataRow userRow = Userdata.Tables[0].Rows[0]; // Assuming only one user row for the dashboard

                userProfile = new User
                {
                    // Assuming 'userRow' is a DataRow containing the results of your query
                    // And assuming this is part of creating an instance of a 'User' or 'UserProfile' class

                    UserId = Convert.ToInt32(userRow["UserId"]),
                    UserCode = userRow["UserCode"].ToString(),
                    FullName = userRow["FullName"].ToString(),
                    Email = userRow["Email"].ToString(),
                    ProfilePhoto = userRow["Photo"].ToString(), // 'Photo' is still selected via PH.Photo
                    ProfileStatusId = Convert.ToInt32(userRow["ProfileStatusId"]),
                    Bio = userRow["Bio"] != DBNull.Value ? userRow["Bio"].ToString() : null,
                    RegistrationDate = Convert.ToDateTime(userRow["RegistrationDate"]), // Matches SQL 'RegistrationDate'
                    PlanId = Convert.ToInt32(userRow["PlanId"]),
                    Gender = userRow["Gender"].ToString(),



                    DOB = Convert.ToDateTime(userRow["DOB"]),

                    WorkingAs = userRow["WorkingAs"].ToString(),

                    PlanName = userRow["PlanName"].ToString(),
                    Status = userRow["ProfileStatus"].ToString(),

                    CityName = userRow["CityName"].ToString(),
                    StateName = userRow["StateName"].ToString(),
                    CountryName = userRow["CountryName"].ToString(),

                };

            }
            ViewBag.UserProfile = userProfile;

            return View();
        }

        [HttpPost]
        public async Task<JsonResult> UpdatePartnerPreferencePDD([System.Web.Http.FromBody] PartnerPreference preference)
        {
           

            try
            {
                bool isUpdated = await objbal.UpdatePartnerPreferencePD(preference);

                if (isUpdated)
                {
                    return Json(new { success = true, message = "Partner preference updated successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update partner preference." });
                }
            }
            catch (Exception ex)
            {
                // log error
                System.Diagnostics.Debug.WriteLine($"Error in UpdatePartnerPreference Controller: {ex.Message}");

                return Json(new { success = false, message = "An error occurred while updating partner preference." });
            }
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdatePartnerPreference(User model)
        {

            try
            {
                string UserCode = "";
                try
                {
                    UserCode = Session["UserCode"].ToString();
                }
                catch
                {
                    return RedirectToAction("Index"); // Or your login action
                }

                // Set user code from session if not provided
                if (string.IsNullOrEmpty(model.UserCode))
                {
                    model.UserCode = Session["UserCode"]?.ToString();
                }

                if (string.IsNullOrEmpty(model.UserCode))
                {
                    TempData["Error"] = "User not found. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                // Call BAL method
                BALUser bal = new BALUser();
                await bal.UpdatePartnerPreferenceAsyncPD(model);
                ViewBag.CountryList = new SelectList(await bal.GetCountryAsyncPD(), "Value", "Text", model.CountryId);
                ViewBag.StateList = new SelectList(await bal.GetStateByCountryAsyncPD(model.CountryId), "Value", "Text", model.StateId);
                ViewBag.CityList = new SelectList(await bal.GetCityByStateAsyncPD(model.StateId), "Value", "Text", model.CityId);


                TempData["Success"] = "Partner preferences updated successfully!";

                // Redirect to Partner Preference page
                return RedirectToAction("ContactCareer", "User", new { userCode = model.UserCode });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while updating preferences.";
                // Log exception if needed
                return RedirectToAction("PartnerPreference", "User", new { userCode = model.UserCode });
            }
        }

        public async Task<ActionResult> PartnerPreferenceTags()
        {
            string userCode = "";
            try
            {
                userCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action
            }
          
            BALUser bal = new BALUser();
            var ds = await bal.GetPartnerPreferenceTagsAsyncPD(userCode);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                var row = ds.Tables[0].Rows[0];
                ViewBag.Religions = row["Religion"].ToString().Split(',');
                ViewBag.Castes = row["CastName"].ToString().Split(',');
                ViewBag.Countries = row["CountryNames"].ToString().Split(',');
                ViewBag.States = row["StateNames"].ToString().Split(',');
                ViewBag.Cities = row["CityNames"].ToString().Split(',');
                ViewBag.Diets = row["Diet"].ToString().Split(',');
                ViewBag.BodyTypes = row["BodyType"].ToString().Split(',');
                ViewBag.SkinColors = row["SkinColorNames"].ToString().Split(',');
            }

            return View();
        }


        //Contact & Career
        [HttpGet]
        public async Task<ActionResult> ContactCareer()
        {
            

            string UserCode = "";
            try
            {
                UserCode = Session["UserCode"].ToString();
            }
            catch
            {
                return RedirectToAction("Index"); // Or your login action
            }


            User u = new User
            {
                UserCode = UserCode
            };
            DataSet Userdata = await objbal.GetDashboardInfoUserSD(u);
            User userProfile = null; // Initialize to null
            if (Userdata != null && Userdata.Tables.Count > 0 && Userdata.Tables[0].Rows.Count > 0)
            {
                DataRow userRow = Userdata.Tables[0].Rows[0]; // Assuming only one user row for the dashboard

                userProfile = new User
                {
                    // Assuming 'userRow' is a DataRow containing the results of your query
                    // And assuming this is part of creating an instance of a 'User' or 'UserProfile' class

                    UserId = Convert.ToInt32(userRow["UserId"]),
                    UserCode = userRow["UserCode"].ToString(),
                    FullName = userRow["FullName"].ToString(),
                    Email = userRow["Email"].ToString(),
                    ProfilePhoto = userRow["Photo"].ToString(), // 'Photo' is still selected via PH.Photo
                    ProfileStatusId = Convert.ToInt32(userRow["ProfileStatusId"]),
                    Bio = userRow["Bio"] != DBNull.Value ? userRow["Bio"].ToString() : null,
                    RegistrationDate = Convert.ToDateTime(userRow["RegistrationDate"]), // Matches SQL 'RegistrationDate'
                    PlanId = Convert.ToInt32(userRow["PlanId"]),
                    Gender = userRow["Gender"].ToString(),



                    DOB = Convert.ToDateTime(userRow["DOB"]),

                    WorkingAs = userRow["WorkingAs"].ToString(),

                    PlanName = userRow["PlanName"].ToString(),
                    Status = userRow["ProfileStatus"].ToString(),

                    CityName = userRow["CityName"].ToString(),
                    StateName = userRow["StateName"].ToString(),
                    CountryName = userRow["CountryName"].ToString(),

                };

            }
            ViewBag.UserProfile = userProfile;


            BALUser bal = new BALUser();
            User user = await bal.GetCareerAsyncPD(UserCode);

            // Dropdowns
            ViewBag.CourseList = new SelectList(await bal.GetCoursesAsyncPD(), "CourseId", "CourseName", user.CourseId);
            //ViewBag.StreamList = new SelectList(await bal.GetCourseStreamsAsync(), "StreamId", "StreamName", user.CourseStreamId);
            ViewBag.IncomeRangeList = new SelectList(await bal.GetIncomeRangesAsyncPD(), "IncomeRangeId", "IncomeRange", user.AnnualIncomeId);

            return View(user);
        }
      
        [HttpPost]
        public async Task<JsonResult> UpdateCareer(User model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    BALUser userBal = new BALUser();
                    await userBal.UpdateCareerAsyncPD(model);

                    return Json(new
                    {
                        success = true,
                        message = "Career details updated successfully.",
                        redirectUrl = Url.Action("EditProfile", new { userCode = model.UserCode })
                    });
                }
                catch (Exception ex)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Error updating career: " + ex.Message
                    });
                }
            }

            var errors = string.Join(", ", ModelState.Values
                                              .SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage));

            return Json(new
            {
                success = false,
                message = "Validation failed: " + errors
            });
        }





        // -----------till the Edit Profile Action Methods are there 


        [HttpGet]
        public async Task<JsonResult> GetUserPhotos(string userCode)
        {
            try
            {
                // Apne BAL method ko call karein
                // Assuming your BAL class is named 'UserBAL' inside the GSTLibrary namespace
                GSTLibrary.BALUser bal = new GSTLibrary.BALUser();
                DataSet ds = await bal.GetUserPhotoGZ(userCode);

                List<PhotoViewModel> photos = new List<PhotoViewModel>();

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    // DataSet se data ko List<PhotoViewModel> mein convert karein
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        photos.Add(new PhotoViewModel
                        {
                            PhotoFileName = row["PhotoFileName"].ToString(),
                            IsProfilePhoto = Convert.ToBoolean(row["IsProfilePhoto"]),
                            UploadedDate = Convert.ToDateTime(row["UploadedDate"]).ToString("dd MMM yyyy")
                        });
                    }
                }

                // List ko JSON format mein return karein
                return Json(new { success = true, data = photos }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Error handle karein
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }


}      

    





//public class PhotoViewModel
//{
//    public string PhotoFileName { get; set; }
//    public bool IsProfilePhoto { get; set; }
//    public string UploadedDate { get; set; }
//}


public class PaymentVerificationModel
{
    public string razorpay_payment_id { get; set; }
    public string razorpay_order_id { get; set; }
    public string razorpay_signature { get; set; }
    public int selectedPlanId { get; set; }
    public string userCode { get; set; }
    public string PaymentMethod { get; set; } // Add this property
}


public class InterestData
{
    public string SenderCode { get; set; }
    public string ReceiverCode { get; set; }

    public string ReceiverName { get; set; }
    public string ReceiverEmail { get; set; } // Add the new property
}








// For simple actions like Accept, Decline, Remove, Block
public class ActionData
{
    public string SenderCode { get; set; }
    public string ReceiverCode { get; set; }
}

// For the report action, which includes a reason
public class ReportData
{
    public string ReporterCode { get; set; }
    public string ReportedCode { get; set; }
    public string Reason { get; set; }
}
// for view profiles 
public class ProfileViewModel
{
    public GSTLibrary.User User { get; set; }
    public List<PhotoViewModel> Photos { get; set; }
}

public class PhotoViewModel
{
    public string PhotoFileName { get; set; }
    public bool IsProfilePhoto { get; set; }
    public string UploadedDate { get; set; }
}
public class StartChatModel
{
    public string receiverCode { get; set; }
}


// for profile completeness counts and percentagge 
public class ProfileCompletenessViewModel
{
    public int TotalFields { get; set; }
    public int FilledFields { get; set; }
    public decimal Percentage { get; set; }
}

