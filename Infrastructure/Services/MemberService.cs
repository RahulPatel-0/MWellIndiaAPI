using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System.Data;
using System.Diagnostics;
using System.Net.Mail;

namespace Infrastructure.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly SmtpSettings _smtpSettings;
        private readonly InvoiceSettings _invoiceSettings;
        private readonly IWebHostEnvironment _env;
        public MemberService(IMemberRepository memberRepository, IOptions<SmtpSettings> smtpSettings, IOptions<InvoiceSettings> invoiceSetting, IWebHostEnvironment env)
        {
            _memberRepository = memberRepository;
            _smtpSettings = smtpSettings.Value;
            _invoiceSettings = invoiceSetting.Value;
            _env = env;
        }
        public async Task<DataTable> AddProductToCart(CartReqModel request)
        {
            var response = await _memberRepository.AddProductToCart(request);
            if (response == null)
            {
                return null;
            }
            return response;
        }
        public async Task<DataTable> GetCart(string clientId)
        {
            var response = await _memberRepository.GetCart(clientId);
            if (response == null)
            {
                return null;
            }
            return response;
        }
        public async Task<DataTable> DeleteCartItem(string carId)
        {
            var response = await _memberRepository.DeleteCartItem(carId);
            if (response == null)
            {
                return null;
            }
            return response;
        }
        public async Task<DataTable> UpdateCartItem(string CartId, string quantity)
        {
            var response = await _memberRepository.UpdateCartItem(CartId, quantity);
            if (response == null)
            {
                return null;
            }
            return response;
        }
        public async Task<DataTable> CreatePINOrder(CartReqModel request)
        {
            var dt = await _memberRepository.CreatePINOrder(request);
            if (dt == null || dt.Rows.Count == 0)
            {
                return null;
            }
            var row = dt.Rows[0];
            string billNo = row["BillNo"]?.ToString();
            string orderId = row["OrderId"]?.ToString();
            string email = row["ClientEmail"]?.ToString();
            try
            {
                //Generate the invoice file
                string fileName = GenerateInvoice(billNo, orderId);
                //Create the email content
                string emailBody = await _memberRepository.GetOrderProductDetails(orderId, billNo);

                SendEmail(email, emailBody, fileName);

            }
            catch (Exception ex)
            {

            }
            return dt;

        }
        private string GenerateInvoice(string billNo, string orderId)
        {
            string fileName = billNo.Replace("/", "_") + ".pdf";
            string workingDir = Path.Combine(Directory.GetCurrentDirectory(), _invoiceSettings.InvoiceFolder);
            string exePath = Path.Combine(Directory.GetCurrentDirectory(), _invoiceSettings.WkhtmlPath);
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    WorkingDirectory = workingDir,
                    FileName = exePath,
                    Arguments = $"{_invoiceSettings.InvoiceUrl}{orderId} {fileName}",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                }
            };
            process.Start();
            process.WaitForExit();
            return Path.Combine(workingDir, fileName);
        }

        private void SendEmail(string toEmail, string emailBody, string attachmentPath)
        {
            using var mail = new MailMessage
            {
                From = new MailAddress(_smtpSettings.FromEmail),
                Subject = "Order Confirmation",
                Body = emailBody,
                IsBodyHtml = true
            };
            mail.To.Add(toEmail);
            if (!string.IsNullOrEmpty(attachmentPath) && File.Exists(attachmentPath))
            {
                mail.Attachments.Add(new Attachment(attachmentPath));
            }

            using var smtpClient = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
            {
                Credentials = new System.Net.NetworkCredential(_smtpSettings.Username, _smtpSettings.Password),
                EnableSsl = true
            };
            smtpClient.Send(mail);

        }

        public async Task<bool> GenerateEPINInvoice(InvoiceReqModel request)
        {
            try
            {
                string fileName = GenerateInvoice(request.BillNo, request.OrderId);
                string emailBody = await _memberRepository.GetOrderProductDetails(request.OrderId, request.BillNo);
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), _invoiceSettings.InvoiceFolder, fileName + ".pdf");
                SendEmail(request.EmailId, emailBody, fullPath);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public async Task<bool> FireAutoRemainder(string clientId)
        {
            try
            {
                var dt = await _memberRepository.GetAutoReminderData(clientId);
                if (dt == null || dt.Rows.Count == 0)
                    return false;
                var row = dt.Rows[0];
                string name = row["Name"]?.ToString();
                string username = row["Username"]?.ToString();
                string lastDate = row["LastDate"]?.ToString();
                string company = row["Company"]?.ToString();
                string email = row["Email"]?.ToString();

                string templatePath = Path.Combine(_env.ContentRootPath, "Templates", "AutoRenewalReminderEmail.html");
                string emailBody = await File.ReadAllTextAsync(templatePath);

                emailBody = emailBody.Replace("{{Name}}", name)
                    .Replace("{{UserName}}", username)
                    .Replace("{{LastName}}", lastDate)
                    .Replace("{{Company}}", company);

                SendEmail(email, "Auto Renewal Reminder", emailBody);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> FireAccountSuspension(string clientId)
        {
            try
            {
                var dt = await _memberRepository.GetAccountSuspensionData(clientId);
                if (dt == null || dt.Rows.Count == 0)
                    return false;
                var row = dt.Rows[0];
                string name = row["Name"]?.ToString();
                string username = row["Username"]?.ToString();
                string company = row["Company"]?.ToString();
                string email = row["Email"]?.ToString();

                string templatePath = Path.Combine(_env.ContentRootPath, "Templates", "AccountSuspensionEmail.html");
                string emailBody = await File.ReadAllTextAsync(templatePath);
                emailBody = emailBody.Replace("{{Name}}", name)
                    .Replace("{{UserName}}", username)
                    .Replace("{{Company}}", company);
                SendEmail(email, "Account Suspension Notice", emailBody);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> FireAutoRenewalSuccess(InvoiceReqModel request)
        {
            try
            {
                string fileName = GenerateInvoice(request.BillNo, request.OrderId);

                string emailBody = await _memberRepository.GetRenewalEmailData(request.OrderId);

                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "APP/RenewalInvoice", fileName + ".pdf");

                SendEmail(request.EmailId, emailBody, fullPath);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
    }
}