using InventoryManagementSystemClassLibrary.DAL;
using System;
using System.Net;
using System.Net.Mail;


namespace InventoryManagementSystemClassLibrary.Helper
{
    public static class EmailHelper
    {
        public static bool SendSecondaryPasswordToEmail(string toEmail, string otp)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.To.Add(toEmail);
                mail.From = new MailAddress("lobbylobster312@gmail.com");
                mail.Subject = "Login to IMS";
                mail.Body = $"Your Secondary Password is: {otp}";
                mail.IsBodyHtml = false;

                SmtpClient smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential("lobbylobster312@gmail.com", "byvj fbdp xiow eegk"),
                    EnableSsl = true
                };

                smtp.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
                return false;
            }
        }
    }
}
