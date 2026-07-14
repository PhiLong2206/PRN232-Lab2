using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PRN232.LMS.CourseService.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/enrollments")]
[Produces("application/json", "application/xml")]
public class EnrollmentsV2Controller : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
    public IActionResult Get()
    {
        return Ok(new
        {
            Version = "2.0",
            Message = "Enrollments API V2"
        });
    }
}
