using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Helpers
{
    public static class EmailTemplateHelper
    {
        public static string PopulateOrderNotificationEmail(
            string templatePath,
            string pDetails,
            string clientName,
            string invoiceNo,
            string orderTotal,
            string sponsorSiteName,
            string orderNo,
            string shippingAddress,
            string billingAddress,
            string subtotal,
            string cgst,
            string sgst,
            string igst,
            string shippingCharge,
            string ccd,
            string total,
            string company,
            string invoiceURL)
        {
            if (string.IsNullOrEmpty(templatePath) || !File.Exists(templatePath))
                return string.Empty;

            string body = File.ReadAllText(templatePath);

            body = body.Replace("{Products}", pDetails ?? "");
            body = body.Replace("{FName}", clientName ?? "");
            body = body.Replace("{InvoiceNo}", invoiceNo ?? "");
            body = body.Replace("{OrderTotal}", orderTotal ?? "");
            body = body.Replace("{SponsorSiteName}", sponsorSiteName ?? "");
            body = body.Replace("{OrderNo}", orderNo ?? "");
            body = body.Replace("{ShippingAddress}", shippingAddress ?? "");
            body = body.Replace("{BillingAddress}", billingAddress ?? "");

            body = body.Replace("{SubTotal}", subtotal ?? "");
            body = body.Replace("{CGST}", cgst ?? "");
            body = body.Replace("{SGST}", sgst ?? "");
            body = body.Replace("{IGST}", igst ?? "");
            body = body.Replace("{ShippingCharge}", shippingCharge ?? "");
            body = body.Replace("{CCD}", ccd ?? "");
            body = body.Replace("{Total}", total ?? "");
            body = body.Replace("{Company}", company ?? "");
            body = body.Replace("{invoiceURL}", invoiceURL ?? "");

            return body;
        }
    }
}
