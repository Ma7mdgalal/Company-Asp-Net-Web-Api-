using System;

public class ValidationFilterAttribute : IActionFilter
{
    public ValidationFilterAttribute()
	{
	}
    public void OnActionExecuting(ActionExecutingContext context) { 
        var action = context.ActionDescriptor.ActionName;
        var controller = context.ActionDescriptor.ControllerName;
        var Params = context.ActionArguments
        .SingleOrDefault(x => x.Value.ToString().Contains("Dto")).Value;
        if (param is null)
        {
            context.Result = new BadRequestObjectResult($"Object is null. Controller: { controller }, action: { action}"); 
        return;
        }
        if (!context.ModelState.IsValid)
            context.Result = new UnprocessableEntityObjectResult(context.ModelState);
    }
    public void OnActionExecuted(ActionExecutedContext context) { }
}
