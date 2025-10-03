using Domain.IRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Microsoft.AspNetCore.Routing;

namespace Presentation.Authorizations
{
    public class RoleHandler : AuthorizationHandler<RoleRequirement>
    {
        private readonly IDailyTaskRepository _dailyTaskRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RoleHandler(IDailyTaskRepository dailyTaskRepository, IHttpContextAccessor httpContextAccessor, IRoleRepository roleRepository, IUserRoleRepository userRoleRepository)
        {
            _dailyTaskRepository = dailyTaskRepository;
            _httpContextAccessor = httpContextAccessor;
            _roleRepository = roleRepository;
            _userRoleRepository = userRoleRepository;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, RoleRequirement requirement)
        {
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return;

            int userId = int.Parse(userIdClaim.Value);
            var roles = await _userRoleRepository.GetUserRoles(userId);
            bool isAuthorized = false;
            foreach (var role in roles)
            {
                if (role.Role.Name == requirement.Role)
                {
                    isAuthorized = true; break;
                }
            }
            if (!isAuthorized)
            {
                throw new UnauthorizedAccessException();
            }
            context.Succeed(requirement);
            //var httpContext = _httpContextAccessor.HttpContext!;
            //if (httpContext.GetRouteData().Values.TryGetValue("id", out var taskIdObj) &&
            //    int.TryParse(taskIdObj?.ToString(), out int taskId))
            //{
            //    var task = await _dailyTaskRepository.GetById(taskId);
            //    if (task != null && task.UserId == userId)
            //    {
            //        context.Succeed(requirement);
            //    }
            //}
        }
    }
}
