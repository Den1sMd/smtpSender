using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Smtp_sender
{
    internal class Class1
    {

        public static async Task<string> sendFunc(string mail, string smtpServer, int smtpPort, string smtpUser, string smtpPass, string fromEmail, string toEmail, string subject)
        {
            string exeDirectory = AppContext.BaseDirectory;
            string htmlFilePath = Path.Combine(exeDirectory, "site", "letre.html");
            string logoPath = Path.Combine(exeDirectory, "site", "logo.png");

            string html = File.ReadAllText(htmlFilePath);

            try
            {
                using (var client = new SmtpClient(smtpServer, smtpPort))
                {
                    client.Credentials = new NetworkCredential(smtpUser, smtpPass);
                    client.EnableSsl = true;

                    MailMessage msg = new MailMessage();
                    msg.From = new MailAddress(fromEmail);
                    msg.To.Add(toEmail);
                    msg.Subject = subject;
                    msg.IsBodyHtml = true;


                    AlternateView avHtml = AlternateView.CreateAlternateViewFromString(html, null, MediaTypeNames.Text.Html);

                    LinkedResource logo = new LinkedResource(logoPath, "image/png");
                    logo.ContentId = "logoCID";
                    logo.TransferEncoding = TransferEncoding.Base64;

                    avHtml.LinkedResources.Add(logo);

                    msg.AlternateViews.Add(avHtml);

                    if (!File.Exists(logoPath)) Console.WriteLine("Logo introuvable !");

                    await client.SendMailAsync(msg);
                    Console.WriteLine("Email envoyé !");
                    return "good";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
                return "error";
            }
        }
    }
}
