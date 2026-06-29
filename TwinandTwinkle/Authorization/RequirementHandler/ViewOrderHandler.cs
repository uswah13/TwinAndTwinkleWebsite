using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using TwinandTwinkle.Authorization.Requirement;
using TwinandTwinkle.Data;
using TwinandTwinkle.Models;

public class ViewOrderHandler : AuthorizationHandler<ViewOrderRequirement, Order>
{
    private readonly UserManager<IdentityUser> _userManager;

    public ViewOrderHandler(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ViewOrderRequirement requirement,
        Order resource)
    {
        if (resource == null)
        {
            return Task.CompletedTask;
        }

        // Get current user ID
        var userId = _userManager.GetUserId(context.User);

        // Check if the user owns this order
        if (resource.UserId == userId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
