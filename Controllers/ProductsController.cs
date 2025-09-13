using ApiNet.Models.Dtos;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiNet.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductsController(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    [HttpGet] //api/products
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetProducts()
    {
        var products = _productRepository.GetProducts();
        var productDtos = _mapper.Map<IEnumerable<ProductDto>>(products);
        return Ok(productDtos);
    }

    [HttpGet("{id:int}", Name = "GetProduct")] //api/products/1
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetProduct(int id)
    {
        var product = _productRepository.GetProductById(id);
        if (product == null)
        {
            return NotFound($"Product with Id = {id} not found");
        }
        var productDto = _mapper.Map<ProductDto>(product);
        return Ok(productDto);
    }

    [HttpPost] //api/products
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto createProductDto)
    {
        if (createProductDto == null || ModelState.IsValid == false)
        {
            return BadRequest(ModelState);
        }

        if (string.IsNullOrEmpty(createProductDto.Name))
        {
            return BadRequest("Product name is required.");
        }
        if (createProductDto.Price <= 0)
        {
            return BadRequest("Product price must be greater than zero.");
        }
        var product = await _productRepository.CreateProduct(createProductDto);
        var productDto = _mapper.Map<ProductDto>(product);
        return CreatedAtAction("GetProduct", new { id = productDto.Id }, productDto);
    }

    [HttpPut("{id:int}")] //api/products/1
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto updateProductDto)
    {
        if (updateProductDto == null || ModelState.IsValid == false)
        {
            return BadRequest(ModelState);
        }

        if (string.IsNullOrEmpty(updateProductDto.Name) && updateProductDto.Price == null)
        {
            return BadRequest("At least one field (Name or Price) must be provided for update.");
        }

        var product = await _productRepository.UpdateProduct(id, updateProductDto);
        if (product == null)
        {
            return NotFound($"Product with Id = {id} not found");
        }

        var productDto = _mapper.Map<ProductDto>(product);
        return Ok(productDto);
    }

    [HttpDelete("{id:int}")] //api/products/1
    [Authorize(Roles = "admin")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteProduct(int id)
    { 
        var result = await _productRepository.DeleteProduct(id);
        if (!result)
        {
            return NotFound($"Product with Id = {id} not found");
        }
        return Ok(new { message = "Product deleted successfully" });
    }
}