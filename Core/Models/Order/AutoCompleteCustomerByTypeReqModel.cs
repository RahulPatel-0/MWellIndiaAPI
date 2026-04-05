using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class AutoCompleteCustomerByTypeReqModel
    {
        public string SearchText { get; set; }
        public string SearchType { get; set; }
    }
}
