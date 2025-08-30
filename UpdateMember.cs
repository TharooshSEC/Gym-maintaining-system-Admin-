using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace esoftGYMWindowsFormsApp1
{
    public partial class UpdateMember : Form
    {
        string connectionString = "server=localhost;database=esoftgym;uid=root;pwd=Tharoosh1234;";
        public int MemberIdToUpdate { get; set; }

        // Helper class for list items
        public class ListItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public override string ToString() => Name;
        }

        public UpdateMember()
        {
            InitializeComponent();
        }

        private void UpdateMember_Load(object sender, EventArgs e)
        {
            if (this.MemberIdToUpdate == 0)
            {
                MessageBox.Show("No member was selected for update.", "Error");
                this.Close();
                return;
            }

           
            LoadSchedulesIntoComboBox();
            LoadPlansIntoComboBox();

            LoadMemberDetails();
        }

        //Data loading methods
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
                cmbPlan.DataSource = plans;
                cmbPlan.DisplayMember = "Name";
                cmbPlan.ValueMember = "Id";
            }
            catch (Exception ex) { MessageBox.Show("Error loading plans: " + ex.Message); }
        }

        private void LoadMemberDetails()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    string query = "SELECT fullname, dob, address, contactno, schedule_id, plan_id FROM members WHERE id = @id;";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", this.MemberIdToUpdate);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtName.Text = reader["fullname"].ToString();
                            DOBdtb.Value = Convert.ToDateTime(reader["dob"]);
                            txtAddress.Text = reader["address"].ToString();
                            txtContact.Text = reader["contactno"].ToString();

                            // Setting the selected schedule
                            cmbSchedule.SelectedValue = reader["schedule_id"] != DBNull.Value ? Convert.ToInt32(reader["schedule_id"]) : 0;

                            // Setting selected plan
                            cmbPlan.SelectedValue = reader["plan_id"] != DBNull.Value ? Convert.ToInt32(reader["plan_id"]) : 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading member details: " + ex.Message);
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Full Name cannot be empty.", "Validation Error");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    string query = @"
                        UPDATE members SET 
                            fullname = @fullname, dob = @dob, address = @address, 
                            contactno = @contactno, schedule_id = @schedule_id, plan_id = @plan_id 
                        WHERE id = @id;";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@fullname", txtName.Text);
                    cmd.Parameters.AddWithValue("@dob", DOBdtb.Value);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@contactno", txtContact.Text);
                    cmd.Parameters.AddWithValue("@id", this.MemberIdToUpdate);

                    int selectedScheduleId = (int)cmbSchedule.SelectedValue;
                    cmd.Parameters.AddWithValue("@schedule_id", selectedScheduleId == 0 ? (object)DBNull.Value : selectedScheduleId);

                    int selectedPlanId = (int)cmbPlan.SelectedValue;
                    cmd.Parameters.AddWithValue("@plan_id", selectedPlanId == 0 ? (object)DBNull.Value : selectedPlanId);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Member details updated successfully!", "Success");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating member: " + ex.Message, "Database Error");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}