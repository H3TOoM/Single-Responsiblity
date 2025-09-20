using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Responsiblity
{
    internal class MailSender
    {
        // MailSender class is responsible for sending emails
        public void SendEmail(string to, string subject, string body)
        {
            // Code to send an email
            Console.WriteLine($"Sending email to: {to}, Subject: {subject}, Body: {body}");
        }
    }
}
