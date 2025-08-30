using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace esoftGYMWindowsFormsApp1
{
    public partial class RegisterMember : Form
    {
        string connectionString = "server=localhost;database=esoftgym;uid=root;pwd=Tharoosh1234;";

        // Helper class for list items
        public class ListItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public override string ToString() => Name;
        }

        public RegisterMember()
        {
            InitializeComponent();
        }

        private void RegisterMember_Load(object sender, EventArgs e)
        {
            // Load both dropdowns when the form opens
            LoadSchedulesIntoComboBox();
            LoadPlansIntoComboBox(); // New method call

            if (checkedboxPaid.Items.Count == 0)
            {
                checkedboxPaid.Items.Add("Paid");
            }
        }

        private void LoadSchedulesIntoComboBox()
        {
            var schedules = new List<ListItem>();
            schedules.Add(new ListItem { Id = 0, Name = "(No Schedule)" });
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("SELECT id, name FROM schedules ORDER BY name;", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) { schedules.Add(new ListItem { Id = reader.GetInt32("id"), Name = reader.GetString("name") }); }
                    }
                }
                cmbSchedule.DataSource = schedules;
                cmbSchedule.DisplayMember = "Name";
                cmbSchedule.ValueMember = "Id";
            }
            catch (Exception ex) { MessageBox.Show("Error loading schedules: " + ex.Message); }
        }

        // Load Method
        private void LoadPlansIntoComboBox()
        {
            var plans = new List<ListItem>();
            plans.Add(new ListItem { Id = 0, Name = "(No Plan)" });
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("SELECT plan_id, plan_name FROM membership_plans ORDER BY plan_name;", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) { plans.Add(new ListItem { Id = reader.GetInt32("plan_id"), Name = reader.GetString("plan_name") }); }
                    }
                }
                cmbPlan.DataSource = plans; // Binds to ComboBox
                cmbPlan.DisplayMember = "Name";
                cmbPlan.ValueMember = "Id";
            }
            catch (Exception ex) { MessageBox.Show("Error loading plans: " + ex.Message); }
        }

        // Save button
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Full Name and Contact Number are required.", "Validation Error");
                return;
            }

            MySqlConnection connection = new MySqlConnection(connectionString);
            try
            {
                connection.Open();

                string insertMemberQuery = @"
                    INSERT INTO members (fullname, dob, address, contactno, schedule_id, plan_id) 
                    VALUES (@fullname, @dob, @address, @contactno, @schedule_id, @plan_id);
                    SELECT LAST_INSERT_ID();";

                MySqlCommand memberCommand = new MySqlCommand(insertMemberQuery, connection);

                memberCommand.Parameters.AddWithValue("@fullname", txtName.Text);
                memberCommand.Parameters.AddWithValue("@dob", DOBdtb.Value);
                memberCommand.Parameters.AddWithValue("@address", txtAddress.Text);
                memberCommand.Parameters.AddWithValue("@contactno", txtContact.Text);

                // Add schedule_id
                int selectedScheduleId = (int)cmbSchedule.SelectedValue;
                memberCommand.Parameters.AddWithValue("@schedule_id", selectedScheduleId == 0 ? (object)DBNull.Value : selectedScheduleId);

                // Add plan_id
                int selectedPlanId = (int)cmbPlan.SelectedValue;
                memberCommand.Parameters.AddWithValue("@plan_id", selectedPlanId == 0 ? (object)DBNull.Value : selectedPlanId);

                int newMemberId = Convert.ToInt32(memberCommand.ExecuteScalar());
                if (newMemberId <= 0)
                {
                    MessageBox.Show("Failed to create the new member.", "Database Error");
                    return;
                }

                if (checkedboxPaid.GetItemChecked(0))
                {
                    string insertPaymentQuery = @"
                        INSERT INTO payments (member_id, payment_date, amount_paid, expiry_date) 
                        VALUES (@member_id, @payment_date, @amount_paid, @expiry_date);";

                    MySqlCommand paymentCommand = new MySqlCommand(insertPaymentQuery, connection);
                    paymentCommand.Parameters.AddWithValue("@member_id", newMemberId);
                    paymentCommand.Parameters.AddWithValue("@payment_date", DateTime.Now);
                    paymentCommand.Parameters.AddWithValue("@amount_paid", 50.00m); 
                    paymentCommand.Parameters.AddWithValue("@expiry_date", DateTime.Now.AddDays(30));
                    paymentCommand.ExecuteNonQuery();
                }

                MessageBox.Show("Member registered successfully!", "Success");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Database Error");
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
            }
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            cmbSchedule.SelectedIndex = 0;
            cmbPlan.SelectedIndex = 0; 
            DOBdtb.Value = DateTime.Now;
            radioButton1.Checked = false;

            for (int i = 0; i < checkedboxPaid.Items.Count; i++)
            {
                checkedboxPaid.SetItemChecked(i, false);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}