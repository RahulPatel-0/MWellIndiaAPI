using Core.Interfaces.Repositories;
using Core.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Infrastructure.Repositories
{
    public class HomeRepository : IHomeRepository
    {
        private readonly IDapperRepository _dapperRepository;
        public HomeRepository(IDapperRepository dapperRepository)
        {
            _dapperRepository = dapperRepository;
        }
        public async Task<CountryResModel> GetCountry()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Action", "Select");
            return await _dapperRepository.ExecuteAsync<CountryResModel>("SP_Country", parameters);

        }

        public async Task<DataTable> AuthenticateMember(AuthenticateReqModel request)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@Username", request.Username);
            parameters.Add("@Password", request.Password);
            parameters.Add("@Token", request.Token);
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_AuthenticateMember", parameters);
        }
        public async Task<DataTable> ValidateUser(UserProfileReqModel request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Username", request.UserName);
            parameters.Add("@SponserUserName", request.SponsorUsername);
            parameters.Add("@Password", request.ConfirmPassword);
            parameters.Add("@PackageId", request.PackageId);
            parameters.Add("@ActionMode", "ValidateUser");
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_ValidateUser", parameters);
        }
        public async Task<DataTable> ValidateOTP(UserProfileReqModel request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Username", request.UserName);
            parameters.Add("@OTP", request.OTP);
            parameters.Add("@ActionMode", "ValidateOTP");
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_ValidateUser", parameters);
        }
        public async Task<DataTable> ValidateSponsor(string sponsorId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@AllotedId", sponsorId);
            parameters.Add("@ActionMode", "CheckSponsor");
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_CheckSponsorId", parameters);
        }
        public async Task<DataTable> TempMemberRegistration(TempMemberRegistrationReqModel r)
        {
            DynamicParameters p = new DynamicParameters();

            // Basic
            p.Add("@SponsorUsername", r.SponsorUsername);
            p.Add("@PackageId", r.PackageId);
            p.Add("@Position", r.Position);
            p.Add("@BusinessType", r.BusinessType);
            p.Add("@PreferredLanguage", r.PreferredLanguage);

            // User
            p.Add("@Title", r.Title);
            p.Add("@FirstName", r.FName);
            p.Add("@MiddleName", r.MName);
            p.Add("@LastName", r.LName);
            p.Add("@FatherHusbandTitle", r.FHTitle);
            p.Add("@FatherHusbandFirstName", r.FHMName);
            p.Add("@FatherHusbandMiddleName", r.FHMName);
            p.Add("@FatherHusbandLastName", r.FHLName);
            p.Add("@DOB", r.DOB);
            p.Add("@Gender", r.Gender);
            p.Add("@MaritalStatus", r.MaritalStatus);

            // Nominee
            p.Add("@NomineeFirstName", r.NomineeFirstName);
            p.Add("@NomineeMiddleName", r.NomineeMiddleName);
            p.Add("@NomineeLastName", r.NomineeLastName);
            p.Add("@NomineeRelation", r.NomineeRelation);
            p.Add("@NomineeDOB", r.NomineeDOB);

            // Billing
            p.Add("@BDoorBuildingName", r.BDoorBuildingName);
            p.Add("@BStreetName", r.BStreetName);
            p.Add("@BTown", r.BTown);
            p.Add("@BStateId", r.BStateId);
            p.Add("@BCityId", r.BCityId);
            p.Add("@BPostalCode", r.BPostalCode);
            p.Add("@BEmailId", r.BEmailId);
            p.Add("@BMobileNo", r.BMobileNo);
            p.Add("@BPhoneNo", r.BPhoneNo);

            // Shipping (⚠️ fixed space bug)
            p.Add("@SDoorBuildingName", r.SDoorBuildingName);
            p.Add("@SStreetName", r.SStreetName);
            p.Add("@STown", r.STown);
            p.Add("@SStateId", r.SStateId);
            p.Add("@SCityId", r.SCityId);
            p.Add("@SPostalCode", r.SPostalCode);
            p.Add("@SEmailId", r.SEmailId); // FIXED
            p.Add("@SMobileNo", r.SMobileNo);
            p.Add("@SDeliveryType", r.SDeliveryType);

            // Bank
            p.Add("@IFSC", r.IFSC);
            p.Add("@BankName", r.BankName);
            p.Add("@BranchName", r.BranchName);
            p.Add("@AccountNo", r.AccountNo);
            p.Add("@AccountHolderName", r.AccountHolderName);

            // KYC
            p.Add("@PANNo", r.PANNo);
            p.Add("@GSTIN", r.GSTIN);
            p.Add("@AadharCardNo", r.AadharCardNo);

            // Login
            p.Add("@Username", r.Username);
            p.Add("@Password", r.Password);
            p.Add("@PaidByUsername", "");

            return await _dapperRepository.ExecuteAsync<DataTable>(
                "USP_TempMemberRegistrationWebsite", p);
        }
        public async Task<DataTable> UpdatePaymentRequestId(string memeberId, string paymentRequestId, string longUrl)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@MemberId", memeberId);
            parameters.Add("@PaymentRequestId", paymentRequestId);
            parameters.Add("@LongUrl", longUrl);
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_UpdatePaymentRequestId", parameters);
        }
        public async Task<DataTable> RequestFund(RequestFundReqModel request)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@MemberId", request.MemberId);
            param.Add("@RequestAmount", request.RequestAmount);
            param.Add("@Reciept", request.Reciept);
            param.Add("@PaymentMode", request.PaymentMode);
            param.Add("@TransactionNo", request.TransactionNo);
            param.Add("@Description", request.Description);
            param.Add("@DepositDate", request.DepositDate);
            param.Add("@DDDate", request.DDDate);
            param.Add("@BankId", request.BankId);
            param.Add("@IPAddress", request.IPAddress);
            param.Add("@RequestedDate", request.RequestedDate);
            param.Add("@ActionMode", request.ActionMode);
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_RequestFund", param);
        }
        public async Task<DataTable> ApprovedRequestFund(ApproveRequestFundReqModel request)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@RequestId", request.RequestId);
            param.Add("@ApproveAction", request.ApproveAction);
            param.Add("@AdminDescription", request.AdminDescription);
            param.Add("@ApprovedBy", request.ApprovedBy);
            param.Add("@AdminIPAddress", request.AdminIPAddress);   
            param.Add("@ActionMode", request.ActionMode);
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_ReportRequestFund", param);
        }
        public async Task<DataTable> ApprovedAndRejectKyc(ApprovedAndRejectKycReqModel request)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@id", request.id);
            param.Add("@Status", request.Status);
            param.Add("@Description", request.Description);
            param.Add("@IpAddress", request.IpAddress);
            param.Add("@TakeActionBy", request.TakeActionBy);
            param.Add("@ActionMode", request.ActionMode);
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_kycApproveReport", param);
        }
        public async Task<DataTable> SendSmsForVerify(SendSmsForverifyReqModel reques)
        {
            DynamicParameters parameters=new DynamicParameters();
            parameters.Add("@MemberId", reques.MemberId);
            parameters.Add("@KYCDocumentId", reques.KYCDocumentId);
            parameters.Add("@KYCDocumentNo", reques.KYCDocumentNo);
            parameters.Add("@KYCDocumentPath", reques.KYCDocumentPath);
            parameters.Add("@ActionMode", reques.ActionMode);
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_UpdateMemberProfile", parameters);
        }

        public async Task<DataTable> SubmitRedressalCell(GrievanceRedressalCellReqModel request)
        {
            DynamicParameters parameters=new DynamicParameters();
            parameters.Add("@MemberId", request.Username);
            parameters.Add("@Mobile", request.Mobile);
            parameters.Add("@Email", request.Email);
            parameters.Add("@Subject", request.Subject);
            parameters.Add("@Remark", request.Remark);
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_SubmitRedressalCell", parameters);
        }

        public async Task<DataTable> ContactUs(ContactUsReqModel request)
        {
            DynamicParameters parameters=new DynamicParameters();
            parameters.Add("@Name", request.Name);
            parameters.Add("@Mobile", request.Mobile);
            parameters.Add("@Email", request.Email);
            parameters.Add("@PostalCode", request.PostalCode);
            parameters.Add("@State", request.State);
            parameters.Add("@City", request.City);
            parameters.Add("@QueryType", request.QueryType);
            parameters.Add("@Message", request.Message);
            return await _dapperRepository.ExecuteAsync<DataTable>("USP_SubmitContact", parameters);
        }
    }
}
