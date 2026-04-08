using HRManagerAPIwPostgerSQL.Entities.Role.Interface;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace HRManagerAPIwPostgerSQL.Entities.Role.Services
{
    public class RoleRequirement : IAuthorizationRequirement
    {
        public string Role1 { get; }
        public string Role2 { get; }

        public RoleRequirement(string role1, string role2)
        {
            Role1 = role1;
            Role2 = role2;
        }
    }
    public class RoleHandler : AuthorizationHandler<RoleRequirement>
    {
        private readonly IRoleService _roleService;

        public RoleHandler(IRoleService roleService)
        {
            _roleService = roleService;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, RoleRequirement requirement)
        {
            var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                context.Fail();
                return;
            }

            var userRole = await _roleService.GetUserRolesService(userId);

            if(requirement.Role1 == "superadmin" && userRole[0] == "superadmin"
                || requirement.Role1 == "superadmin" && requirement.Role2 == "admin" && (userRole[0] == "admin" || userRole[0] == "superadmin"))
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }
        }
    }
}
