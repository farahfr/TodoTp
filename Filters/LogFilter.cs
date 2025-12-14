using Microsoft.AspNetCore.Mvc.Filters;
using System.IO;
using System;     

namespace TodoTp.Filters;

public class LogFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);
   
        var message = $"{DateTime.Now} - " +
                     $"{context.HttpContext.Session.GetString("User")} - " +
                     $"{context.RouteData.Values["controller"]} - " +
                     $"{context.RouteData.Values["action"]}";
        var logPath = Path.Combine("wwwroot", "logs","journal.txt");
        File.AppendAllText(logPath, message + Environment.NewLine);
    }
}