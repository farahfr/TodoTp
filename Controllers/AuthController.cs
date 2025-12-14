using Microsoft.AspNetCore.Mvc;
using TodoTp.Filters;
public class AuthController : Controller
{
    [ThemeFilter]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string login)
    {
        HttpContext.Session.SetString("User", login);
        return RedirectToAction("Index", "Todos");
    }
    public IActionResult SwitchTheme()
    {
        var currentTheme = HttpContext.Session.GetString("Theme") ?? "light";
        var newTheme = currentTheme == "dark" ? "light" : "dark";

        HttpContext.Session.SetString("Theme", newTheme);
        return RedirectToAction("Login");
    }
}