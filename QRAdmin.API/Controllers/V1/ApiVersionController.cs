using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QR.Business.TestService;

namespace QR.API.Controllers.V1
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiVersionController : ControllerBase
    {
        private readonly ITestService _testservice;

        public ApiVersionController(ITestService testService)
        {
            _testservice= testService;  

        }
        [HttpGet]
        [Route("Sanjay")]
         public async Task<IActionResult> actionResult()
        {
             return  Ok(await _testservice.sanjay());   
        }
    }
}
