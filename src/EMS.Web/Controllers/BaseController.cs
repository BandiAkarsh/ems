using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EMS.Web.Controllers;

public class BaseController : Controller
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);
        ViewData["UserName"] = User.Identity?.Name;
        ViewData["UserRole"] = User.IsInRole("Admin") ? "Admin" : 
                          User.IsInRole("Manager") ? "Manager" : "Employee";
    }
}