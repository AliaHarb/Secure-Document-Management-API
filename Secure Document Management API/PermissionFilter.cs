using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class PermissionFilter : IAuthorizationFilter
{
    private readonly string _permission;

    public PermissionFilter(string permission)
    {
        _permission = permission;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
       
        if (!context.HttpContext.User.Identity.IsAuthenticated)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

     
        var hasPermission = context.HttpContext.User.Claims
            .Any(c => c.Type == "Permission" && c.Value == _permission);

        if (!hasPermission)
        {
          //403
            context.Result = new ForbidResult();
        }
    }
}