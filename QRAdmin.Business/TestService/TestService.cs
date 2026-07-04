using QR.Common.Common;
using QR.Data.Repository;
using QR.Data.Repository.Example;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QR.Business.TestService
{
    public class TestService : ITestService
    {
        private readonly test d;
        private readonly IExample _Example;

        public TestService(test s,IExample example)
        {
            d = s;
            _Example=example;   
            
        }
        public async Task<dynamic> GetDataAsync()
        {
          return await d.GetDataAsync(); 
        }

        public async Task<ServiceResult<dynamic>> sanjay()
        {
            
            var res= await _Example.Sanjay(); 
            return  ServiceResult<dynamic>.Result(res, res.Data);   
        }
    }
}
