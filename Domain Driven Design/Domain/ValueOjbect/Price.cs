namespace Domain_Driven_Design.Domain.ValueOjbect
{
    public record Price
    {
        public decimal Amount { get; init; }
        public Price(decimal amount)
        {

            if(amount < 0)
            {
                throw new ArgumentException("Price amount cannot be negative");
            }
            Amount = amount;
        }
    }
}
