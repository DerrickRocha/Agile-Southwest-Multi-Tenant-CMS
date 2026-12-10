using AgileSouthwestCMSAPI.Api.Middleware;
using AgileSouthwestCMSAPI.Api.Requests.Products;
using AgileSouthwestCMSAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgileSouthwestCMSAPI.Api.Controllers.website;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[Website]
public class WebsiteProductsController(
    IProductsService productService
) : ControllerBase
{
    [HttpGet("featured")]
    public async Task<IActionResult> GetFeaturedProducts()
    {
        var query = new GetProductsQuery(Page:1, PageSize: 3);
        var featuredProducts = await productService.GetProducts(query);
        return Ok(featuredProducts);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetProducts(GetProductsQuery query)
    {
        var products = await productService.GetProducts(query);
        return Ok(products);
    }
    
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await productService.GetProduct(id);
        return Ok(result);
    }
}