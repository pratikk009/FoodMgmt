using FoodMgmt.Application.Interface;
using FoodMgmt.Domain.Entity;
using FoodMgmt.Infracture.Context;
using Microsoft.EntityFrameworkCore;


namespace FoodMgmt.Application.Services
{
    public class ProductService :IProductService
    {
        private readonly AppBDContext _appDbContext;

        public ProductService(AppBDContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public List<Product> GetProducts()
        {
            var products = _appDbContext.Product.Include(p => p.Brand).Where(p => p.IsActive==true).OrderBy(p=>p.CreatedOn).ToList();

            return products;

        }
    }
}
