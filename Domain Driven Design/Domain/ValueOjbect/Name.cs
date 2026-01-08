namespace Domain_Driven_Design.Domain.ValueOjbect
{
    public record Name
    {
        public string value { get; init; }

        public Name(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name cannot be empty.");
            }
            if (value.Length > 100)
            {
                throw new ArgumentException("Name cannot exceed 100 characters.");
            }
            this.value = value;
        }
    }
}
