using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LaptopStore.Services;

namespace LaptopStore.Pages.Account;

public class RegisterModel(UserStore users) : PageModel
{
    [BindProperty] public RegisterInput Input { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!Input.Agree) ModelState.AddModelError("Input.Agree", "Bạn cần đồng ý với Điều khoản sử dụng.");
        if (!ModelState.IsValid) return Page();

        if (!users.Register(Input.Email.Trim(), Input.FullName.Trim(), Input.Password))
        {
            ModelState.AddModelError("Input.Email", "Email này đã được đăng ký.");
            return Page();
        }

        var user = users.Validate(Input.Email.Trim(), Input.Password)!;
        await LoginModel.SignInAsync(HttpContext, user, false);
        TempData["Toast"] = "Tạo tài khoản thành công!";
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/");
    }
}

public class RegisterInput
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu."), MinLength(8, ErrorMessage = "Mật khẩu cần tối thiểu 8 ký tự."), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Compare(nameof(Password), ErrorMessage = "Mật khẩu nhập lại không khớp."), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";

    public bool Agree { get; set; }
}
