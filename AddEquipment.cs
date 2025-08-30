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

namespace esoftGYMWindowsFormsApp1
{
    public partial class AddEquipment : Form
    {
        string connectionString = "server=localhost;database=esoftgym;uid=root;pwd=Tharoosh1234;";

        public AddEquipment()
        {
            InitializeComponent();
        }

        private void btnSaveEquipment_Click(object sender, EventArgs e)
        {
            //Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the equipment name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Stop the code
            }

            //Database Stuff
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    // When adding a new item, we'll set its last_maintained_date to today.
                    // This starts the 30-day countdown from now.
                    string query = @"INSERT INTO equipment 
                                     (name, description, purchase_date, last_maintained_date) 
                                     VALUES 
                                     (@name, @description, @purchase_date, @last_maintained_date);";

                    MySqlCommand command = new MySqlCommand(query, connection);

                    //Add Parameters (for SQL Injection)
                    command.Parameters.AddWithValue("@name", txtName.Text);
                    command.Parameters.AddWithValue("@description", txtDescription.Text);
                    command.Parameters.AddWithValue("@purchase_date", dtpPurchaseDate.Value);

                    // Set the initial maintained date to today
                    command.Parameters.AddWithValue("@last_maintained_date", DateTime.Now);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Equipment added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AddEquipment addEquipment = new AddEquipment();
                        addEquipment.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add equipment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();

        }

 
        private void AddEquipment_Load(object sender, EventArgs e)
        {
            dtpPurchaseDate.Value = DateTime.Now;
        }
    }
}