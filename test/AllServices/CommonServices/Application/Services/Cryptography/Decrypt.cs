using System.Security.Cryptography;
using System.Text;
using test.AllServices.UserService.Infrastructure.Data.Config;

namespace test.AllServices.CommonServices.Application.Services.Cryptography
{
    public static class Decrypt
    {


        public static string DecryptData(string encrypteddata)
        {

            if (encrypteddata == null)
            {
                return null;
            }
            byte[] key = Encoding.UTF8.GetBytes(EncryptionKey.key);
            byte[] iv = Encoding.UTF8.GetBytes(EncryptionKey.IV);
            byte[] b = Convert.FromBase64String(encrypteddata);
            string clearText = DecryptBytes(b, key, iv);
            return clearText;
        }
        private static string DecryptBytes(byte[] encryptedbytes, byte[] key, byte[] iv)
        {
            var aes = Aes.Create();
            ICryptoTransform cryptoTransform = aes.CreateDecryptor(key, iv);
            MemoryStream ms = new MemoryStream(encryptedbytes);
            CryptoStream cryptoStream = new CryptoStream(ms, cryptoTransform,
            CryptoStreamMode.Read);
            StreamReader streamReader = new StreamReader(cryptoStream);
            string cleartext = streamReader.ReadToEnd();
            return cleartext;
        }
    }
}
