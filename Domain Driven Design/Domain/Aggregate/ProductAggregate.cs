using Domain_Driven_Design.Domain.Entities;
using Domain_Driven_Design.Domain.ValueOjbect;

namespace Domain_Driven_Design.Domain.Aggregate
{
    public class ProductAggregate   // Aggregate Root là nơi quản lý các Entity và Value Object liên quan đến sản phẩm
    {

        public Guid IdProduct { get; private set; }   // bắt buộc phải set private để tránh việc thay đổi trực tiếp từ bên ngoài Aggregate

        public Name NameProduct { get; private set; }

        public Price PriceProduct { get; private set; }


        public bool IsAvailable { get; private set; }


        // ảnh của product (các entity)
        private readonly List<ProductImage> _image = new();         // danh sách ảnh sản phẩm, chỉ có Aggregate Root mới được phép quản lý trực tiếp
        public IReadOnlyCollection<ProductImage> Images => _image;  // chỉ expose ra dưới dạng ReadOnly để tránh việc thay đổi trực tiếp từ bên ngoài Aggregate




        // variant của product
        private readonly List<ProductVariant> _variants = new();         // danh sách variant sản phẩm, chỉ có Aggregate Root mới được phép quản lý trực tiếp
        public IReadOnlyCollection<ProductVariant> Variants => _variants;  // chỉ expose ra dưới dạng ReadOnly để tránh việc thay đổi trực tiếp từ bên ngoài Aggregate

        private ProductAggregate() { }   // set private constructor tránh việc tạo đối tượng trực tiếp từ bên ngoài

        // Factory Method
        public static ProductAggregate CreatNewProduct(Name name, Price price)   // để tạo mới một sản phẩm bắt buộc phải thông qua Factory Method này
        {                                                                // đảm bảo các quy tắc nghiệp vụ được tuân thủ khi tạo mới sản phẩm
            return new ProductAggregate
            {
                IdProduct = Guid.NewGuid(), // Tự sinh ID, client không cần lo
                NameProduct = name,
                PriceProduct = price,
                IsAvailable = true    // Trạng thái mặc định khi mới tạo
            };
        }



        public void ChangeName(Name newName)   // phương thức để thay đổi tên sản phẩm
        {
            NameProduct = newName;
        }


        public void UpdatePrice(Price newPrice)   // phương thức để cập nhật giá sản phẩm
        {
            PriceProduct = newPrice;
        }

        public void MarkAsUnavailable()   // phương thức để đánh dấu sản phẩm là không còn sẵn có
        {
            IsAvailable = false;
        }


        public void AddImage(ProductImage image)   // phương thức để thêm ảnh sản phẩm
        {
            if (image == null)
            {
                throw new ArgumentNullException(nameof(image), "Image cannot be null");
            }
            _image.Add(image);
        }


        public void AddVariant(ProductVariant variant)   // phương thức để thêm variant sản phẩm
        {
            if (variant == null)
            {
                throw new ArgumentNullException(nameof(variant), "Variant cannot be null");
            }
            _variants.Add(variant);
        }
    }
}
