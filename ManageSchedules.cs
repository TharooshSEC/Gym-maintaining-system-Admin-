using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Microsoft.VisualBasic;

namespace esoftGYMWindowsFormsApp1
{
    public partial class ManageSchedules : Form
    {
        string connectionString = "server=localhost;database=esoftgym;uid=root;pwd=Tharoosh1234;";

        //helper class //crucial
        public class ListItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public override string ToString() => Name; //ListBox
        }

        public ManageSchedules()
        {
            InitializeComponent();
        }

        private void ManageSchedules_Load(object sender, EventArgs e)
        {
            LoadSchedules();
        }

        #region Data Loading and UI Logic

        private void LoadSchedules()
        {
            var schedules = new List<ListItem>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id, name FROM schedules ORDER BY name;";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        schedules.Add(new ListItem { Id = reader.GetInt32("id"), Name = reader.GetString("name") });
                    }
                }
            }
            listBoxSchedules.DataSource = schedules;
            listBoxSchedules.DisplayMember = "Name";
        }

        //IMPORTANT METHOD
        private void listBoxSchedules_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxSchedules.SelectedItem == null)
            {
                // Clear exercise lists
                listBoxAvailable.DataSource = null;
                listBoxAssigned.DataSource = null;
                return;
            }

            var selectedSchedule = (ListItem)listBoxSchedules.SelectedItem;

            var allExercises = new List<ListItem>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id, name FROM exercises ORDER BY name;";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        allExercises.Add(new ListItem { Id = reader.GetInt32("id"), Name = reader.GetString("name") });
                    }
                }
            }

            // 2. Get exercises ALREADY ASSIGNED 
            var assignedExercises = new List<ListItem>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT e.id, e.name 
                                 FROM exercises e
                                 JOIN schedule_exercises se ON e.id = se.exercise_id
                                 WHERE se.schedule_id = @scheduleId
                                 ORDER BY e.name;";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@scheduleId", selectedSchedule.Id);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        assignedExercises.Add(new ListItem { Id = reader.GetInt32("id"), Name = reader.GetString("name") });
                    }
                }
            }

            // Subtracts assigned exercises from all exercises to get available ones
            var availableExercises = allExercises
                .Where(allEx => !assignedExercises.Any(assignedEx => assignedEx.Id == allEx.Id))
                .ToList();

            listBoxAvailable.DataSource = availableExercises;
            listBoxAvailable.DisplayMember = "Name";

            listBoxAssigned.DataSource = assignedExercises;
            listBoxAssigned.DisplayMember = "Name";
        }

        #endregion

        #region Button Click Handlers

        // Available -> Assigned
        private void btnAddToSchedule_Click(object sender, EventArgs e)
        {
            if (listBoxAvailable.SelectedItem == null) return;

            var selectedExercise = (ListItem)listBoxAvailable.SelectedItem;
            var availableList = (List<ListItem>)listBoxAvailable.DataSource;
            var assignedList = (List<ListItem>)listBoxAssigned.DataSource;

            availableList.Remove(selectedExercise);
            assignedList.Add(selectedExercise);

            // Refresh 
            listBoxAvailable.DataSource = availableList.OrderBy(i => i.Name).ToList();
            listBoxAssigned.DataSource = assignedList.OrderBy(i => i.Name).ToList();
        }

        //Assigned -> Available
        private void btnRemoveFromSchedule_Click(object sender, EventArgs e)
        {
            if (listBoxAssigned.SelectedItem == null) return;

            var selectedExercise = (ListItem)listBoxAssigned.SelectedItem;
            var availableList = (List<ListItem>)listBoxAvailable.DataSource;
            var assignedList = (List<ListItem>)listBoxAssigned.DataSource;

            assignedList.Remove(selectedExercise);
            availableList.Add(selectedExercise);

            // Refresh
            listBoxAvailable.DataSource = availableList.OrderBy(i => i.Name).ToList();
            listBoxAssigned.DataSource = assignedList.OrderBy(i => i.Name).ToList();
        }

        // saves links
        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (listBoxSchedules.SelectedItem == null)
            {
                MessageBox.Show("Please select a schedule to save changes for.", "No Schedule Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedSchedule = (ListItem)listBoxSchedules.SelectedItem;
            var assignedExercises = (List<ListItem>)listBoxAssigned.DataSource;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // everything succeeds or nothing does
                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Deleteing all existing links 
                        string deleteQuery = "DELETE FROM schedule_exercises WHERE schedule_id = @scheduleId;";
                        MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, conn, trans);
                        deleteCmd.Parameters.AddWithValue("@scheduleId", selectedSchedule.Id);
                        deleteCmd.ExecuteNonQuery();

                        // 2. Insert new, updated links 
                        foreach (var exercise in assignedExercises)
                        {
                            string insertQuery = "INSERT INTO schedule_exercises (schedule_id, exercise_id) VALUES (@scheduleId, @exerciseId);";
                            MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn, trans);
                            insertCmd.Parameters.AddWithValue("@scheduleId", selectedSchedule.Id);
                            insertCmd.Parameters.AddWithValue("@exerciseId", exercise.Id);
                            insertCmd.ExecuteNonQuery();
                        }

                        trans.Commit(); // Finalize
                        MessageBox.Show("Changes saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback(); // Undo everything if error occurs
                        MessageBox.Show("An error occurred while saving: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnAddSchedule_Click(object sender, EventArgs e)
        {
            string newScheduleName = Interaction.InputBox("Enter the new schedule name:", "Add Schedule", "");
            if (string.IsNullOrWhiteSpace(newScheduleName)) return;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO schedules (name) VALUES (@name);";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", newScheduleName);
                cmd.ExecuteNonQuery();
            }
            LoadSchedules(); // Refresh 
        }

        private void btnRemoveSchedule_Click(object sender, EventArgs e)
        {
            if (listBoxSchedules.SelectedItem == null) return;
            var selectedSchedule = (ListItem)listBoxSchedules.SelectedItem;

            var confirm = MessageBox.Show($"Are you sure you want to delete the '{selectedSchedule.Name}' schedule?\nThis will also remove all its assigned exercises.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // ON DELETE CASCADE(MySQl)
                    string query = "DELETE FROM schedules WHERE id = @id;";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", selectedSchedule.Id);
                    cmd.ExecuteNonQuery();
                }
                LoadSchedules(); // Refresh 
            }
        }

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }


        #endregion

        private void btnBackToDashboard_Click_1(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}