using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PRN232.LMS.CourseService.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/semesters")]
[Produces("application/json", "application/xml")]
public class SemestersV2Controller : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
    public IActionResult Get()
    {
        return Ok(new
        {
            Version = "2.0",
            Message = "Semesters API V2"
        });
    }
}
