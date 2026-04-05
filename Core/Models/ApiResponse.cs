using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class ApiResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
}
