using Domain_Driven_Design.Application.DTOS;
using Domain_Driven_Design.Application.Interface;
using Domain_Driven_Design.Domain.Aggregate;
using Domain_Driven_Design.Domain.Entities;
using Domain_Driven_Design.Domain.Interface;
using Domain_Driven_Design.Domain.ValueOjbect;

namespace Domain_Driven_Design.Infastructure.Repositoties
{
    public class CreateNewProduct : ICreateNewProduct
    {
        private readonly IProductRepository _Iproduct;

        public CreateNewProduct(IProductRepository productRepository)
        {
            _Iproduct = productRepository;
        }

        public void Handle(RequestNewProducts request)
        {
            // tạo product
            var product = ProductAggregate.CreatNewProduct(new Name(request.Name), new Price(request.Price));


            // thêm ảnh của product
            foreach (var image in request.Images)
            {
                product.AddImage(ProductImage.Create(image.ImageUrl, false));
            }

            // thêm variant của product
            foreach (var variant in request.Variants)
            {
                product.AddVariant(ProductVariant.Create(variant.Name, new Price(request.Price),variant.VariantValue));
            }

            _Iproduct.Add(product);

        }
    }
}
