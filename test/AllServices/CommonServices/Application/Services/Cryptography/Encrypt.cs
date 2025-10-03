using System.Security.Cryptography;
using System.Text;
using test.AllServices.UserService.Infrastructure.Data.Config;

namespace test.AllServices.CommonServices.Application.Services.Cryptography
{
    public static class Encrypt
    {

        public static string EncryptData(string cleartext)
        {
            if (cleartext == null)
            {
                return null;
            }
            byte[] key = Encoding.UTF8.GetBytes(EncryptionKey.key);
            byte[] iv = Encoding.UTF8.GetBytes(EncryptionKey.IV);
            byte[] b = EncryptString(cleartext, key, iv);
            string base64encrypt = Convert.ToBase64String(b);
            return base64encrypt;
        }
        private static byte[] EncryptString(string cleartext, byte[] key, byte[] iv)
        {
            var aes = Aes.Create();
            ICryptoTransform cryptoTransform = aes.CreateEncryptor(key, iv);
            MemoryStream ms = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(ms, cryptoTransform,
            CryptoStreamMode.Write);
            StreamWriter writer = new StreamWriter(cryptoStream);
            writer.Write(cleartext);
            writer.Close();
            byte[] encrypted = ms.ToArray();
            return encrypted;
        }
    }
}
