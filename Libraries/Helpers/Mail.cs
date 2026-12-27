using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PTD.Helpers
{
    public class Mail
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Cc { get; set; }
        public string Bcc { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }

        public Mail(string to, string from, string cc, string bcc, string subject, string body)
        {
            To = to;
            From = from;
            Cc = cc;
            Bcc = bcc;
            Subject = subject;
            Body = body;
        }

        public Mail() { }

        public static bool CheckValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";
            Regex regex = new Regex(pattern);
            return regex.IsMatch(email);
        }
        public Mail(string to, string subject, string body)
        {
            To = to;
            Subject = subject;
            Body = body;
        }
        public static bool SendMail(string to, string from, string cc, string bcc, string subject, string body)
        {
            return true;
        }
        public static bool SendMail(string to, string from, string subject, string body)
        {
            return SendMail(to, from, "", "", subject, body);
        }

        public static bool SendMail(string to, string from, string cc, string subject, string body)
        {
            return SendMail(to, cc, "", subject, body);
        }

        private void sendEmail(string to, string from, string subject, string body)
        {

        }

        private void sendEmail(string to, string from, string cc, string subject, string body)
        {

        }
        private void sendEmail(string to, string from, string cc, string bcc, string subject, string body)
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(from);
                mail.To.Add(to);
                mail.Subject = subject;
                mail.Body = body;
                if (!String.IsNullOrEmpty(cc))
                    mail.CC.Add(cc);
                if (!String.IsNullOrEmpty(bcc))
                    mail.Bcc.Add(bcc);

                using (SmtpClient smtp = new SmtpClient(PTD.Variables.EmailServer, 587))
                {
                    smtp.Credentials = new NetworkCredential(PTD.Variables.EmailUser, PTD.Variables.EmailPass);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
        }

    }
}


