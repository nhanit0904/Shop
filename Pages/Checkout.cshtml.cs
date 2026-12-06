using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LaptopStore.Models;
using LaptopStore.Services;

namespace LaptopStore.Pages;

// Trang này yêu cầu đăng nhập (cấu hình trong Program.cs: AuthorizePage("/Checkout"))
public class CheckoutModel(CartService cart) : PageModel
{
    public static readonly (string Value, string Label, string Desc)[] PaymentMethods =
    [
        ("bank", "Chuyển khoản ngân hàng", "Chuyển khoản trước khi giao"),
        ("cod", "Thanh toán khi nhận hàng (COD)", "Trả tiền mặt cho nhân viên giao hàng"),
    ];
    public static readonly string[] Cities = ["Hà Nội", "TP. Hồ Chí Minh", "Đà Nẵng", "Cần Thơ", "Khác"];

    [BindProperty] public CheckoutInput Input { get; set; } = new();

    public List<CartLine> Lines { get; private set; } = [];
    public CartTotals Totals { get; private set; } = new();

    public IActionResult OnGet()
    {
        if (!Load()) return RedirectToPage("/Cart");
        Input.FullName = User.Identity?.Name ?? "";
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!Load()) return RedirectToPage("/Cart");

        if (!PaymentMethods.Any(m => m.Value == Input.PaymentMethod))
            ModelState.AddModelError("Input.PaymentMethod", "Chọn phương thức thanh toán.");

        if (!ModelState.IsValid) return Page();

        // Demo: không có giao dịch thật – tạo mã đơn và xóa giỏ
        TempData["OrderCode"] = "LT-" + Random.Shared.Next(100000, 999999);
        TempData["OrderTotal"] = Totals.Total.Vnd();
        TempData["OrderPayment"] = PaymentMethods.First(m => m.Value == Input.PaymentMethod).Label;
        cart.Clear();
        return RedirectToPage("/OrderSuccess");
    }

    private bool Load()
    {
        Lines = cart.Lines();
        Totals = cart.Totals();
        return Lines.Count > 0;
    }
}

public class CheckoutInput
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ (vd: 0912345678).")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
    [Display(Name = "Địa chỉ")]
    public string Address { get; set; } = "";

    public string City { get; set; } = "Hà Nội";
    public string? Note { get; set; }

    public string PaymentMethod { get; set; } = "cod";
}
