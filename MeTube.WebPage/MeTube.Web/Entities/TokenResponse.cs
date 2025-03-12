using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeTube.Web.Entities
{
    public class TokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public int ExpiryDate { get; set; } = 0;
    }
}
