using test.AllServices.UserService.Infrastructure.Data.Config;
using Microsoft.AspNetCore.Authorization;
using test.AllServices.UserService.Domain.Interfaces.UserDirectory.Role;

namespace test.AllServices.UserService.Application.Contracts.Validator
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = true, AllowMultiple = true)]
    public class MyAuthorize : AuthorizeAttribute
    {
        public MyAuthorize(TokenType[] policies = null, IRoleEnum[] roles = null)
        {
            if (roles != null)
            {
                Roles = string.Join(",", roles.Select(r => Enum.GetName(r.GetType(), r)));
            }
            if (policies != null)
            {
                Policy = string.Join(",", policies.Select(r => Enum.GetName(r.GetType(), r)));
            }
        }
        //public void OnAuthorization(AuthorizationFilterContext context)
        //{

        //}
        // 
    }
}
