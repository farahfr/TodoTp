using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
namespace TodoTp.Filters;
public class AuthFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);

        if (context.HttpContext.Session.GetString("User") == null)
        {
            context.Result = new RedirectToActionResult("Login", "Auth", null);
        }
    }
}