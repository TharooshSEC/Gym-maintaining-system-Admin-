using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace esoftGYMWindowsFormsApp1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

           
            textBox2.PasswordChar = '*';
            this.AcceptButton = button1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var users = new Dictionary<string, string>
            {
                { "Tharoosh", "1234" },               
            };

            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (users.ContainsKey(username) && users[username] == password)
            {
                MessageBox.Show("Admin Login Successful. Welcome " + username + "!");


                this.DialogResult = DialogResult.OK;

                this.Close();
            }
            else
            {
                MessageBox.Show("Admin Login Invalid. Check details again.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {
          
        }
    }
}