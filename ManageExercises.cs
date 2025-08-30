using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Microsoft.VisualBasic; // Required for the easy InputBox

namespace esoftGYMWindowsFormsApp1
{
    public partial class ManageExercises : Form
    {
        string connectionString = "server=localhost;database=esoftgym;uid=root;pwd=Tharoosh1234;";

        // Helper class
        public class ListItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public override string ToString() => Name; //ListBox
        }

        public ManageExercises()
        {
            InitializeComponent();
        }

        private void ManageExercises_Load(object sender, EventArgs e)
        {
            LoadExercises();
        }

        private void LoadExercises()
        {
            var exercises = new List<ListItem>();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT id, name FROM exercises ORDER BY name;";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            exercises.Add(new ListItem { Id = reader.GetInt32("id"), Name = reader.GetString("name") });
                        }
                    }
                }
                listBoxExercises.DataSource = exercises;
                listBoxExercises.DisplayMember = "Name";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading exercises: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddExercise_Click(object sender, EventArgs e)
        {
            string newExerciseName = Interaction.InputBox("Enter the new exercise name:", "Add Exercise", "");
            if (string.IsNullOrWhiteSpace(newExerciseName)) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO exercises (name) VALUES (@name);";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", newExerciseName);
                    cmd.ExecuteNonQuery();
                }
                LoadExercises(); // Refresh
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding exercise: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveExercise_Click(object sender, EventArgs e)
        {
            if (listBoxExercises.SelectedItem == null)
            {
                MessageBox.Show("Please select an exercise to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedExercise = (ListItem)listBoxExercises.SelectedItem;
            var confirm = MessageBox.Show($"Are you sure you want to permanently delete '{selectedExercise.Name}'?\n\nThis will also remove it from all schedules.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM exercises WHERE id = @id;";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", selectedExercise.Id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadExercises(); // Refresh
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error removing exercise: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ManageSchedules manageSchedulesForm = new ManageSchedules();
            manageSchedulesForm.Show();
            this.Hide();
        }

        private void ManageExercises_Load_1(object sender, EventArgs e)
        {

        }
    }
}