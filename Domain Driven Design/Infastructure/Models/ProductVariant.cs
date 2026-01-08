using System;
using System.Collections.Generic;

namespace Domain_Driven_Design.Infastructure.Models;

public partial class ProductVariant
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string VariantName { get; set; } = null!;

    public string VariantValue { get; set; } = null!;

    public decimal? Price { get; set; }

    public int Stock { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;
}
