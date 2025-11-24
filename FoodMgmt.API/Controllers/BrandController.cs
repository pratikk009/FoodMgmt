using FoodMgmt.Application.Interface;
using FoodMgmt.Domain.Entity;
using FoodMgmt.Infracture.Context;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FoodMgmt.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private  IBrandService _brandService;
        public BrandController(IBrandService brandService)
        {
            _brandService=brandService;
        }
        [HttpGet("GetAllBrands")]
        public ActionResult GetAllBrands()
        {
            return Ok(_brandService.GetBrands());
        }

        [HttpPost]
        public ActionResult Create (Brand brand)
        {
            return Ok(_brandService.Create(brand));
        }

        [HttpGet("GetById/{brandId}")]

        public ActionResult GetById(int brandId)
        {
            return Ok( _brandService.GetById(brandId));
        }

        [HttpPut("Update")]
        public ActionResult Update(Brand brand)
        {
            

            return Ok(_brandService.Update(brand));
        }
    }
}
