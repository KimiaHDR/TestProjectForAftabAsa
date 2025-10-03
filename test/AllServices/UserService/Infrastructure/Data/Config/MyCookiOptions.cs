namespace test.AllServices.UserService.Infrastructure.Data.Config
{
    public class MyCookiOptions : CookieOptions
    {
        public string name { get; set; }
        public short expierMinuts { get; set; }
        public byte MySameSite { get; set; }
        public SameSiteMode getSameSiteMode()
        {
            if (MySameSite == 0)
            {
                return SameSiteMode.None;
            }
            else if (MySameSite == 1)
            {
                return SameSiteMode.Lax;
            }
            else if (MySameSite == 2)
            {
                return SameSiteMode.Strict;
            }
            return SameSiteMode.None;
        }
    }
}
