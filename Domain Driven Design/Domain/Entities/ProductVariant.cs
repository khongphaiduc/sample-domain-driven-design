using Domain_Driven_Design.Domain.ValueOjbect;

namespace Domain_Driven_Design.Domain.Entities
{
    public class ProductVariant
    {
        public Guid Id { get; private set; }
        public Name Name { get; private set; }
        public Price ExtraPrice { get; private set; }

        public string VariantValue { get; set; } = null!;

        public ProductVariant(Name name, Price extraPrice, string VariantValue)
        {
            Name = name;
            ExtraPrice = extraPrice;
            this.VariantValue = VariantValue;
        }

        // tạo mới variant
        public static ProductVariant Create(Name name, Price extraPrice, string VariantValue)
        {
            return new ProductVariant(name, extraPrice, VariantValue);
        }

    }
}
