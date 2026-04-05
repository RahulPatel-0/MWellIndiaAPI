using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class Credentials
    {

    }
    public class SmtpSettings
    {

        public string Host { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FromEmail { get; set; }
    }
    public class InvoiceSettings
    {
        public string WkhtmlPath { get; set; }
        public string InvoiceFolder { get; set; }
        public string InvoiceUrl { get; set; }
    }

}
