using QR.Common.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QR.Business.TestService
{
    public interface ITestService
    {
         Task<dynamic> GetDataAsync();
        Task<ServiceResult<dynamic>> sanjay();
    }
}
