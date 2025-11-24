

namespace FoodMgmt.Domain.Entity
{
    public class Product : BaseAuditEntity
    {
        public int ProductId { get; set; }

        public int BrandId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductDescription { get; set; }= string.Empty;


        //Most important line to access Brand from Product
        public Brand Brand { get; set; }

    }
}
