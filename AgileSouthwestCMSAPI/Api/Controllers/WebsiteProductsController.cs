using AgileSouthwestCMSAPI.Api.Middleware;
using AgileSouthwestCMSAPI.Api.Requests.Products;
using AgileSouthwestCMSAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgileSouthwestCMSAPI.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[SkipAuthentication]
public class WebsiteProductsController(
    IProductsService productService
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetFeaturedProducts()
    {
        var query = new GetProductsQuery();
        var featuredProducts = await productService.GetProducts(query);
        return Ok(featuredProducts);
    }
}