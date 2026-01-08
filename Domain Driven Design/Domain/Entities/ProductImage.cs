namespace Domain_Driven_Design.Domain.Entities
{
    public class ProductImage
    {

        public Guid Id { get; set; }

        public string ImageUrl { get; set; }

        public bool IsPrimary { get; set; }


        public ProductImage(string ImageUrl, bool IsPrimary)
        {
            if (string.IsNullOrWhiteSpace(ImageUrl))
            {
                throw new ArgumentException("Image URL cannot be null or empty", nameof(ImageUrl));
            }
            Id = Guid.NewGuid();
            this.ImageUrl = ImageUrl;
            this.IsPrimary = IsPrimary;
        }


        // tạo  mới ảnh
        public static ProductImage Create(string image, bool isMain)
        {
            return new ProductImage(image, isMain);
        }

    }
}
