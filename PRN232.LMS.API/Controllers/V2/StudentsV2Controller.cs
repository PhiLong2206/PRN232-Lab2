using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;

namespace PRN232.LMS.API.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/students")]
[Produces("application/json", "application/xml")]
[Authorize]
public class StudentsV2Controller : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsV2Controller(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
    public async Task<IActionResult> GetAll()
    {
        return Ok(new
        {
            Version = "2.0",
            Message = "Students API V2",
            Time = DateTime.Now
        });
    }
}