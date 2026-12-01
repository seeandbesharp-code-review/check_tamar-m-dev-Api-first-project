using entiti;
using Microsoft.AspNetCore.Mvc;
using service;
using DTOs;
using AutoMapper;
namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        ICategoryService categoryService;
        IMapper mapper;
        public CategoryController(ICategoryService categoryService, IMapper autoMapper)
        {
            this.categoryService = categoryService;
            this.mapper = autoMapper;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DtoCategoryPresentation>>> Get()
        {
            List<Category> categories = await categoryService.GetCategories();
            List<DtoCategoryPresentation> dtoCategories = mapper.Map<List<Category>,List<DtoCategoryPresentation>>(categories);
            if (dtoCategories != null)
            {
                return Ok(dtoCategories);
            }
            return NotFound();
        }
    }
}
