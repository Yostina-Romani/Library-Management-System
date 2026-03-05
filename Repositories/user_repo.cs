using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace libraryManagementSystem.Repositories
{
    internal class user_repo
    { 
        public static DataTable show_books()
        {
            dbConnection db = new dbConnection();
            string query = "select books_id,books_name,quantity,availabe_quantity from books";
            using (var conn = db.getconnect())
            {
                conn.Open();
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);


                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;

            }
        }


        public static Boolean borrow_book(int book_id,int user_id)
        { Boolean check = true;
            dbConnection db = new dbConnection();
            using (var conn = db.getconnect())
            {
                conn.Open();
                string query = "select availabe_quantity from books where books_id=@book_id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@book_id", book_id);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string availabe_quan = reader["availabe_quantity"].ToString();
                    int availabe_qu = int.Parse(availabe_quan);
                    if (availabe_qu > 0)
                    {
                        reader.Close();
                        string query2 = "update books set availabe_quantity = availabe_quantity - 1 where books_id=@book_id";
                        MySqlCommand cmd2 = new MySqlCommand(query2, conn);
                        cmd2.Parameters.AddWithValue("@book_id", book_id);
                        cmd2.ExecuteNonQuery();
                        check = true;
                        string query3 = "insert into borrowing (borrow_date,isreturned,books_id,users_id) values(NOW(),0,@book_id,@user_id)";
                        MySqlCommand cmd3 = new MySqlCommand(query3, conn);
                        cmd3.Parameters.AddWithValue("@book_id", book_id);
                        cmd3.Parameters.AddWithValue("@user_id", user_id);

                        cmd3.ExecuteNonQuery();
                    }
                    else
                    {
                        check = false;
                    }
                }
            }
            return check;
        }

        
        public static void return_book(int book_id)
        {
            dbConnection db = new dbConnection();
            using(var conn = db.getconnect())
            {
                conn.Open();
                string query = "update borrowing set isreturned=1 ,return_date=NOW() where books_id=@book_id and isreturned=0";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@book_id", book_id);
                cmd.ExecuteNonQuery();
                string query2 = "update books set availabe_quantity=availabe_quantity+1 where books_id=@book_id";
                MySqlCommand cmd2 = new MySqlCommand(query2, conn);
                cmd2.Parameters.AddWithValue("@book_id", book_id);
                cmd2.ExecuteNonQuery();
            }
        }
    
    public static DataTable my_books(int user_id)
        {
            dbConnection db=new dbConnection();
            string query = "select b.books_id,b.books_name,br.borrow_date from borrowing  br inner join books b on br.books_id = b.books_id where br.users_id = @user_id and br.isreturned = 0";

            using (var conn =db.getconnect()){
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user_id", user_id);
                cmd.ExecuteNonQuery();
                MySqlDataAdapter adapter = new MySqlDataAdapter (cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;


            }
        }
    
    
    }
}