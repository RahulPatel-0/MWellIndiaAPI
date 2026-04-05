using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Models
{
    public class UserProfileReqModel
    {
        public string Title { get; set; }
        public string StatusCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string MemberId { get; set; }

        public string UserName { get; set; }

        public string PackageId { get; set; }


        public string MobileNo { get; set; }


        public string EmailId { get; set; }

        public string Gender { get; set; }

        public string DOB { get; set; }

        public string ProfilePic { get; set; }

        public string Address { get; set; }

        public string Pincode { get; set; }

        public string FatherName { get; set; }

        public string CountryId { get; set; }

        public string StateId { get; set; }

        public string CityId { get; set; }

        public string BankName { get; set; }

        public string BranchName { get; set; }


        public string AccountNo { get; set; }


        public string AccountHolderName { get; set; }


        public string IFSC { get; set; }

        public string OldPassword { get; set; }


        public string NewPassword { get; set; }



        public string ConfirmPassword { get; set; }

        public string OTP { get; set; }
        public string SponsorUsername { get; set; }
        public string PackageAmount { get; set; }
        public string PackageName { get; set; }
    }
}
