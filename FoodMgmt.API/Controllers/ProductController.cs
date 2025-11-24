using FoodMgmt.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodMgmt.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private IProductService _prouctService;
        public ProductController(IProductService productService)
        {
            _prouctService = productService;
        }

        [HttpGet("GetAllProducts")]
        public IActionResult Get()
        {
            return Ok(_prouctService.GetProducts());

        }

    }
}
