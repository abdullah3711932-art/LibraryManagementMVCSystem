using System.Data;
using System.Net;
using LibraryManagementMvc.Data;
using LibraryManagementMvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementMvc.Controllers;
public class AccountController(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn,
    LibraryDbContext db, IWebHostEnvironment environment) : Controller
{
    private bool LocalSetupAllowed() => environment.IsDevelopment()
        && HttpContext.Connection.RemoteIpAddress is IPAddress ip && IPAddress.IsLoopback(ip);

    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        if (LocalSetupAllowed() && !await users.Users.AnyAsync()) return RedirectToAction(nameof(Setup));
        return View(new LoginForm { ReturnUrl = returnUrl });
    }
    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Login(LoginForm form)
    {
        if (!ModelState.IsValid) return View(form);
        var result = await signIn.PasswordSignInAsync(form.UserName.Trim(), form.Password, form.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
            return Url.IsLocalUrl(form.ReturnUrl) ? LocalRedirect(form.ReturnUrl!) : RedirectToAction("Index", "Home");
        ModelState.AddModelError("", result.IsLockedOut ? "Too many failed attempts. Try again in 15 minutes." : "Username or password is incorrect.");
        return View(form);
    }
    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> Setup()
    {
        if (!LocalSetupAllowed() || await users.Users.AnyAsync()) return NotFound();
        return View(new SetupForm());
    }
    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Setup(SetupForm form)
    {
        if (!LocalSetupAllowed()) return NotFound();
        if (!ModelState.IsValid) return View(form);
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        // Serialize one-time setup across concurrent browser requests.
        await db.Database.ExecuteSqlRawAsync("DECLARE @result int; EXEC @result = sp_getapplock @Resource = 'LmsFirstAccount', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000; IF @result < 0 THROW 50001, 'Account setup is busy. Please retry.', 1;");
        if (await users.Users.AnyAsync()) return NotFound();
        var user = new IdentityUser { UserName = form.UserName.Trim(), Email = form.Email.Trim(), LockoutEnabled = true };
        var result = await users.CreateAsync(user, form.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(form);
        }
        await tx.CommitAsync();
        await signIn.SignInAsync(user, isPersistent: false);
        TempData["Success"] = "Your librarian account is ready. Welcome!";
        return RedirectToAction("Index", "Home");
    }
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
    [HttpGet] public IActionResult ChangePassword() => View(new ChangePasswordForm());
    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordForm form)
    {
        if (!ModelState.IsValid) return View(form);
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        var result = await users.ChangePasswordAsync(user, form.CurrentPassword, form.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(form);
        }
        await signIn.RefreshSignInAsync(user);
        TempData["Success"] = "Password changed.";
        return RedirectToAction("Index", "Home");
    }
}
