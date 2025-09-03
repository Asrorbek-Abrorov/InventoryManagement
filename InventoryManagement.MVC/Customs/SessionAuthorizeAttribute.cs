using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InventoryManagement.MVC.Customs;

public class SessionAuthorizeAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session;
        var authToken = session.GetString("AuthToken");

        if (string.IsNullOrEmpty(authToken))
        {
            context.Result = new RedirectToActionResult("Login", "Auth", null);
        }
    }
}