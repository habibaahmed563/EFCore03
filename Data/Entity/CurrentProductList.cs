using System;
using System.Collections.Generic;

namespace EFCore03.Data.Entity;

public partial class CurrentProductList
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;
}
