// https://crackstation.net/
// https://www.mscs.dal.ca/~selinger/md5collision/

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace consoleApp
{
    class DonneesSecurite
    {


        public static string Encrypter(string input)
        {
            string CleCachée = Environment.GetEnvironmentVariable("NAS_KEY");
            if (string.IsNullOrEmpty(CleCachée))
                {
                    throw new Exception("Clé manquante");
                }
    
            byte[] key = Convert.FromHexString(CleCachée);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.GenerateIV();
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream,encryptor,CryptoStreamMode.Write))
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes(input);

                        cryptoStream.Write(bytes, 0,bytes.Length);
                        cryptoStream.FlushFinalBlock();
                    }
                    byte[] cipherText = memoryStream.ToArray();
                    byte[] result = new byte [aes.IV.Length +cipherText.Length];

                    Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
                    Buffer.BlockCopy(cipherText, 0, result, aes.IV.Length, cipherText.Length);

                    return Convert.ToBase64String(result);
                }
            }
        }

        public static string Decrypter(string input)
        {
            string CleCachée = Environment.GetEnvironmentVariable("NAS_AES_KEY");
            if (string.IsNullOrEmpty(CleCachée))
            {
                throw new Exception("Clé manquante");
            }

            byte[] key = Convert.FromHexString(CleCachée);
            byte[] fullData =Convert.FromBase64String(input);
            byte[] iv = new byte[16];

            Buffer.BlockCopy(fullData,0,iv,0,16);
            byte[] cipherText = new byte[fullData.Length - 16];
            Buffer.BlockCopy(fullData,16,cipherText,0,cipherText.Length);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using MemoryStream ms = new MemoryStream(cipherText);
                using CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                using StreamReader sr =new StreamReader(cs);
                return sr.ReadToEnd();
            }
        }

        public static string HacherLeMotDePasse(string input)
        {
            return BCrypt.Net.BCrypt.HashPassword(input);
        }
        
        public static bool VerifierLeMotDePasse(string motDePasse, string hache)
        {
            if (string.IsNullOrEmpty(motDePasse) || string.IsNullOrEmpty(hache))
            {
                return false;
            }

            return BCrypt.Net.BCrypt.Verify(motDePasse, hache);
        }
        
    }
}
