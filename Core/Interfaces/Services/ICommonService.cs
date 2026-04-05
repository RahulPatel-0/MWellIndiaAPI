using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces.Services
{
    public interface ICommonService
    {
        string SendOTP(string mobileNo, string message);
        string PopulateBodyOTP(string name, string emailBody);
        void SendEmail(string toEmail, string subject, string body,string attachmentPath=null);
        Task<PaymentResModel> CreatePaymentRequest(string name, string email, string mobile, string amount, string purpose);
        string PopulateBodyFund(string requestNumber, string name, string amount, string requestedDate);
        Task<string> SendSmsAsync(string mobileNo, string message);
        Task<string> PopulateBodyComplainAsync(string name);
        Task<string> PopulateBodyComplainAdminAsync(string name,string pincode,string city,string state,string phone,string email,string subject,string remark);
        Task<string> PopulateBodyContactAsync(string name);
        Task<string> PopulateBodyContactAdminAsync(string name, string pincode, string city,string state, string phone,string email, string querytype,string msg);
    }
}
