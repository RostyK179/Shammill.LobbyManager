using GameAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameAPI.Controllers;

[ApiController]
public class ServerController(AdministrationService administrationService) : Controller
{
    public AdministrationService _administrationService = administrationService;


    [HttpPost("/start-server")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult StartServer()
    {
        _administrationService.StartService();
        
        return Ok();
    }
}