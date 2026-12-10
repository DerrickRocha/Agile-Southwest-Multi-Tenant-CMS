using AgileSouthwestCMSAPI.Api.Middleware;
using AgileSouthwestCMSAPI.Api.Requests.Orders;
using AgileSouthwestCMSAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgileSouthwestCMSAPI.Api.Controllers.website;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Website]
public class WebsiteOrderController(IOrderService service): ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var result = await service.CreateOrder(request);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }
    
    public async Task<IActionResult> Get(int id)
    {
        var result = await service.GetOrder(id);
        return Ok(result);
    }
}
