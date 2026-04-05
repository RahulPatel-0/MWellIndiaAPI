using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class PlaceOrderReqModel
    {
        public string ClientId { get; set; }
        public string AddressId { get; set; }
        public string PrivateNotes { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderType { get; set; }
        public DateTime? PODate { get; set; }
        public string OrderData { get; set; } // JSON / XML from frontend
        public string Status { get; set; }
        public int CurrencyId { get; set; }
        public string ActionMode { get; set; }
        public int EntryBy { get; set; }
    }
}
