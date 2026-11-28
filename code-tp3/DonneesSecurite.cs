// https://crackstation.net/
// https://www.mscs.dal.ca/~selinger/md5collision/

using System;

namespace consoleApp
{
    class DonneesSecurite
    {
        public static string Encrypter(string input)
        {
            string result = "";
            foreach (char c in input)
            {
                char t = (char)(c * 2);
                result += t;
            }
            return result;
        }

        public static string Decrypter(string input)
        {
            string result = "";
            foreach (char c in input)
            {
                char t = (char)(c / 2);
                result += t;
            }
            return result;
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
