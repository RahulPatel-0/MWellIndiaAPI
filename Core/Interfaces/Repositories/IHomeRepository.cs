using Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Interfaces.Repositories
{
    public interface IHomeRepository
    {
        Task<DataTable> AuthenticateMember(AuthenticateReqModel request);
        Task<DataTable> ValidateUser(UserProfileReqModel request);
        Task<DataTable> ValidateOTP(UserProfileReqModel request);
        Task<CountryResModel> GetCountry();
        Task<DataTable> ValidateSponsor(string sponsorId);
        Task<DataTable> TempMemberRegistration(TempMemberRegistrationReqModel request);
        Task<DataTable> UpdatePaymentRequestId(string memeberId, string paymentRequestId, string longUrl);
        Task<DataTable>RequestFund(RequestFundReqModel request);
        Task<DataTable> ApprovedRequestFund(ApproveRequestFundReqModel request);
        Task<DataTable> ApprovedAndRejectKyc(ApprovedAndRejectKycReqModel request);
        Task<DataTable> SendSmsForVerify(SendSmsForverifyReqModel request);
        Task<DataTable> SubmitRedressalCell(GrievanceRedressalCellReqModel request);
        Task<DataTable> ContactUs(ContactUsReqModel request);
    }
}
