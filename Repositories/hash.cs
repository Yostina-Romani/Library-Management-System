using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace libraryManagementSystem.Repositories
{
    
    internal class hash
    {
        public static string salt()
        {
            using(var rng =new RNGCryptoServiceProvider())
            {
                byte[] bytes = new byte[16];
                rng.GetBytes(bytes);
                return Convert.ToBase64String(bytes);
            }
        }
        public static string has(string pass, string salt)
        {
            using (SHA256 sh = SHA256.Create()) {
                string comb = pass + salt;
                byte[] bute = Encoding.UTF8.GetBytes(comb);
                byte[] has = sh.ComputeHash(bute);
                return Convert.ToBase64String(has);
        }
        }
    }
}
