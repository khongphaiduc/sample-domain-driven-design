namespace Domain_Driven_Design.Domain.ValueOjbect
{
    public record Number
    {

       public int Value { get; init; }

        public Number(int value)
        {
            if (value < 0)
            {
                throw new ArgumentException("Number cannot be negative", nameof(value));
            }

            Value = value;
        }



    }
}
