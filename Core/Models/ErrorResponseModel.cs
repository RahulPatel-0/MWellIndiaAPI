using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public  class ErrorResponseModel
    {
       public string Code { get; set; }
       public string Message { get; set; }
       
       public string UserMessage { get; set; }
    }
}
