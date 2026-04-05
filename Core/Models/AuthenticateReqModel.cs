using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class AuthenticateReqModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Token { get; set; }
    }
}
