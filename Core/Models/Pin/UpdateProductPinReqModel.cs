using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Pin
{
    public class UpdateProductPinReqModel
    {
        public int OrderId { get; set; }
        public DateTime PinDate { get; set; }
        public int EmployeeId { get; set; }
        public string PinData { get; set; }
        public decimal Discount { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal OrderAmount { get; set; }
        public int ShippingAddressId { get; set; }
        public int AllotedMemberId { get; set; }
        public int PaymentModeId { get; set; }
        public string PaymentRefNo { get; set; }
        public string Remarks { get; set; }
    }
}
