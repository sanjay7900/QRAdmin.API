using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QR.Common.Common
{
    public class ResultStatus
    {
        public int StatusCode { get; set; }

        public string? Message { get; set; }

        public bool? IsSuccess { get; set; }
    }
}
