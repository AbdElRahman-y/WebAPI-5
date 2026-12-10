using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

// Action filter: returns a uniform 400 response when the model is invalid
public class ValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ModelState.IsValid) return;
        var errors = context.ModelState
            .Where(x => x.Value!.Errors.Count > 0)
            .ToDictionary(x => x.Key, x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
        context.Result = new BadRequestObjectResult(ApiResponse<object>.Fail("Validation failed", errors));
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
