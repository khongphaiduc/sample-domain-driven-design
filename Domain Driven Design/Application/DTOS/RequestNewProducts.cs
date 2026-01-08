using Domain_Driven_Design.Domain.Entities;

namespace Domain_Driven_Design.Application.DTOS
{
    public class RequestNewProducts
    {
        public string Name { get; set; } = null!;

        //public Guid CategoryId { get; set; }                   // nếu có loại thì gửi thêm loại 
        public decimal Price { get; set; }

        public List<ProductImage> Images { get; set; } = [];
        public List<ProductVariant> Variants { get; set; } = [];

    }
}
