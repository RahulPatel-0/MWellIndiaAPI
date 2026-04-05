using Core.Interfaces.Services;
using Core.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Infrastructure.Services
{
    public class CommonService : ICommonService
    {
        private readonly IWebHostEnvironment _env;
        private readonly SmtpSettings _smtpSettings;
        private readonly HttpClient _httpClient;
        public CommonService(IWebHostEnvironment env, IOptions<SmtpSettings> smtpSettings ,HttpClient httpClient)
        {
            _env = env;
            _smtpSettings = smtpSettings.Value;
            _httpClient = httpClient;
        }
        public string SendOTP(string mobileNo, string body)
        {
            string msgId = "";
            try
            {
                string[] mobileArr = mobileNo.Split(',');
                string newMobile = string.Join(",", mobileArr);
                string strRequest = "";
                string url = "";
                HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(url + strRequest);
                objRequest.Method = "POST";
                objRequest.ContentType = "application/x-www-form-urlencoded";
                // set ContentLength to the number of bytes for the chosen encoding
                objRequest.ContentLength = Encoding.UTF8.GetByteCount(strRequest);
                using (var myWriter = new StreamWriter(objRequest.GetRequestStream(), Encoding.UTF8))
                {
                    myWriter.Write(strRequest);
                }
                using (HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse())
                {
                    using (var reader = new StreamReader(objResponse.GetResponseStream()))
                    {
                        msgId = reader.ReadToEnd();
                        // Process the response as needed
                    }
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending OTP: {ex.Message}");
                return "Failed to send OTP.";
            }
            return msgId;
        }

        public string PopulateBodyOTP(string name, string emailBody)
        {
            string path = Path.Combine(_env.ContentRootPath, "Templates", "OTPEmail.html");
            string body = File.ReadAllText(path);
            body = emailBody.Replace("{Name}", name)
               .Replace("{EmailBody}", emailBody);

            return body;
        }
        public void SendEmail(string toEmail, string subject, string body, string attachmentPath = null)
        {
            using var mail = new MailMessage
            {
                From = new MailAddress(_smtpSettings.FromEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mail.To.Add(toEmail);
            if (!string.IsNullOrEmpty(attachmentPath) && File.Exists(attachmentPath))
            {
                mail.Attachments.Add(new Attachment(attachmentPath));
            }
            using var smtpClient = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
            {
                Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password),
                EnableSsl = true
            };
            smtpClient.Send(mail);
        }
        public async Task<PaymentResModel> CreatePaymentRequest(string name, string email, string mobile, string amount, string purpose)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("X-Api-Key", "e077");
                client.DefaultRequestHeaders.Add("X-Auth-Token", "bbb");

                var values = new Dictionary<string, string>
        {
            { "allow_repeated_payments", "false" },
            { "amount", amount },
            { "buyer_name", name },
            { "purpose", purpose },
            { "redirect_url", "https" },
            { "send_sms", "false" },
            { "email", email }
        };

                var content = new FormUrlEncodedContent(values);

                var response = await client.PostAsync("https", content);
                var responseString = await response.Content.ReadAsStringAsync();

                var obj = JObject.Parse(responseString);

                return new PaymentResModel
                {
                    Id = obj["payment_request"]["id"].ToString(),
                    LongUrl = obj["payment_request"]["longurl"].ToString()
                };
            }
        }
        public string PopulateBodyFund(string requestNumber, string name, string amount, string requestedDate)
        {
            string body=string.Empty;
            var filePath = Path.Combine(_env.ContentRootPath, "Templates", "FundEmail.html");
            if(!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Email template not found: {filePath}");
            }
            body=File.ReadAllText(filePath);
            body = body.Replace("{RequestNumber}", requestNumber)
                .Replace("{UserId}", name)
                .Replace("{Amount}", amount)
                .Replace("{Date}", requestedDate);
            return body;
        }
        public async Task<string> SendSmsAsync(string mobile,string message)
        {
            try
            {
                var mobileList = mobile.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim());
                var finalMobile = string.Join(",", mobileList);
                var url = "http://";
                var content = new FormUrlEncodedContent(new Dictionary<string, string>()
                {
                    {"User","" },
                    {"password"," " },
                    {"mobile",finalMobile },
                    {"sendername","IRICH" },
                    {"message",message }
                }
                    );
                var response = await _httpClient.PostAsync(url, content);
                var result = await response.Content.ReadAsStringAsync();
                return result;

            }
            catch
            {
                return string.Empty;
            }
        }
        public async Task<string> PopulateBodyComplainAsync(string name)
        {
            var path = Path.Combine(_env.ContentRootPath, "Templates", "GrievanceEmail.html");

            if (!File.Exists(path))  return string.Empty;
            var body=await  File.ReadAllTextAsync(path);
            return body.Replace("{Customer}", name);
        }
        public async Task<string> PopulateBodyComplainAdminAsync(string name, string pincode, string city, string state, string phone, string email, string subject, string remark){
            var path = Path.Combine(_env.ContentRootPath, "Templates", "GrievanceEmail.html");
            if (!File.Exists(path)) return string.Empty;
            var body = await File.ReadAllTextAsync(path);
            body = body.Replace("{name}", name)
                .Replace("{pincode}", pincode)
                .Replace("{city}", city)
                .Replace("{state}", state)
                .Replace("{phone}", phone)
                .Replace("{email}", email)
                .Replace("{subject}", subject)
                .Replace("{remark}", remark);
            return body;
                
        }
        public async Task<string> PopulateBodyContactAsync(string name)
        {
            var path = Path.Combine(_env.ContentRootPath, "Templates", "Contact.html");

            if (!File.Exists(path)) throw new FileNotFoundException("Contact.html not found");
            var body = await File.ReadAllTextAsync(path);
            return body.Replace("{Customer}", name);
        }
        public async Task<string> PopulateBodyContactAdminAsync(string name, string pincode, string city, string state, string phone, string email, string querytype, string msg)
        {
            var path = Path.Combine(_env.ContentRootPath, "Templates", "ContactAdmin.html");
            if (!File.Exists(path)) throw new FileNotFoundException("ContactAdmin.html not found");
            var body = await File.ReadAllTextAsync(path);
            body = body.Replace("{name}", name)
                .Replace("{pincode}", pincode)
                .Replace("{city}", city)
                .Replace("{state}", state)
                .Replace("{phone}", phone)
                .Replace("{email}", email)
                .Replace("{querytype}", querytype)
                .Replace("{msg}", msg);
            return body;
        }
    }

}