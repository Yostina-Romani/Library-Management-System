using libraryManagementSystem.Repositories;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        int users_id;
        public Form1(int user_id)
        {
            InitializeComponent();
            users_id = user_id;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource= user_repo.show_books();
            button5.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int book_id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["books_id"].Value);

           if(user_repo.borrow_book(book_id,users_id))
            {
                MessageBox.Show("borrowed successfully");
            }
            else
            {
                MessageBox.Show("unavailable quantity");
            }
                   
                
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            users_id = users_id;

            dataGridView1.DataSource = user_repo.my_books(users_id);
            button1.Visible = false;
            button2.Visible = false; 
            button4.Visible = false;
            button5.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = user_repo.show_books();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int book_id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["books_id"].Value);
            user_repo.return_book(book_id);
            MessageBox.Show("done");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            button1.Visible = true;
            button2.Visible = true;
            button3.Visible = true;
            button4.Visible = true;
            dataGridView1.DataSource = user_repo.show_books();


        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
