using FoodMgmt.Domain.Entity;

namespace FoodMgmt.Application.Interface
{
    public interface IBrandService
    {
         List<Brand> GetBrands();

        int Create (Brand brand);

        Brand GetById(int brandId);
        
        int Update(Brand brandDto);
    }
}
