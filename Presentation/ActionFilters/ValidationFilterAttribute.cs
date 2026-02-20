using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq;
using System.Reflection;
using System.Reflection.PortableExecutable;

public class ValidationFilterAttribute : IActionFilter
{
    public ValidationFilterAttribute()
	{
	}
    public void OnActionExecuting(ActionExecutingContext context) { 
        var action = context.RouteData.Values["action"];
        var controller = context.RouteData.Values["controller"];
        var Params = context.ActionArguments
        .SingleOrDefault(x => x.Value.ToString().Contains("Dto")).Value;
        if (Params is null)
        {
            context.Result = new BadRequestObjectResult($"Object is null. Controller: { controller }, action: { action}"); 
        return;
        }
        if (!context.ModelState.IsValid)
            context.Result = new UnprocessableEntityObjectResult(context.ModelState);
    }
    public void OnActionExecuted(ActionExecutedContext context) { }
}
