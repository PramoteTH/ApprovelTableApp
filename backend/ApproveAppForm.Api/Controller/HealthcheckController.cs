using ApproveAppForm.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApproveAppForm.Controller
{
    public class HealthcheckController : ControllerBase
    {
        public HealthcheckController() { }
        [HttpGet("/healthcheck")]
        public HealthcheckResponse Healthcheck()
        {

            return new HealthcheckResponse()
            {
                status = "ok",
                message = "I am Happy :)"
            };
        }
    }
}
