using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace libraryManagementSystem.Repositories
{
    internal class dbConnection
    {
        string connStr = "server=localhost;port=3306;database=li_db;uid=root;pwd=;";
        public MySqlConnection getconnect()
        {
            return new MySqlConnection(connStr); 
        }
    }
}
