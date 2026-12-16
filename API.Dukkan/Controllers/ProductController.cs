using Application.Dukkan2.Dtos;
using Application.Dukkan2.Services;
using Microsoft.AspNetCore.Mvc;



namespace API.Dukkan.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public async Task<ActionResult<ProductDto>> GetById(int Id)
        {
            var product = await _productService.GetByIdAsync(Id);
            return product is null ? NotFound() : Ok(product);
        }
    }
}
