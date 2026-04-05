using Core.Interfaces.Repositories;
using Core.Models.Order;
using Dapper;
using Infrastructure.Helpers;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace Infrastructure.Repositories
{
    public class OrderRepository:IOrderRepository
    {
        private readonly IDapperRepository _dapperRepository;
        private readonly IConfiguration _config;
        public OrderRepository(IDapperRepository dapperRepository,IConfiguration config)
        {
            _dapperRepository = dapperRepository;
            _config = config;
        }

        public async Task<List<AutoCompleteCustomerData>> AutoCompleteCustomer(AutoCompleteCustomerReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SearchText", request.SearchText);

            var result = await _dapperRepository
                .QueryAsync<AutoCompleteCustomerData>("USP_GetCustomer", parameters);

            return result.ToList();
        }
        public async Task<List<AutoCompleteCustomerData>> AutoCompleteCustomerByType(AutoCompleteCustomerByTypeReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SearchText", request.SearchText);
            parameters.Add("@SearchBy", request.SearchType);

            var result = await _dapperRepository
                .QueryAsync<AutoCompleteCustomerData>("USP_GetCustomerByType", parameters);

            return result.ToList();
        }
        public async Task<List<AutoCompleteProductData>> AutoCompleteProduct(AutoCompleteProductReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@SearchTerm", request.SearchText);

            var result = await _dapperRepository
                .QueryAsync<AutoCompleteProductData>("USP_GetProductByNameSKU", parameters);

            return result.ToList();
        }
        public async Task<List<GetCustomerAddressData>> GetCustomerAddress(GetCustomerAddressReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@ClientId", request.ClientId);

            var result = await _dapperRepository
                .QueryAsync<GetCustomerAddressData>("USP_GetCustomerBillingShipping", parameters);

            return result.ToList();
        }
        public async Task<List<PlaceOrderData>> PlaceOrder(PlaceOrderReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@ClientId", request.ClientId);
            parameters.Add("@AddressId", request.AddressId);
            parameters.Add("@PrivateNotes", request.PrivateNotes);
            parameters.Add("@OrderDate", request.OrderDate);
            parameters.Add("@OrderType", request.OrderType);
            parameters.Add("@PODate", request.PODate);
            parameters.Add("@OrderData", request.OrderData);
            parameters.Add("@Status", request.Status);
            parameters.Add("@CurrencyId", request.CurrencyId);
            parameters.Add("@ActionMode", request.ActionMode);
            parameters.Add("@EntryBy", request.EntryBy);

            var result = await _dapperRepository
                .QueryAsync<PlaceOrderData>("USP_SalesOrder", parameters);

            return result.ToList();
        }
        public async Task<List<ProcessOrderData>> ProcessOrder(ProcessOrderReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", request.OrderId);
            parameters.Add("@ProcessedReamrks", request.ProcessedRemarks);
            parameters.Add("@ProcessedBy", request.ProcessedBy);

            var result = await _dapperRepository
                .QueryAsync<ProcessOrderData>("USP_ProcessOrder", parameters);

            return result.ToList();
        }
        public async Task<List<CancelOrderData>> CancelOrder(CancelOrderReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", request.OrderId);
            parameters.Add("@CancelRemark", request.CancelRemark);
            parameters.Add("@CancelledBy", request.CancelledBy);

            var result = await _dapperRepository
                .QueryAsync<CancelOrderData>("USP_ReverseIncomeCancelledOrder", parameters);

            return result.ToList();
        }
        public string GenerateInvoiceFileName(string orderNumber, string orderId)
        {
            string fileName = orderNumber.Replace("/", "-");

            try
            {
                var process = new Process();
                process.StartInfo.WorkingDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Invoice");
                process.StartInfo.FileName = Path.Combine(Directory.GetCurrentDirectory(), "wkhtmltopdf", "wkhtmltopdf.exe");

                process.StartInfo.Arguments = $"https://amwelllife.in/APP/Invoice/{orderId} {fileName}.pdf";
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                process.Start();
                process.WaitForExit();
            }
            catch
            {
                // handle/log later
            }

            return fileName;
        }
        public async Task<string> GetOrderEmailBody(string orderId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@OrderId", orderId);
            parameters.Add("@ActionMode", "ProductDetails");

            var dt = await _dapperRepository.GetDataTableAsync(
                "USP_GenerateInvoice",
                parameters
            );

            if (dt == null || dt.Rows.Count == 0)
                return string.Empty;

            return BuildOrderEmailBody(dt);
        }
        public string BuildOrderEmailBody(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
                return string.Empty;

            var products = new StringBuilder();

            foreach (DataRow row in dt.Rows)
            {
                products.Append(@"
            <tr>
                <td>
                    <div><b>Product Description:</b></div>
                    <div>" + row["ProductVariation"] + @"</div>
                    <div><b>Qty:</b> " + row["Quantity"] + @"</div>
                    <div><b>Total:</b> " + row["Total"] + @"</div>
                </td>
            </tr>
            <tr><td><hr/></td></tr>
        ");
            }

            var firstRow = dt.Rows[0];

            string invoiceURL = $"{_config["Invoice:PublicUrl"]}{firstRow["OrderNo"]}.pdf";
            string _templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Template", "Invoic.html");
            return EmailTemplateHelper.PopulateOrderNotificationEmail(
                _templatePath,
                products.ToString(),
                firstRow["FullName"]?.ToString(),
                firstRow["BillNo"]?.ToString(),
                "₹" + firstRow["GrandTotal"],
                firstRow["SponsorSite"]?.ToString(),
                firstRow["OrderNo"]?.ToString(),
                firstRow["ShippingAddress"]?.ToString(),
                firstRow["BilingAddress"]?.ToString(),
                "₹" + firstRow["SubTotal"],
                "₹" + firstRow["CGST"],
                "₹" + firstRow["SGST"],
                "₹" + firstRow["IGST"],
                firstRow["ShippingCost"]?.ToString(),
                "₹" + firstRow["CouponCodeDiscount"],
                "₹" + firstRow["GrandTotal"],
                firstRow["Company"]?.ToString(),
                invoiceURL
            );
        }
        public async Task<string> GetEmployeeEmailBody(string employeeId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@EmployeeId", employeeId);

            var dt = await _dapperRepository.GetDataTableAsync(
                "USP_SendEmployeeRegistrationEmail",
                parameters
            );

            if (dt == null || dt.Rows.Count == 0)
                return string.Empty;

            return BuildEmployeeEmailBody(dt);
        }
        public string BuildEmployeeEmailBody(DataTable dt)
        {
            var row = dt.Rows[0];

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Templates",
                "EmployeeRegistration.html"
            );

            string body = File.ReadAllText(templatePath);

            body = body.Replace("{FName}", row["CustomerFName"]?.ToString() ?? "");
            body = body.Replace("{URL}", row["URL"]?.ToString() ?? "");
            body = body.Replace("{Email}", row["EmailId"]?.ToString() ?? "");
            body = body.Replace("{Password}", row["Password"]?.ToString() ?? "");
            body = body.Replace("{Company}", row["CompanyAddress"]?.ToString() ?? "");

            return body;
        }
    }
}
