using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class CartReqModel
    {
        public string? ClientId { get; set; }
        public string? AddressId { get; set; }
        public string? Comment { get; set; }
        public string? CartId { get; set; }
        public string? Quantity { get; set; }
        public string? ProductId { get; set; }
        public string? ProductVariantId { get; set; }
    }
}
