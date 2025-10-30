using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace AnshVivah
{
    public class SendEmail
    {
        //send email
        public void Emailas(string toEmail, string Message, string Subject)
        {
            string fromEmail = "anshvivah8@gmail.com";
            string appPassword = "tujc xvjm qjth tshd";

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);
            mail.To.Add(toEmail);
            mail.Subject = Subject;
            mail.Body = Message;
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }
    }
}