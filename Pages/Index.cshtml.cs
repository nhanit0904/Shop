using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LaptopStore.Models;
using LaptopStore.Services;

namespace LaptopStore.Pages;

public class IndexModel(CartService cart) : PageModel
{
    // ---- Tham số lọc / tìm kiếm / sắp xếp (lấy từ query string) ----
    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    [BindProperty(SupportsGet = true)] public string Sort { get; set; } = "rating";
    [BindProperty(SupportsGet = true)] public List<string> Brands { get; set; } = [];
    [BindProperty(SupportsGet = true)] public string Category { get; set; } = "all";
    [BindProperty(SupportsGet = true)] public string Price { get; set; } = "all";
    [BindProperty(SupportsGet = true)] public int? Ram { get; set; }

    public List<Product> Products { get; private set; } = [];

    public static readonly (string Value, string Label)[] SortOptions =
        [("rating", "Đánh giá cao"), ("desc", "Giá: cao → thấp"), ("asc", "Giá: thấp → cao")];
    public static readonly (string Value, string Label)[] CategoryOptions =
        [("all", "Tất cả"), ("Gaming", "Gaming"), ("Văn phòng", "Văn phòng"), ("Đồ họa", "Đồ họa"), ("Mỏng nhẹ", "Mỏng nhẹ")];
    public static readonly (string Value, string Label)[] PriceOptions =
        [("all", "Tất cả mức giá"), ("lt", "Dưới 20 triệu"), ("mid", "20 – 35 triệu"), ("gt", "Trên 35 triệu")];
    public static readonly int[] RamOptions = [8, 16, 24, 32];   // lọc "RAM từ X GB"

    public void OnGet()
    {
        IEnumerable<Product> q = ProductRepository.All;

        // Tìm kiếm theo tên, thương hiệu, nhu cầu, CPU, card đồ họa
        if (!string.IsNullOrWhiteSpace(Q))
        {
            var kw = Q.Trim();
            q = q.Where(p => $"{p.Name} {p.Brand} {p.Category} {p.Cpu} {p.Gpu}".Contains(kw, StringComparison.CurrentCultureIgnoreCase));
        }

        // Bộ lọc
        if (Brands.Count > 0) q = q.Where(p => Brands.Contains(p.Brand));
        if (Category != "all") q = q.Where(p => p.Category == Category);
        q = Price switch
        {
            "lt" => q.Where(p => p.Price < 20000000),
            "mid" => q.Where(p => p.Price >= 20000000 && p.Price <= 35000000),
            "gt" => q.Where(p => p.Price > 35000000),
            _ => q
        };
        if (Ram is not null) q = q.Where(p => p.Ram >= Ram.Value);

        // Sắp xếp
        q = Sort switch
        {
            "asc" => q.OrderBy(p => p.Price),
            "desc" => q.OrderByDescending(p => p.Price),
            _ => q.OrderByDescending(p => p.Rating).ThenBy(p => p.Popularity) // "rating" (mặc định)
        };

        Products = q.ToList();
    }

    // Thêm vào giỏ: POST từ form trên từng thẻ sản phẩm
    public IActionResult OnPostAdd(int id, string? returnUrl)
    {
        var product = ProductRepository.Find(id);
        if (product is null) return NotFound();

        cart.Add(id);
        TempData["Toast"] = $"Đã thêm {product.Name} vào giỏ";

        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToPage();
    }
}
