using Core.Interfaces.Repositories;
using Core.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Infrastructure.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly IDapperRepository _dapperRepository;
        public MemberRepository(IDapperRepository dapperRepository)
        {
            _dapperRepository = dapperRepository;
        }
        public async Task<DataTable> AddProductToCart(CartReqModel request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ClientId", request.ClientId);
            parameters.Add("@ProductId", request.ProductId);
            parameters.Add("@PVDId", request.ProductVariantId);
            parameters.Add("@Quantity", request.Quantity);
            parameters.Add("@ActionMode", "AddToCart");
            return await _dapperRepository.QueryDataTableAsync("USP_AddToCartPINProduct", parameters);
        }

        public async Task<DataTable> GetCart(string clientId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ClientId", clientId);
            parameters.Add("@ActionMode", "GetCart");
            return await _dapperRepository.QueryDataTableAsync("USP_AddToCartPINProduct", parameters);
        }
        public async Task<DataTable> DeleteCartItem(string carId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CartId", carId);
            parameters.Add("@ActionMode", "Delete");
            return await _dapperRepository.QueryDataTableAsync("USP_AddToCartPINProduct", parameters);
        }
        public async Task<DataTable> UpdateCartItem(string CartId, string quantity)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CartId", CartId);
            parameters.Add("@Quantity", quantity);
            parameters.Add("@ActionMode", "UpdateCart");
            return await _dapperRepository.QueryDataTableAsync("USP_AddToCartPINProduct", parameters);
        }
        public async Task<DataTable> CreatePINOrder(CartReqModel request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@AllotedMemberId", request.ClientId);
            parameters.Add("@ShippingAddressId", request.AddressId);
            parameters.Add("@Remarks", request.Comment);
            return await _dapperRepository.QueryDataTableAsync("USP_PlaceMemberEPINOrder", parameters);
        }

        public async Task<DataTable> GetInvoiceData(string orderId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@OrderId", orderId);
            parameters.Add("@ActionMode", "ProductDetails");
            return await _dapperRepository.QueryDataTableAsync("USP_GenerateEPINInvoice", parameters);
        }
        public async Task<string> GetOrderProductDetails(string orderId, string billNo)
        {
            var dt = await GetInvoiceData(orderId);

            if (dt == null || dt.Rows.Count == 0)
                return "<p>No data found</p>";

            StringBuilder products = new StringBuilder();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var row = dt.Rows[i];

                products.Append($@"
                <tr>
                    <td>
                        <div><b>Product Description:</b></div>
                        <div>{i + 1}: {row["ProductVariation"]}</div>
                        <div><b>Qty:</b> {row["Quantity"]}</div>
                        <div><b>Total:</b> {row["Total"]}</div>
                    </td>
                </tr>
                <tr><td><hr/></td></tr>
            ");
            }

            string invoiceURL = $"https://yourdomain.com/APP/EPinInvoice/{billNo.Replace("/", "-")}.pdf";

            var firstRow = dt.Rows[0];

            return PopulateOrderNotificationEmail(
                products.ToString(),
                firstRow["FullName"].ToString(),
                firstRow["BillNo"].ToString(),
                "₹" + firstRow["GrandTotal"],
                firstRow["SponsorSite"].ToString(),
                firstRow["OrderNo"].ToString(),
                firstRow["ShippingAddress"].ToString(),
                firstRow["BilingAddress"].ToString(),
                "₹" + firstRow["SubTotal"],
                "₹" + firstRow["CGST"],
                "₹" + firstRow["SGST"],
                "₹" + firstRow["IGST"],
                firstRow["ShippingCost"].ToString(),
                "₹" + firstRow["CouponCodeDiscount"],
                "₹" + firstRow["GrandTotal"],
                firstRow["Company"].ToString(),
                invoiceURL
            );
        }
        private string PopulateOrderNotificationEmail(string products, string fullName, string billNo,
        string grandTotal, string sponsorSite, string orderNo, string shippingAddress, string billingAddress,
        string subTotal, string cgst, string sgst, string igst, string shippingCost, string discount,
        string finalTotal, string company, string invoiceUrl)
        {
            return $@"
            <h2>Order Confirmation</h2>
            <p>Hello {fullName},</p>
            <p>Your order <b>{orderNo}</b> has been placed.</p>
            <table>{products}</table>
            <p><b>Total:</b> {finalTotal}</p>
            <p><a href='{invoiceUrl}'>Download Invoice</a></p>
        ";
        }

        public async Task<DataTable> GetAutoReminderData(string clientId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ClientId", clientId);
            parameters.Add("@ActionMode", "GetReminderData");
            return await _dapperRepository.QueryDataTableAsync("USP_GetAutoRenewalEmailData", parameters);
        }

        public async Task<DataTable> GetAccountSuspensionData(string clientId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ClientId", clientId);
            parameters.Add("@ActionMode", "GetReminderData");
            return await _dapperRepository.QueryDataTableAsync("USP_GetAutoRenewalEmailData", parameters);
        }
        public async Task<DataTable> GetRenewalData(string orderId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@RenewalId", orderId);
            parameters.Add("@ActionMode", "GetRenewalData");
            return await _dapperRepository.QueryDataTableAsync("USP_GetAutoRenewalEmailData", parameters);
        }
        public async Task<string> GetRenewalEmailData(string orderId)
        {
           var dt=await GetRenewalData(orderId);
            if (dt == null || dt.Rows.Count == 0)
                return "<p>No data found</p>";
            var row = dt.Rows[0];
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "AutoRenewalEmail.html");
            string body=await File.ReadAllTextAsync(templatePath);
            body = body.Replace("{FullName}", row["FullName"].ToString())
                .Replace("{Username}", row["Username"].ToString())
                .Replace("{endDate}", row["EndDate"].ToString())
                .Replace("{hyperLink}", row["HyperLink"].ToString())
                .Replace("{Company}", row["Company"].ToString());

            return body;
        }
    }
}