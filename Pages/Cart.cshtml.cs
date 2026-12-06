using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LaptopStore.Models;
using LaptopStore.Services;

namespace LaptopStore.Pages;

public class CartModel(CartService cart) : PageModel
{
    public List<CartLine> Lines { get; private set; } = [];
    public CartTotals Totals { get; private set; } = new();
    [TempData] public string? CouponMessage { get; set; }
    [TempData] public bool CouponOk { get; set; }

    public void OnGet()
    {
        Lines = cart.Lines();
        Totals = cart.Totals();
    }

    public IActionResult OnPostQuantity(int index, int delta)
    {
        cart.ChangeQuantity(index, delta);
        return RedirectToPage();
    }

    public IActionResult OnPostRemove(int index)
    {
        cart.Remove(index);
        TempData["Toast"] = "Đã xóa sản phẩm khỏi giỏ";
        return RedirectToPage();
    }

    public IActionResult OnPostCoupon(string? code)
    {
        code = code?.Trim().ToUpperInvariant();
        if (!string.IsNullOrEmpty(code) && CartService.Coupons.ContainsKey(code))
        {
            cart.Coupon = code;
            CouponOk = true;
            CouponMessage = "Đã áp dụng mã " + code;
        }
        else
        {
            cart.Coupon = null;
            CouponOk = false;
            CouponMessage = string.IsNullOrEmpty(code) ? null : "Mã không hợp lệ";
        }
        return RedirectToPage();
    }
}
