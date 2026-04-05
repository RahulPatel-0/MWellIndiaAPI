using Core.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Interfaces.Services
{
    public interface IHomeService
    {
        Task<ApiResponse> AuthenticateMember(AuthenticateReqModel request);
        Task<ApiResponse> ValidateUser(UserProfileReqModel request);
        Task<ApiResponse> ValidateOTP(UserProfileReqModel request);
        Task<CountryResModel> GetCountry();
        Task<ApiResponse> ValidateSponsor(string sponsorId);
        Task<ApiResponse> TempMemberRegistration(TempMemberRegistrationReqModel request);
        Task<ApiResponse> RequestFund(RequestFundReqModel req);
        Task<ApiResponse> ApprovedRequestFund(ApproveRequestFundReqModel req);
        Task<ApiResponse> ApprovedAndRejectedKyc(ApprovedAndRejectKycReqModel request);
        Task<ApiResponse> SendSmsForVerify(SendSmsForverifyReqModel request);
        Task<ApiResponse> SubmitRedressalCell(GrievanceRedressalCellReqModel request);
        Task<ApiResponse> ContactUs(ContactUsReqModel request);
        Task<ApiResponse> UploadFileAsync(IFormFile file);
        Task<ApiResponse> UploadDocumentAsync(List<IFormFile> files, string folderName, string fileExtension, int fileSizeMB);
        Task<ApiResponse> UploadUserImageAsync(List<IFormFile> files, string folderName);
    }
}
