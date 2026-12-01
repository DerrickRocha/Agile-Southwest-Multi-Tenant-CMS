using AgileSouthwestCMSAPI.Api.Middleware;
using AgileSouthwestCMSAPI.Api.Requests.Contact;
using AgileSouthwestCMSAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgileSouthwestCMSAPI.Api.Controllers.website;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Website]
public class ContactController(IContactService service): ControllerBase
{
    
    [HttpPost]
    public async Task<IActionResult> SubmitContactForm(SubmitContactFormRequest request)
    {
        await service.SubmitContactForm(request);
        return Ok();
    }
    
}