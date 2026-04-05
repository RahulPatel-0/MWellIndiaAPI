using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class TempMemberRegistrationReqModel
    {
        public string SponsorUsername { get; set; }
        public string PackageId { get; set; }
        public string Position { get; set; }
        public string BusinessType { get; set; }
        public string PreferredLanguage { get; set; }
        public string Title { get; set; }
        public string FName { get; set; }
        public string MName { get; set; }
        public string LName { get; set; }
        public string FHTitle { get; set; }
        public string FHFName { get; set; }
        public string FHMName { get; set; }
        public string FHLName { get; set; }
        public string DOB { get; set; }
        public string Gender { get; set; }
        public string MaritalStatus { get; set; }
        public string NomineeFirstName { get; set; }
        public string NomineeMiddleName { get; set; }
        public string NomineeLastName { get; set; }
        public string NomineeDOB { get; set; }
        public string NomineeRelation { get; set; }
        //Billing Details---
        public string BDoorBuildingName { get; set; }
        public string BStreetName { get; set; }
        public string BTown { get; set; }
        public string BStateId { get; set; }
        public string BCityId { get; set; }
        public string BPostalCode { get; set; }
        public string BEmailId { get; set; }
        public string BMobileNo { get; set; }
        public string BPhoneNo { get; set; }
        //Shipping Details---
        public string SDoorBuildingName { get; set; }
        public string SStreetName { get; set; }
        public string STown { get; set; }
        public string SStateId { get; set; }
        public string SCityId { get; set; }
        public string SPostalCode { get; set; }
        public string SEmailId { get; set; }
        public string SMobileNo { get; set; }
        public string SDeliveryType { get; set; }
        //Bank Details
        public string IFSC { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string AccountNo { get; set; }
        public string AccountHolderName { get; set; }
        //KYC Details--
        public string PANNo { get; set; }
        public string GSTIN { get; set; }
        public string AadharCardNo { get; set; }
        //User Security Details---
        public string Username { get; set; }
        public string Password { get; set; }
        public string PaidByUsername { get; set; }
    }
}
