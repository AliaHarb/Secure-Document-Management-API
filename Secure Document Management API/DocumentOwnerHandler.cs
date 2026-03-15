using Microsoft.AspNetCore.Authorization;
using Secure_Document_Management_API;
using System.Security.Claims;

public class DocumentOwnerHandler : AuthorizationHandler<DocumentOwnerRequirement, int>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, DocumentOwnerRequirement requirement, int resourceOwnerId)
    {]
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

       
        var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

      
        if (userId == resourceOwnerId.ToString())
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}