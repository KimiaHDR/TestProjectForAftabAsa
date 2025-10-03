using System.Security.Cryptography;
using System.Text;

namespace test.AllServices.CommonServices.Application.Services.Cryptography
{
    public class Hashing
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder hashString = new StringBuilder();
                foreach (byte b in hash)
                {
                    //x2 barayeein hast ke har bayte be haxadecimal 2 raghami tabdil bshe
                    hashString.Append(b.ToString("x2"));
                }

                return hashString.ToString();
            }
        }
    }
}
