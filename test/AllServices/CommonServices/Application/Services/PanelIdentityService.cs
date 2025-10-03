using System.Security.Claims;
using test.AllServices.UserService.Domain.Interfaces.UserDirectory.Role;

namespace test.AllServices.CommonServices.Application.Services
{
    public class PanelIdentityService
    {
        public static int ReturnEntityId(HttpContext httpContext)
        {
            var userId = Convert.ToInt32(httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            return userId;
        }
        public static int CheckRoleIdAndReturnEntityId(int roleId, HttpContext httpContext)
        {
            var EntityId = ReturnEntityId(httpContext);
            if (roleId == (byte)IRoleEnum.IsAdmin)
            {
                if (httpContext.User.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == IRoleEnum.IsAdmin.ToString()) == null)
                {
                    throw new Exception("we don't have any admin");
                }
                return EntityId;

            }
            if (roleId == (byte)IRoleEnum.IsUser)
            {
                if (httpContext.User.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == IRoleEnum.IsUser.ToString()) == null)
                {
                    throw new Exception("we don't have any user");
                }
                return EntityId;
            }
            if (roleId == (byte)IRoleEnum.IsContentProducer)
            {
                if (httpContext.User.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == IRoleEnum.IsContentProducer.ToString()) == null)
                {
                    throw new Exception("");
                }
                return EntityId;
            }
            if (roleId == (byte)IRoleEnum.IsCompany)
            {
                if (httpContext.User.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == IRoleEnum.IsCompany.ToString()) == null)
                {
                    throw new Exception("");
                }
                return EntityId;
            }
            if (roleId == (byte)IRoleEnum.IsSupporter)
            {
                if (httpContext.User.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == IRoleEnum.IsSupporter.ToString()) == null)
                {
                    throw new Exception("");
                }
                return EntityId;
            }
            if (roleId == (byte)IRoleEnum.IsTeacher)
            {
                if (httpContext.User.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == IRoleEnum.IsTeacher.ToString()) == null)
                {
                    throw new Exception("");
                }
                return EntityId;
            }
            if (roleId == (byte)IRoleEnum.IsAccademy)
            {
                if (httpContext.User.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == IRoleEnum.IsAccademy.ToString()) == null)
                {
                    throw new Exception("");
                }
                return EntityId;
            }
            if (roleId == (byte)IRoleEnum.IsSecretary)
            {
                if (httpContext.User.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == IRoleEnum.IsSecretary.ToString()) == null)
                {
                    throw new Exception("");
                }
                return EntityId;
            }
            return 0;

        }
    }
}
