using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Pin
{
    public class UpdateProductPinResModel
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string UserMessage { get; set; }

        public List<UpdateProductPinData> Data { get; set; }
    }

    public class UpdateProductPinData
    {
        public string Status { get; set; }
        public string OrderId { get; set; }
        public string Remarks { get; set; }
    }
}
