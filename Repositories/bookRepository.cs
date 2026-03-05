using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libraryManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace libraryManagementSystem.Repositories
{
    internal class bookRepository
    {
        private dbConnection db = new dbConnection();

         public void addbook(books book)
        {
            using(var connect = db.getconnect())
            {
                connect.Open();
                string query = "INSERT INTO books (books_id,books_name,cat_id,quantity,availabe_quantity)" +
                    "values(@books_id,@books_name,@cat_id,@quantity,@availabe_quantity)";
                MySqlCommand cmd = new MySqlCommand(query, connect);
                cmd.Parameters.AddWithValue("@books_id", book.books_id);
                cmd.Parameters.AddWithValue("@books_name",book.books_name);
                cmd.Parameters.AddWithValue("@cat_id", book.cat_id);
                cmd.Parameters.AddWithValue("@quantity", book.quantity);
                cmd.Parameters.AddWithValue("@availabe_quantity", book.availabe_quantity);

                cmd.ExecuteNonQuery();



            }
        }
        
        


}


}
