using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace TodoTp.Filters;
public class ThemeFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);

        var theme = context.HttpContext.Session.GetString("Theme") ?? "light";

        var controller = context.Controller as Controller;
        controller.ViewBag.Theme = theme;

        context.HttpContext.Items["Theme"] = theme;
    }
}