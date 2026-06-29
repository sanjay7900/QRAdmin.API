using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRAdmin.Business.TestService
{
    public interface ITestService
    {
         Task<dynamic> GetDataAsync();
    }
}
