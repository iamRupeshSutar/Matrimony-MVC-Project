using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSTLibrary
{
    public class User
    {

        // GSTtblPersonalDetalis
        public int PersonalId { get; set; }
        public string UserCode { get; set; }
        public int MaritalStatusId { get; set; }
        public int MotherToungeId { get; set; }
        public int BodyTypeId { get; set; }
        public int SkinColorId { get; set; }
        public int SmokeId { get; set; }
        public int DrinkID { get; set; }
        public int DietId { get; set; }
        public int BloodGroupId { get; set; }
        public string Disability { get; set; }
        public string Disease { get; set; }
        public int HeightId { get; set; }

        // GSTtblAstro
        public int AstroId { get; set; }
        public int ReligionId { get; set; }
        public int CommunityId { get; set; }
        public int MangikId { get; set; }
        public int GotraId { get; set; }
        public int CityOfBirthId { get; set; }
        public TimeSpan TimeOfBirth { get; set; }

        // GSTtblBlock
        public int BlockId { get; set; }
        public string SenderCode { get; set; }
        public string ReceiverCode { get; set; }
        public DateTime RegisterDate { get; set; }
        public int StatusId { get; set; }

        // GSTtblBloodGroup
        public string BloodGroup { get; set; }

        // GSTtblBodyType
        public string BodyType { get; set; }

        // GSTtblCast
        public int CastId { get; set; }
        public string CastName { get; set; }

        // GSTtblChat
        public int ChatId { get; set; }
        public string Message { get; set; }
        public int IsSeen { get; set; }
        public DateTime Date { get; set; }

        // GSTtblCity
        public int CityId { get; set; }
        public string CityName { get; set; }
        public int StateId { get; set; }

        // GSTtblComplaint
        public int ComplaintId { get; set; }
        public string ComplaintCode { get; set; }
        public string Subject { get; set; }
        public string Complaint { get; set; }
        public string EmpCode { get; set; }

        // GSTtblContry
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string PhoneCode { get; set; }

        // GSTtblCourse
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int QualificationId { get; set; }

        // GSTtblDiet
        public string Diet { get; set; }

        // GSTtblDocument
        public int DocumnetId { get; set; }
        public int DocumentTypeId { get; set; }
        public string DocumentPDF { get; set; }
        public string Reason { get; set; }

        // GSTtblDocumnetType
        public string DocumentType { get; set; }

        // GSTtblEducation
        public int EducationId { get; set; }
        public string CollegeName { get; set; }
        public int WorkingSectorId { get; set; }
        public string WorkingAs { get; set; }
        public string CompanyName { get; set; }
        public int AnnualIncomeId { get; set; }

        // GSTtblEmployee
        public int EmpId { get; set; }
        public int EmpRoleId { get; set; }
        public string EmpFullName { get; set; }
        public string EmpEmail { get; set; }
        public string EmpAddress { get; set; }
        public string EmpMobileNumber { get; set; }
        public string EmpAlternateMobileNumber { get; set; }
        public string Gender { get; set; }
        public DateTime DOB { get; set; }
        public string EmpPassword { get; set; }
        public DateTime EmpRegistraterDate { get; set; }
        public string ProfilePhoto { get; set; }

        // GSTtblEmpRole
        public string EmpRole { get; set; }

        // GSTtblFamily
        public int FamilyId { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public int BrotherCount { get; set; }
        public int SisterCount { get; set; }
        public int MarriedCount { get; set; }
        public string MotherOccupation { get; set; }
        public string FatherOccupation { get; set; }

        // GSTtblFeature
        public int FeatureId { get; set; }
        public string Feature { get; set; }
        public int PlanId { get; set; }

        // GSTtblFeedback
        public int FeedbackId { get; set; }
        public int Rating { get; set; }
        public string Feedback { get; set; }

        // GSTtblGotra
        public string Gotra { get; set; }

        // GSTtblHabbit
        public int HabbitId { get; set; }
        public string Habbit { get; set; }

        // GSTtblHeight
        public string Height { get; set; }

        // GSTtblIncome
        public int IncomeRangeId { get; set; }
        public string IncomeRange { get; set; }

        // GSTtblInterest
        public int InterestId { get; set; }
        public int IsAccept { get; set; }

        // GSTtblmothertounge
        public string MotherTounge { get; set; }

        // GSTtblPartener
        public int PrartnerPrefId { get; set; }
        public string SectorId { get; set; }
        public int MinHeightId { get; set; }
        public int MaxHeightId { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }

        // GSTtblPhoto
        public int PhotoId { get; set; }
        public string Photo { get; set; }

        // GSTtblPlan
        public string PlanName { get; set; }
        public string Duration { get; set; }
        public string Amount { get; set; }

        // GSTtblPostedby
        public int PostedById { get; set; }
        public string PostedBy { get; set; }

        // GSTtblProfileVerification
        public int VerificationId { get; set; }

        // GSTtblQualification
        public string Qualification { get; set; }

        // GSTtblReligion
        public string Religion { get; set; }

        // GSTtblReport
        public int ReportId { get; set; }
        public string ReporterCode { get; set; }
        public string ReportedCode { get; set; }

        // GSTtblSector
        public string Sector { get; set; }

        // GSTtblSkin
        public string SkinColor { get; set; }

        // GSTtblState
        public string StateName { get; set; }

        // GSTtblStatus
        public string Status { get; set; }

        // GSTtblSuccessStory
        public int StoryId { get; set; }
        public int MediaType { get; set; }
        public string Description { get; set; }
        public string Media { get; set; }
        public DateTime WeddingDate { get; set; }
        public string GroomName { get; set; }
        public string BrideName { get; set; }

        // GSTtblTransaction
        public int TransactionCode { get; set; }
        public string TransactionId { get; set; }

        // GSTtblUser
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string MobileNumber { get; set; }
        public string AltMobileNumber { get; set; }
        public string CorrespondAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string ProfilePhotoCode { get; set; }
        public int ProfileStatusId { get; set; }
        public string Bio { get; set; }

        // GSTtblUserLog
        public int UserlogId { get; set; }
        public string ViewerUserCode { get; set; }
        public string ViewedUserCode { get; set; }
        public DateTime TimeStamp { get; set; }
        public int IsNotified { get; set; }

        // fordatesfilter
        public DateTime Startdate { get; set; }
        public DateTime Enddate { get; set; }
        public string Startdatestr { get; set; }
        public string Enddatestr { get; set; }



        // --- COPY CONSTRUCTOR ---
        public User()
        {

        }
        public User(User anshuser)
        {
            // GSTtblPersonalDetalis
            PersonalId = anshuser.PersonalId;
            UserCode = anshuser.UserCode;
            MaritalStatusId = anshuser.MaritalStatusId;
            MotherToungeId = anshuser.MotherToungeId;
            BodyTypeId = anshuser.BodyTypeId;
            SkinColorId = anshuser.SkinColorId;
            SmokeId = anshuser.SmokeId;
            DrinkID = anshuser.DrinkID;
            DietId = anshuser.DietId;
            BloodGroupId = anshuser.BloodGroupId;
            Disability = anshuser.Disability;
            Disease = anshuser.Disease;
            HeightId = anshuser.HeightId;

            // GSTtblAstro
            AstroId = anshuser.AstroId;
            ReligionId = anshuser.ReligionId;
            CommunityId = anshuser.CommunityId;
            MangikId = anshuser.MangikId;
            GotraId = anshuser.GotraId;
            CityOfBirthId = anshuser.CityOfBirthId;
            TimeOfBirth = anshuser.TimeOfBirth;

            // GSTtblBlock
            BlockId = anshuser.BlockId;
            SenderCode = anshuser.SenderCode;
            ReceiverCode = anshuser.ReceiverCode;
            RegisterDate = anshuser.RegisterDate;
            StatusId = anshuser.StatusId;

            // GSTtblBloodGroup
            BloodGroup = anshuser.BloodGroup;

            // GSTtblBodyType
            BodyType = anshuser.BodyType;

            // GSTtblCast
            CastId = anshuser.CastId;
            CastName = anshuser.CastName;

            // GSTtblChat
            ChatId = anshuser.ChatId;
            Message = anshuser.Message;
            IsSeen = anshuser.IsSeen;
            Date = anshuser.Date;

            // GSTtblCity
            CityId = anshuser.CityId;
            CityName = anshuser.CityName;
            StateId = anshuser.StateId;

            // GSTtblComplaint
            ComplaintId = anshuser.ComplaintId;
            ComplaintCode = anshuser.ComplaintCode;
            Subject = anshuser.Subject;
            Complaint = anshuser.Complaint;
            EmpCode = anshuser.EmpCode;

            // GSTtblContry
            CountryId = anshuser.CountryId;
            CountryName = anshuser.CountryName;
            CountryCode = anshuser.CountryCode;
            PhoneCode = anshuser.PhoneCode;

            // GSTtblCourse
            CourseId = anshuser.CourseId;
            CourseName = anshuser.CourseName;
            QualificationId = anshuser.QualificationId;

            // GSTtblDiet
            Diet = anshuser.Diet;

            // GSTtblDocument
            DocumnetId = anshuser.DocumnetId;
            DocumentTypeId = anshuser.DocumentTypeId;
            DocumentPDF = anshuser.DocumentPDF;
            Reason = anshuser.Reason;

            // GSTtblDocumnetType
            DocumentType = anshuser.DocumentType;

            // GSTtblEducation
            EducationId = anshuser.EducationId;
            CollegeName = anshuser.CollegeName;
            WorkingSectorId = anshuser.WorkingSectorId;
            WorkingAs = anshuser.WorkingAs;
            CompanyName = anshuser.CompanyName;
            AnnualIncomeId = anshuser.AnnualIncomeId;

            // GSTtblEmployee
            EmpId = anshuser.EmpId;
            EmpRoleId = anshuser.EmpRoleId;
            EmpFullName = anshuser.EmpFullName;
            EmpEmail = anshuser.EmpEmail;
            EmpAddress = anshuser.EmpAddress;
            EmpMobileNumber = anshuser.EmpMobileNumber;
            EmpAlternateMobileNumber = anshuser.EmpAlternateMobileNumber;
            Gender = anshuser.Gender;
            DOB = anshuser.DOB;
            EmpPassword = anshuser.EmpPassword;
            EmpRegistraterDate = anshuser.EmpRegistraterDate;
            ProfilePhoto = anshuser.ProfilePhoto;

            // GSTtblEmpRole
            EmpRole = anshuser.EmpRole;

            // GSTtblFamily
            FamilyId = anshuser.FamilyId;
            FatherName = anshuser.FatherName;
            MotherName = anshuser.MotherName;
            BrotherCount = anshuser.BrotherCount;
            SisterCount = anshuser.SisterCount;
            MarriedCount = anshuser.MarriedCount;
            MotherOccupation = anshuser.MotherOccupation;
            FatherOccupation = anshuser.FatherOccupation;

            // GSTtblFeature
            FeatureId = anshuser.FeatureId;
            Feature = anshuser.Feature;
            PlanId = anshuser.PlanId;

            // GSTtblFeedback
            FeedbackId = anshuser.FeedbackId;
            Rating = anshuser.Rating;
            Feedback = anshuser.Feedback;

            // GSTtblGotra
            Gotra = anshuser.Gotra;

            // GSTtblHabbit
            HabbitId = anshuser.HabbitId;
            Habbit = anshuser.Habbit;

            // GSTtblHeight
            Height = anshuser.Height;

            // GSTtblIncome
            IncomeRangeId = anshuser.IncomeRangeId;
            IncomeRange = anshuser.IncomeRange;

            // GSTtblInterest
            InterestId = anshuser.InterestId;
            IsAccept = anshuser.IsAccept;

            // GSTtblmothertounge
            MotherTounge = anshuser.MotherTounge;

            // GSTtblPartener
            PrartnerPrefId = anshuser.PrartnerPrefId;
            SectorId = anshuser.SectorId;
            MinHeightId = anshuser.MinHeightId;
            MaxHeightId = anshuser.MaxHeightId;
            MinAge = anshuser.MinAge;
            MaxAge = anshuser.MaxAge;

            // GSTtblPhoto
            PhotoId = anshuser.PhotoId;
            Photo = anshuser.Photo;

            // GSTtblPlan
            PlanName = anshuser.PlanName;
            Duration = anshuser.Duration;
            Amount = anshuser.Amount;

            // GSTtblPostedby
            PostedById = anshuser.PostedById;
            PostedBy = anshuser.PostedBy;

            // GSTtblProfileVerification
            VerificationId = anshuser.VerificationId;

            // GSTtblQualification
            Qualification = anshuser.Qualification;

            // GSTtblReligion
            Religion = anshuser.Religion;

            // GSTtblReport
            ReportId = anshuser.ReportId;
            ReporterCode = anshuser.ReporterCode;
            ReportedCode = anshuser.ReportedCode;

            // GSTtblSector
            Sector = anshuser.Sector;

            // GSTtblSkin
            SkinColor = anshuser.SkinColor;

            // GSTtblState
            StateName = anshuser.StateName;

            // GSTtblStatus
            Status = anshuser.Status;

            // GSTtblSuccessStory
            StoryId = anshuser.StoryId;
            MediaType = anshuser.MediaType;
            Description = anshuser.Description;
            Media = anshuser.Media;
            WeddingDate = anshuser.WeddingDate;
            GroomName = anshuser.GroomName;
            BrideName = anshuser.BrideName;

            // GSTtblTransaction
            TransactionCode = anshuser.TransactionCode;
            TransactionId = anshuser.TransactionId;

            // GSTtblUser
            UserId = anshuser.UserId;
            FullName = anshuser.FullName;
            Email = anshuser.Email;
            Password = anshuser.Password;
            MobileNumber = anshuser.MobileNumber;
            AltMobileNumber = anshuser.AltMobileNumber;
            CorrespondAddress = anshuser.CorrespondAddress;
            PermanentAddress = anshuser.PermanentAddress;
            ProfilePhotoCode = anshuser.ProfilePhotoCode;
            ProfileStatusId = anshuser.ProfileStatusId;
            Bio = anshuser.Bio;

            // GSTtblUserLog
            UserlogId = anshuser.UserlogId;
            ViewerUserCode = anshuser.ViewerUserCode;
            ViewedUserCode = anshuser.ViewedUserCode;
            TimeStamp = anshuser.TimeStamp;
            IsNotified = anshuser.IsNotified;

            // fordatesfilter
            Startdate = anshuser.Startdate;
            Enddate = anshuser.Enddate;
            Startdatestr = anshuser.Startdatestr;
            Enddatestr = anshuser.Enddatestr;
        }
    }
    }
