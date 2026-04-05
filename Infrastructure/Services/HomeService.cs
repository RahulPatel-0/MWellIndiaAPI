using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class HomeService : IHomeService
    {
        private readonly IHomeRepository _homeRepository;
        private readonly ICommonService _commonService;
        public HomeService(IHomeRepository homeRepository, ICommonService commonService)
        {
            _homeRepository = homeRepository;
            _commonService = commonService;
        }
        public async Task<CountryResModel> GetCountry()
        {
            CountryResModel response = new CountryResModel();
            var result = await _homeRepository.GetCountry();
            if (result.CountryCode == null || result.CountryName == null)
            {
                response.UserMessage = "Failed to retrieve country information.";
                response.Message = "Failed to retrieve country information.";
                response.Code = "400";

            }
            else
            {
                response.CountryCode = result.CountryCode;
                response.CountryName = result.CountryName;
                response.UserMessage = "Country information retrieved successfully.";
                response.Message = "Country information retrieved successfully.";
                response.Code = "200";
            }
            return response;
        }
        public async Task<ApiResponse> AuthenticateMember(AuthenticateReqModel request)
        {

            var result = await _homeRepository.AuthenticateMember(request);
            if (result != null && result.Rows.Count > 0)
            {
                return new ApiResponse
                {
                    Code = "200",
                    Message = "Authentication successful.",
                    Data = result
                };

            }
            else
            {
                return new ApiResponse
                {
                    Code = "400",
                    Message = "Authentication failed. Invalid username or password.",
                    Data = null
                };
            }

        }

        public async Task<ApiResponse> ValidateUser(UserProfileReqModel request)
        {
            try
            {
                var result = await _homeRepository.ValidateUser(request);

                if (result != null && result.Rows.Count > 0)
                {

                    if (result.Rows[0]["StatusCode"].ToString() == "1")
                    {
                        try
                        {
                            string sms = result.Rows[0]["SMS"].ToString();
                            string mobile = result.Rows[0]["MobileNo"].ToString();


                            _commonService.SendOTP(sms, mobile);
                        }
                        catch (Exception)
                        {

                        }


                        try
                        {
                            string email = result.Rows[0]["EmailId"]?.ToString();

                            if (!string.IsNullOrEmpty(email) && email != "-")
                            {
                                string name = result.Rows[0]["Name"].ToString();
                                string emailBody = result.Rows[0]["EmailBody"].ToString();

                                string body = _commonService.PopulateBodyOTP(name, emailBody);

                                _commonService.SendEmail(
                                    email,
                                    "OTP to verify your transaction",
                                    body
                                );
                            }
                        }
                        catch (Exception)
                        {

                        }
                    }

                    return new ApiResponse
                    {
                        Code = "200",
                        Data = result,
                        Message = "Success"
                    };
                }

                return new ApiResponse
                {
                    Code = "404",
                    Message = "User not found"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }
        public async Task<ApiResponse> ValidateOTP(UserProfileReqModel request)
        {
            try
            {
                var result = await _homeRepository.ValidateOTP(request);
                if (result != null && result.Rows.Count > 0)
                {
                    return new ApiResponse
                    {
                        Code = "200",
                        Data = result,
                        Message = "OTP validation successful."
                    };
                }
                return new ApiResponse
                {
                    Code = "400",
                    Message = "OTP validation failed. Invalid OTP."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }
        public async Task<ApiResponse> ValidateSponsor(string sponsorId)
        {
            try
            {
                var result = await _homeRepository.ValidateSponsor(sponsorId);
                if (result != null && result.Rows.Count > 0)
                {
                    return new ApiResponse
                    {
                        Code = "200",
                        Data = result,
                        Message = "Sponsor validation successful."
                    };
                }
                return new ApiResponse
                {
                    Code = "400",
                    Message = "Sponsor validation failed. Invalid sponsor ID."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }
        public async Task<ApiResponse> TempMemberRegistration(TempMemberRegistrationReqModel request)
        {
            try
            {
                var result = await _homeRepository.TempMemberRegistration(request);

                if (result != null && result.Rows.Count > 0)
                {
                    if (result.Rows[0]["StatusCode"].ToString() == "1")
                    {
                        string memberId = result.Rows[0]["MemberId"].ToString();

                        // Payment Data
                        var payment = await _commonService.CreatePaymentRequest(
                            request.FName + " " + request.LName,
                            request.BEmailId,
                            request.BMobileNo,
                            result.Rows[0]["PackageAmount"].ToString(),
                            result.Rows[0]["PackageName"].ToString()
                        );

                        await _homeRepository.UpdatePaymentRequestId(
                            memberId,
                            payment.Id,
                            payment.LongUrl
                        );

                        return new ApiResponse
                        {
                            Code = "200",
                            Message = "Registration successful",
                            Data = payment
                        };
                    }

                    return new ApiResponse
                    {
                        Code = "400",
                        Message = result.Rows[0]["msg"]?.ToString()
                    };
                }

                return new ApiResponse
                {
                    Code = "404",
                    Message = "No data returned"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }
        public async Task<ApiResponse> RequestFund(RequestFundReqModel request)
        {
            try
            {
                var result = await _homeRepository.RequestFund(request);
                if (result != null && result.Rows.Count > 0)
                {
                    try
                    {
                        _commonService.SendOTP(result.Rows[0]["AdminSms"].ToString(), "9247521475");
                        _commonService.SendOTP(result.Rows[0]["SMS"].ToString(), result.Rows[0]["MobileNo"].ToString());

                    }
                    catch (Exception)
                    {
                    }
                    try
                    {
                        string email = result.Rows[0]["EmailId"]?.ToString();
                        if (!string.IsNullOrEmpty(email) && email != "-")
                        {
                            string name = result.Rows[0]["Name"].ToString();
                            string emailBody = result.Rows[0]["EmailBody"].ToString();
                            string body = _commonService.PopulateBodyOTP(name, emailBody);
                            _commonService.SendEmail(
                                email,
                                "Fund Request Notification",
                                body
                            );
                        }


                    }
                    catch (Exception)
                    {

                    }

                }
                return new ApiResponse
                {
                    Code = "200",
                    Message = "Fund request submitted successfully.",
                    Data = result
                };

            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }
        public async Task<ApiResponse> ApprovedRequestFund(ApproveRequestFundReqModel request)
        {
            try
            {
                var result = await _homeRepository.ApprovedRequestFund(request);
                if (result.Rows[0]["StatusCode"].ToString() == "1")
                {
                    try
                    {

                        _commonService.SendOTP(result.Rows[0]["SMS"].ToString(), result.Rows[0]["MobileNo"].ToString());

                    }
                    catch (Exception)
                    { }
                    try
                    {
                        var email = result.Rows[0]["EmailId"]?.ToString();
                        if (!string.IsNullOrEmpty(email) && email != "-")
                        {
                            string name = result.Rows[0]["Name"].ToString();
                            string emailBody = result.Rows[0]["EmailBody"].ToString();
                            string body = _commonService.PopulateBodyOTP(name, emailBody);
                            _commonService.SendEmail(
                                email,
                                "Fund Request Approval Notification",
                                body
                            );
                            _commonService.SendEmail(email, "Fund Request Update", body);

                        }

                    }
                    catch (Exception)
                    { }
                    return new ApiResponse
                    {
                        Code = "200",
                        Message = "Fund request processed successfully.",
                        Data = result
                    };
                }
                return new ApiResponse
                {
                    Code = "400",
                    Message = "Failed to approve fund request."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }
        public async Task<ApiResponse> ApprovedAndRejectedKyc(ApprovedAndRejectKycReqModel request)
        {
            try
            {
                var result = await _homeRepository.ApprovedAndRejectKyc(request);

                if (result != null && result.Rows.Count > 0)
                {
                    if (result.Rows[0]["StatusCode"].ToString() == "1")
                    {

                        try
                        {
                            _commonService.SendOTP(
                                result.Rows[0]["SMS"].ToString(),
                                result.Rows[0]["MobileNo"].ToString()
                            );
                        }
                        catch { }

                        try
                        {
                            var email = result.Rows[0]["EmailId"]?.ToString();

                            if (!string.IsNullOrEmpty(email) && email != "-")
                            {
                                string body = _commonService.PopulateBodyFund(
                                    result.Rows[0]["RequestNumber"].ToString(),
                                    result.Rows[0]["Username"].ToString(),
                                    result.Rows[0]["RequestAmount"].ToString(),
                                    result.Rows[0]["RequestDate"].ToString()
                                );

                                _commonService.SendEmail(email, "KYC Status Update", body);
                            }
                        }
                        catch { }
                    }

                    return new ApiResponse
                    {
                        Code = "200",
                        Message = "KYC processed successfully",
                        Data = result
                    };
                }

                return new ApiResponse
                {
                    Code = "400",
                    Message = "Failed to process KYC"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }

        public async Task<ApiResponse> SendSmsForVerify(SendSmsForverifyReqModel request)
        {
            try
            {
                var result = await _homeRepository.SendSmsForVerify(request);

                if (result != null && result.Rows.Count > 0)
                {
                    if (result.Rows[0]["StatusCode"].ToString() == "1")
                    {
                        try
                        {
                            _commonService.SendOTP(
                                result.Rows[0]["AdminSms"].ToString(), "9247521475"
                            );
                        }
                        catch { }


                        try
                        {
                            var email = result.Rows[0]["EmailId"]?.ToString();

                            if (!string.IsNullOrEmpty(email) && email != "-")
                            {
                                string body = _commonService.PopulateBodyFund(
                                    result.Rows[0]["RequestNumber"].ToString(),
                                    result.Rows[0]["Username"].ToString(),
                                    result.Rows[0]["RequestAmount"].ToString(),
                                    result.Rows[0]["RequestDate"].ToString()
                                );

                                _commonService.SendEmail(email, "KYC Submitted", body);
                            }
                        }
                        catch { }
                    }

                    return new ApiResponse
                    {
                        Code = "200",
                        Message = "KYC details updated successfully",
                        Data = result
                    };
                }

                return new ApiResponse
                {
                    Code = "400",
                    Message = "Failed to update KYC"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }

        public async Task<ApiResponse> SubmitRedressalCell(GrievanceRedressalCellReqModel request)
        {
            try
            {
                var result = await _homeRepository.SubmitRedressalCell(request);

                if (result != null && result.Rows.Count > 0)
                {
                    if (result.Rows[0]["StatusCode"].ToString() == "1")
                    {
                        try
                        {
                            string sms = $"{request.Name} from {request.City}, {request.State} regarding {request.Subject} has raised a complaint. Complainer Mobile No is {request.Mobile} - iRICH";

                            _commonService.SendSmsAsync("9247521475", sms);
                        }
                        catch { }


                        try
                        {
                            var email = result.Rows[0]["EmailId"]?.ToString();

                            if (!string.IsNullOrEmpty(email) && email != "-")
                            {

                                string body = await _commonService.PopulateBodyComplainAsync(request.Name);

                                _commonService.SendEmail(email, "Complaint Submitted", body);
                            }
                        }
                        catch { }

                        try
                        {
                            string bodyAdmin = await _commonService.PopulateBodyComplainAdminAsync(
                                request.Username,
                                request.PostalCode,
                                request.City,
                                request.State,
                                request.Mobile,
                                request.Email,
                                request.Subject,
                                request.Remark
                            );

                            _commonService.SendEmail("grievance@irichworkandplay.com", "New Complaint", bodyAdmin);
                        }
                        catch { }
                    }

                    return new ApiResponse
                    {
                        Code = "200",
                        Message = "Complaint submitted successfully",
                        Data = result
                    };
                }

                return new ApiResponse
                {
                    Code = "400",
                    Message = "Failed to submit complaint"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }
        public async Task<ApiResponse> ContactUs(ContactUsReqModel request)
        {
            try
            {
                var result = await _homeRepository.ContactUs(request);
                if (result != null && result.Rows.Count > 0)
                {
                    if (result.Rows[0]["StatusCode"]?.ToString() == "1")
                    {
                        try
                        {
                            string sms = $"{request.Name} from {request.City}, {request.State} regarding {request.QueryType} have enquirer Mobile No is  {request.Mobile} - iRICH";
                            await _commonService.SendSmsAsync("921475", sms);
                        }
                        catch { }
                        try
                        {
                            var email = result.Rows[0]["EmailId"]?.ToString();
                            if (!string.IsNullOrEmpty(email) && email != "-")
                            {
                                string body = await _commonService.PopulateBodyContactAsync(request.Name);
                                _commonService.SendEmail(email, "Contact Us", body);
                            }
                        }
                        catch { }
                        try
                        {
                            string bodyAdmin = await _commonService.PopulateBodyContactAdminAsync(
                                request.Name,
                        request.PostalCode,
                        request.City,
                        request.State,
                        request.Mobile,
                        request.Email,
                        request.QueryType,
                        request.Message
                                );
                            _commonService.SendEmail("admin@irichworkandplay.com", "Contact Us Enquiry", bodyAdmin);
                        }
                        catch { }
                    }

                }
                return new ApiResponse
                {
                    Code = "200",
                    Message = "Enquiry submitted succesfully",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }
        public async Task<ApiResponse> UploadFileAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return new ApiResponse
                    {
                        Code = "400",
                        Message = "No file Uploaded"
                    };
                }
                long maxSize = 5 * 1024 * 1024;
                if (file.Length > maxSize)
                {
                    return new ApiResponse
                    {
                        Code = "400",
                        Message = "File size exceeds limit (5MB)"
                    };
                }
                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "ExpensesFund");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                var filePath = Path.Combine(folderPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                return new ApiResponse
                {
                    Code = "200",
                    Message = "File uploaded successfully",
                    Data = fileName
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message

                };
            }
        }
        public async Task<ApiResponse> UploadDocumentAsync(List<IFormFile> files, string folderName, string fileExtension, int fileSizeMB)
        {
            try
            {
                if(files==null || files.Count == 0)
                {
                    return new ApiResponse
                    {
                        Code = "400",
                        Message = "No files uploaded"
                    };
                }
                var allwedExtension = fileExtension.Split(',').Select(x => x.ToLower()).ToList();
                long maxSize = fileSizeMB * 1024 * 1024;
                var savedFiles= new List<IFormFile>();

                var folderPath=Path.Combine(Directory.GetCurrentDirectory(),"Uploads",folderName);
                if(!Directory.Exists(folderPath)) 
                    Directory.CreateDirectory(folderPath);
                foreach(var file in files)
                {
                    if(file==null || file.Length == 0)  continue;
                    var extension = Path.GetExtension(file.FileName).ToLower();
                    if (!allwedExtension.Contains(extension))
                    {
                        return new ApiResponse
                        {
                            Code = "400",
                            Message = $"Only allowed :{fileExtension}"
                        };
                    }
                    var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    var filePath = Path.Combine(folderPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                   savedFiles.Add(file);
                }
                return new ApiResponse
                {
                    Code = "200",
                    Message = "Files uploaded successfully",
                    Data = savedFiles
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }
        public async Task<ApiResponse> UploadUserImageAsync(List<IFormFile> files, string folderName)
        {
            try
            {
                if(files==null || files.Count == 0)
                {
                    return new ApiResponse
                    {
                        Code = "400",
                        Message = "No files Uploaded"
                    };
                }
                var allowedExtension = new List<string>
                {
                    ".jpg",".jpeg",".png",".mp4","..mkv",".flv"
                };
                long maxSize = 50 * 1024 * 1024;
                var savedFiles = new List<string>();
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", folderName);
                if(!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);
                foreach (var file in files)
                {
                    if (file == null || file.Length == 0) continue;
                    var extension = Path.GetExtension(file.FileName).ToLower();
                    if (!allowedExtension.Contains(extension))
                    {
                        return new ApiResponse
                        {
                            Code = "400",
                            Message = "Only allowed:.jpg,.jpeg,.png,.mp4,.mkv,.flv"
                        };
                    }
                    if (file.Length > maxSize)
                    {
                        return new ApiResponse
                        {
                            Code = "400",
                            Message = "File size exceeds 50 MB"
                        };
                    }
                    var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    var filePath=Path.Combine(folderPath, fileName);
                    using(var stream=new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    savedFiles.Add(filePath);
                }
                return new ApiResponse
                {
                    Code = "200",
                    Message = "Files uploaded successfully",
                    Data = savedFiles
                };

            }catch (Exception ex)
            {
                return new ApiResponse
                {
                    Code = "500",
                    Message = ex.Message
                };
            }
        }
    }
}