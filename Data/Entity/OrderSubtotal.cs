using System;
using System.Collections.Generic;

namespace EFCore03.Data.Entity;

public partial class OrderSubtotal
{
    public int OrderId { get; set; }

    public decimal? Subtotal { get; set; }
}
