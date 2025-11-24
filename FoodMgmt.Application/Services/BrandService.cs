using FoodMgmt.Application.Interface;
using FoodMgmt.Domain.Entity;
using FoodMgmt.Infracture.Context;


namespace FoodMgmt.Application.Services
{
    public class BrandService :IBrandService
    {
        private readonly AppBDContext _appDbContext;
        public BrandService(AppBDContext appBDContext)
        {
            _appDbContext=appBDContext;
        }

        public List<Brand> GetBrands()
        {
            var brands= _appDbContext.Brand.Where(b=>b.IsActive).ToList();
            return brands;
        }

        public int Create(Brand brand)
        {
           
            brand.CreatedBy = 1;
            brand.ModifiedBy = 1;
            brand.CreatedOn = DateTime.Now;
            brand.ModifiedOn = DateTime.Now;
            _appDbContext.Add(brand);
            var result= _appDbContext.SaveChanges();

            return result;

        }

        public Brand GetById(int brandId)
        {
            var brand = _appDbContext.Brand.Find(brandId);
            return brand;
        }

        public int Update(Brand brandDto)
        {
            var brand = _appDbContext.Brand.Find(brandDto.BrandId);

            if(brand==null)
            { return 0; }
            brand.BrandName = brandDto.BrandName;
           brand.DisplayName = brandDto.DisplayName;
           brand.Description = brandDto.Description;
           brand.IsActive = brandDto.IsActive;
           brand.ModifiedBy = 1;
           brand.ModifiedOn = DateTime.Now;

                _appDbContext.Update(brand);
            
            
            var result = _appDbContext.SaveChanges();

            return result;

        }
    }
}
