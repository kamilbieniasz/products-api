using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Products.Interfaces;
using Products.Models;

namespace Products.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public ActionResult Update([FromRoute] int id, [FromBody] UpdateProductDto productDto)
    {
        _productService.Update(id, productDto);
        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public ActionResult Delete([FromRoute] int id)
    {
        _productService.Delete(id);
        return NoContent();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public ActionResult Create([FromBody] CreateProductDto productDto)
    {
        var id = _productService.Create(productDto);

        return Created($"/api/products/{id}", productDto);
    }

    [HttpGet]
    [AllowAnonymous]
    public ActionResult<IEnumerable<ProductDto>> GetAll([FromQuery] ProductsQuery? query)
    {
        var products = _productService.GetAll(query);
        return Ok(products);
    }
    
    [HttpGet("{id}")]
    [AllowAnonymous]
    public ActionResult<ProductDto> GetById([FromRoute] int id)
    {
        var product = _productService.GetById(id);
        return Ok(product);
    }
}