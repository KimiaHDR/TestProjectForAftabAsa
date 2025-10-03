using test.AllServices.UserService.Infrastructure.Data.Config;

namespace test.AllServices.UserService.Application.Services
{
    public class CookieManager
    {

        public void AddCookie(MyCookiOptions mycookieOption, string tokenString, HttpResponse response)
        {
            mycookieOption.Expires = DateTime.Now.AddMinutes(mycookieOption.expierMinuts);
            mycookieOption.SameSite = mycookieOption.getSameSiteMode();
            response.Cookies.Append(mycookieOption.name, tokenString, mycookieOption);
        }
        public void DeleteCookie(string name, HttpResponse response)
        {
            response.Cookies.Delete(name);
        }
    }
}
