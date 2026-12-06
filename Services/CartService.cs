using System.Text.Json;
using LaptopStore.Models;

namespace LaptopStore.Services;

/// <summary>Giỏ hàng lưu trong Session (dạng JSON).</summary>
public class CartService(IHttpContextAccessor accessor)
{
    private const string CartKey = "Cart";
    private const string CouponKey = "Coupon";
    public const decimal FreeShipFrom = 10000000;
    public const decimal ShippingFee = 50000;

    public static readonly Dictionary<string, decimal> Coupons = new()
    {
        ["LAPTOP5"] = 0.05m,    // giảm 5%
        ["GIAM500K"] = 500000m, // giảm 500.000₫
    };

    private ISession Session => accessor.HttpContext!.Session;

    public List<CartItem> Items
    {
        get
        {
            var json = Session.GetString(CartKey);
            return json is null ? [] : JsonSerializer.Deserialize<List<CartItem>>(json) ?? [];
        }
        private set => Session.SetString(CartKey, JsonSerializer.Serialize(value));
    }

    public string? Coupon
    {
        get => Session.GetString(CouponKey);
        set { if (value is null) Session.Remove(CouponKey); else Session.SetString(CouponKey, value); }
    }

    public void Add(int productId)
    {
        var items = Items;
        var hit = items.FirstOrDefault(i => i.ProductId == productId);
        if (hit is null) items.Add(new CartItem { ProductId = productId, Quantity = 1 });
        else hit.Quantity++;
        Items = items;
    }

    public void ChangeQuantity(int index, int delta)
    {
        var items = Items;
        if (index < 0 || index >= items.Count) return;
        items[index].Quantity += delta;
        if (items[index].Quantity <= 0) items.RemoveAt(index);
        Items = items;
    }

    public void Remove(int index)
    {
        var items = Items;
        if (index < 0 || index >= items.Count) return;
        items.RemoveAt(index);
        Items = items;
    }

    public void Clear()
    {
        Session.Remove(CartKey);
        Session.Remove(CouponKey);
    }

    public List<CartLine> Lines() => Items
        .Select(i => (item: i, product: ProductRepository.Find(i.ProductId)))
        .Where(x => x.product is not null)
        .Select(x => new CartLine { Product = x.product!, Quantity = x.item.Quantity })
        .ToList();

    public CartTotals Totals()
    {
        var lines = Lines();
        var sub = lines.Sum(l => l.LineTotal);
        var coupon = Coupon;
        decimal disc = 0;
        if (coupon is not null && Coupons.TryGetValue(coupon, out var v))
            disc = v < 1 ? Math.Round(sub * v) : Math.Min(v, sub);
        var ship = sub == 0 || sub >= FreeShipFrom ? 0 : ShippingFee;
        return new CartTotals { SubTotal = sub, Discount = disc, Shipping = ship, Count = lines.Sum(l => l.Quantity), Coupon = disc > 0 ? coupon : null };
    }
}
