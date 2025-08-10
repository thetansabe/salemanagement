using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Counter.Helper
{
    public class StatusResponse
    {
        public int StatusCode { get; set; }

        public string Module { get; set; }

        public string Message { get; set; }

        public string Detail { get; set; }
    }
}
