using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LaptopStore.Services;

namespace LaptopStore.Pages.Account;

public class LoginModel(UserStore users) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Vui lòng nhập mật khẩu."), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [BindProperty] public bool RememberMe { get; set; }

    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    public const string DemoEmail = "demo@laptopstore.vn";
    public const string DemoPassword = "12345678";

    // Điền sẵn tài khoản demo khi mở trang đăng nhập
    public void OnGet()
    {
        Email = DemoEmail;
        Password = DemoPassword;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = users.Validate(Email.Trim(), Password);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
            return Page();
        }

        await SignInAsync(HttpContext, user, RememberMe);
        TempData["Toast"] = "Đăng nhập thành công!";
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/");
    }

    public static Task SignInAsync(HttpContext http, AppUser user, bool persistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        return http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = persistent });
    }
}
