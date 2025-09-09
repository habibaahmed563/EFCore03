using System;
using System.Collections.Generic;

namespace EFCore03.Data.Entity;

public partial class ProductsAboveAveragePrice
{
    public string ProductName { get; set; } = null!;

    public decimal? UnitPrice { get; set; }
}
