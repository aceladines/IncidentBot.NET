using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using wiin.DTOs;

namespace wiin.Controllers
{
    [Route("api/incident")]
    [ApiController]
    public class IncidentController : ControllerBase
    {
        // <summary>
        // Processes an incident request.
        // </summary>
        // <param name="incident">The incident request data.</param>
        // <returns>A response indicating the result of the processing.</returns>
        [HttpPost(Name = "ProcessIncident")]
        public IActionResult ProcessIncident([FromBody] StartIncidentWorkflowRequest incident)
        {
            Console.WriteLine($"Received incident with raw data: {incident.RawData}");

            return Ok(new { message = "Incident processed successfully", incident });
        }
    }
}
