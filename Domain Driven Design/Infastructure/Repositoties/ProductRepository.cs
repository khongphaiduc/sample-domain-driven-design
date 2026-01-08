using Domain_Driven_Design.Domain.Aggregate;
using Domain_Driven_Design.Domain.Interface;
using Domain_Driven_Design.Domain.ValueOjbect;
using Domain_Driven_Design.Infastructure.DbcontextTemparary;

namespace Domain_Driven_Design.Infastructure.Repositoties
{
    public class ProductRepository : IProductRepository
    {
        private readonly DomainDrivenDesinContext _db;

        public ProductRepository(DomainDrivenDesinContext domainDrivenDesinContext)
        {
            _db = domainDrivenDesinContext;
        }

        // thêm product
        public async Task Add(ProductAggregate product)
        {
            var productTable = new Models.Product
            {
                Id = product.IdProduct, 
                Name = product.NameProduct.value,
                Price = product.PriceProduct.Amount,
                IsActive = product.IsAvailable,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,

                ProductImages = product.Images.Select(s => new Models.ProductImage()
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.IdProduct,
                    ImageUrl = s.ImageUrl,
                    IsMain = s.IsPrimary,
                    CreatedAt = DateTime.UtcNow

                }).ToList(),

                ProductVariants = product.Variants.Select(s => new Models.ProductVariant()
                {

                    Id = Guid.NewGuid(),
                    ProductId = product.IdProduct,
                    VariantName = s.Name.value,
                    VariantValue = s.VariantValue,
                    Price = s.ExtraPrice.Amount,
                    Stock = 100,
                    IsActive = true,

                }).ToList()

            };
            await _db.AddAsync(productTable);
            await _db.SaveChangesAsync();
        }
    }
}
