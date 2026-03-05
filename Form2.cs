using libraryManagementSystem.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Bcpg.OpenPgp;
using WindowsFormsApp1;

namespace libraryManagementSystem
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        
        dbConnection db = new dbConnection();
        private void button2_Click(object sender, EventArgs e)
        {
            string pass = textBox2.Text;
            string name = textBox1.Text;
           if( login_register_repo.register(name, pass)){
                MessageBox.Show("registered successfully");
            }

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string pass = textBox2.Text;
            int user_id = login_register_repo.login(username, pass);
            if (user_id>0)
            {
                Form1 f = new Form1( user_id);
                f.Show();
                this.Hide();
                

            }
            else
            {
                MessageBox.Show("invalid username or password");
            }


            

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
