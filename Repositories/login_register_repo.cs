using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;

namespace libraryManagementSystem.Repositories
{

    internal class login_register_repo
    {
        public static Boolean check = true;

        public static int login(string username, string password)
        {

        dbConnection db = new dbConnection();
               
            
            using (var conn = db.getconnect())
            {
                conn.Open();
                string query = "select * from users where users_name=@username";

                MySqlCommand cdm = new MySqlCommand(query, conn);


                cdm.Parameters.AddWithValue("@username", username);
                MySqlDataReader reader = cdm.ExecuteReader();
                if (reader.Read())
                {
                    string salt = reader["user_salt"].ToString();
                    string has = hash.has(password, salt);
                    string pass2 = reader["user_password"].ToString();
                    if (pass2 == has)
                    {
                        int user_id = int.Parse(reader["users_id"].ToString());

                        return user_id;
                       

                    }
                    else
                    {
                        return 0;
                    }

                }
                else
                {
                    return 0;        
                
                }

            }
            
        }
   
       public static Boolean register(string username ,string password)
        {
            dbConnection db = new dbConnection();
            using(var conn = db.getconnect())
            {
                conn.Open();
                string query = "insert into users(user_password,user_salt,users_name)values(@hash,@salt,@username)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                string salt = hash.salt();
                string has = hash.has( password,salt);
                cmd.Parameters.AddWithValue("@salt", salt);
                cmd.Parameters.AddWithValue("@hash", has);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.ExecuteNonQuery();
                return true;

            }
        }

    
    }
}
