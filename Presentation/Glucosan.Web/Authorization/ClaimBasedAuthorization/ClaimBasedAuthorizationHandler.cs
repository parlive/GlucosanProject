using System.Threading.Tasks;
using Glucosan.Core.Domain;
using Glucosan.Web.Authorization.ClaimBasedAuthorization.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Glucosan.Web.Authorization.ClaimBasedAuthorization
{
    public class ClaimBasedAuthorizationHandler : AuthorizationHandler<ClaimBasedAuthorizationRequirement>
    {
        private readonly SignInManager<GLUser> _signInManager;
        private readonly IClaimBasedAuthorizationUtilities _utilities;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClaimBasedAuthorizationHandler(SignInManager<GLUser> signInManager, IClaimBasedAuthorizationUtilities utilities, IHttpContextAccessor httpContextAccessor)
        {
            _signInManager = signInManager;
            _utilities = utilities;
            _httpContextAccessor = httpContextAccessor;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ClaimBasedAuthorizationRequirement requirement)
        {
            var claimToAuthorize = _utilities.GetClaimToAuthorize(_httpContextAccessor.HttpContext);

            if (string.IsNullOrWhiteSpace(claimToAuthorize))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            if (!_signInManager.IsSignedIn(context.User)) return Task.CompletedTask;
            
            if(context.User.HasClaim(ClaimStore.UserAccess, claimToAuthorize))
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}
