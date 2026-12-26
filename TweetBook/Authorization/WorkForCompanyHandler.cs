using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TweetBook.Authorization
{
    public class WorkForCompanyHandler : AuthorizationHandler<WorkForCompanyRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, WorkForCompanyRequirement requirement)
        {

            var userEmailAddress = context.User?.FindFirstValue(claimType: ClaimTypes.Email) ?? string.Empty;
            
            if (userEmailAddress.EndsWith(requirement.DomainName))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            context.Fail();
            return Task.CompletedTask;
        }
    }
}
