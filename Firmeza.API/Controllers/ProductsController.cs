using AutoMapper;
using Firmeza.Application.DTOs;
using Firmeza.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace Firmeza.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;
    private readonly IMapper _mapper;

    public ProductsController(ProductService productService, IMapper mapper)
    {
        _productService = productService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> Get()
    {
        var products = await _productService.GetProductsAsync();
        var dto = _mapper.Map<List<ProductDto>>(products);
        return Ok(dto);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null)
            return NotFound();

        return Ok(_mapper.Map<ProductDto>(product));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(ProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var product = new Firmeza.Domain.Entities.Product
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock
        };

        await _productService.CreateProductAsync(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            _mapper.Map<ProductDto>(product)
        );
    }
    

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, ProductDto dto)
    {
        if (id != dto.Id)
            return BadRequest("Id no coincide");

        var existing = await _productService.GetProductByIdAsync(id);
        if (existing == null)
            return NotFound();

        existing.Name = dto.Name;
        existing.Price = dto.Price;
        existing.Stock = dto.Stock;

        await _productService.UpdateProductAsync(existing);
        return NoContent();
    }
    
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await _productService.GetProductByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _productService.DeleteProductAsync(id);
        return NoContent();
    }


}