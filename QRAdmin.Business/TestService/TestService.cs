using QRAdmin.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRAdmin.Business.TestService
{
    public class TestService : ITestService
    {
        private readonly test d;

        public TestService(test s)
        {
            d = s;
            
        }
        public async Task<dynamic> GetDataAsync()
        {
          return await d.GetDataAsync(); 
        }
    }
}
