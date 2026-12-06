namespace LaptopStore.Models;

public class Product
{
    public int Id { get; set; }
    public string Brand { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";   // Gaming | Văn phòng | Đồ họa | Mỏng nhẹ
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }

    // Thông số kỹ thuật
    public string Cpu { get; set; } = "";
    public int Ram { get; set; }                 // GB
    public string Storage { get; set; } = "";    // vd: "SSD 512GB"
    public string Screen { get; set; } = "";     // vd: "14\" FHD IPS"
    public string Gpu { get; set; } = "";
    public double Weight { get; set; }           // kg

    public double Rating { get; set; }
    public bool IsNew { get; set; }
    public int Popularity { get; set; }          // số nhỏ = phổ biến hơn
    public string Image { get; set; } = "";
    public string Background { get; set; } = "#eef0f3";

    public int DiscountPercent => OldPrice is > 0 ? (int)Math.Round((1 - Price / OldPrice.Value) * 100) : 0;
}

public class CartItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CartLine
{
    public required Product Product { get; init; }
    public int Quantity { get; init; }
    public decimal LineTotal => Product.Price * Quantity;
}

public class CartTotals
{
    public decimal SubTotal { get; init; }
    public decimal Discount { get; init; }
    public decimal Shipping { get; init; }
    public decimal Total => SubTotal - Discount + Shipping;
    public int Count { get; init; }
    public string? Coupon { get; init; }
}
