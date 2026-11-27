using AgileSouthwestCMSAPI.Api.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace AgileSouthwestCMSAPI.Api.Controllers.website;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
//[SkipAuthentication]
public class WebsiteProductsController: ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetFeaturedProducts()
    {
        return await Task.FromResult(Ok());
    }
}