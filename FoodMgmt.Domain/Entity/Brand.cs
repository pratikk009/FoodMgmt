

namespace FoodMgmt.Domain.Entity
{
    public class Brand : BaseAuditEntity
    {
        public int BrandId { get; set; }

        public string BrandName { get; set; }

        public string DisplayName { get; set; }

        public string? Description { get; set; }
    }
}
