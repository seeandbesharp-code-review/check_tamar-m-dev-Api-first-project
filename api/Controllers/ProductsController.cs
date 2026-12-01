using entiti;
using service;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using DTOs;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : Controller
    {
        IProductService productService;
        IMapper mapper;
        public ProductsController(IProductService productService, IMapper mapper)
        {
            this.productService = productService;
            this.mapper = mapper;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<List<DtoProductPresentation>>> Get([FromQuery] string? description, [FromQuery] int minPrice, [FromQuery] int maxPrice, [FromQuery] int[] categoryIds , [FromQuery] int position = 1, [FromQuery] int skip = 8)
        {
            var (products, total) = await productService.GetProducts(description,minPrice,maxPrice,categoryIds,position,skip);
            List<DtoProductPresentation> dtoProducts = mapper.Map<List<Product>, List<DtoProductPresentation>>(products);
            if (dtoProducts != null)
            {
                return Ok(dtoProducts);
            }
            return NotFound();
        }
    }
}
