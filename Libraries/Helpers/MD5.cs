using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PTD.Helpers
{
    //TODO: Convert to SHA-3
    public class MD5Util
    {
        public static string MD5hashFile(string filename)
        {
            try
            {
                MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
                byte[] hash;

                using (FileStream s = File.OpenRead(filename))
                {
                    hash = md5.ComputeHash(s);
                }
                string r = BitConverter.ToString(hash);
                return r;
            }
            catch
            {
                Console.WriteLine("Error Downloading: " + filename);
                return "";
            }
        }
        public static string Md5HashString(string input)
        {
            // step 1, calculate MD5 hash from input
            MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
            byte[] hash = md5.ComputeHash(inputBytes);

            // step 2, convert byte array to hex string
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("X2"));
            }
            return sb.ToString();
        }

    }
}
