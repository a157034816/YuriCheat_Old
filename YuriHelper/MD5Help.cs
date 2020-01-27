using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace YuriHelper
{
    public static class MD5Help
    {
        private static string _GetMD5Hash(byte[] bytes)
        {
            MD5 md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(bytes);
 
            // step 2, convert byte array to hex string
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("X2"));
            }
            return sb.ToString();
        }
        
        public static string GetMD5Hash(string input)
        {
            // step 1, calculate MD5 hash from input
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            return _GetMD5Hash(inputBytes);
        }
        
        public static string GetMD5Hash(byte[] bytes)
        {
            return _GetMD5Hash(bytes);
        }
        
        public static string GetMD5HashByPath(string path)
        {
            FileStream fs = File.Open(path, FileMode.Open);
            byte[] bytes = new byte[fs.Length];
            fs.Read(bytes, 0, bytes.Length);
            fs.Close();
            return _GetMD5Hash(bytes);
        }
        
    }
}