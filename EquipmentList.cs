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
    public partial class EquipmentList : Form
    {
        string connectionString = "server=localhost;database=esoftgym;uid=root;pwd=Tharoosh1234;";

        public EquipmentList()
        {
            InitializeComponent();
        }

        #region Form and Control Events

        private void EquipmentList_Load(object sender, EventArgs e)
        {
            // Load
            LoadEquipmentData();
        }

        private void txtSearchEquipment_TextChanged(object sender, EventArgs e)
        {
            // Reload Data
            LoadEquipmentData(txtSearchEquipment.Text);
        }

        #endregion

        #region Core Data and UI Methods

        private void LoadEquipmentData(string searchTerm = null)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    // This powerful SQL query calculates the status and days left automatically.
                    // this prioritize manual 'Out of Service' toggles over automatic maintenance checks.
                    string query = @"
                        SELECT
                            id, name, description, purchase_date, last_maintained_date,
                            is_out_of_service,
                            30 - DATEDIFF(CURDATE(), last_maintained_date) AS days_until_due,
                            CASE
                                WHEN is_out_of_service = 1 THEN 'Out of Service'
                                WHEN DATEDIFF(CURDATE(), last_maintained_date) >= 30 THEN 'Maintenance Needed'
                                ELSE 'OK'
                            END AS maintenance_status
                        FROM
                            equipment";

                    // If search term provided, WHERE to filter 
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        query += " WHERE (name LIKE @searchTerm OR description LIKE @searchTerm)";
                    }

                    // problem items first
                    query += " ORDER BY maintenance_status DESC, days_until_due ASC, name ASC;";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);

                    // parameter to prevent SQL injection
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                    }

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewEquipment.DataSource = dataTable;

                    //formatting and color-coding 
                    FormatEquipmentGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading equipment data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        
        private void FormatEquipmentGrid()
        {
            if (dataGridViewEquipment.Columns.Count == 0) return; //Exit if no columns 

            dataGridViewEquipment.Columns["name"].HeaderText = "Equipment Name";
            dataGridViewEquipment.Columns["description"].HeaderText = "Description";
            dataGridViewEquipment.Columns["purchase_date"].HeaderText = "Purchase Date";
            dataGridViewEquipment.Columns["last_maintained_date"].HeaderText = "Last Maintained";
            dataGridViewEquipment.Columns["days_until_due"].HeaderText = "Days Left";
            dataGridViewEquipment.Columns["maintenance_status"].HeaderText = "Status";

            // Hide columns, the user can't see
            dataGridViewEquipment.Columns["id"].Visible = false;
            dataGridViewEquipment.Columns["is_out_of_service"].Visible = false;

            // Loop through each row to apply status-based colors
            foreach (DataGridViewRow row in dataGridViewEquipment.Rows)
            {
                if (row.IsNewRow) continue; // Skip the blank new row at bottom

                // Reset colors default
                row.DefaultCellStyle.BackColor = SystemColors.Window;
                row.DefaultCellStyle.ForeColor = SystemColors.ControlText;
                
                var statusCell = row.Cells["maintenance_status"];
                if (statusCell?.Value != null) //check for null
                {
                    string status = statusCell.Value.ToString();
                    if (status == "Out of Service")
                    {
                        row.DefaultCellStyle.BackColor = Color.Gold; 
                    }
                    else if (status == "Maintenance Needed")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral; 
                    }
                }
            }

            dataGridViewEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        #endregion

        #region Button Click Handlers

        private void btnAddEquipment_Click(object sender, EventArgs e)
        {
            using (AddEquipment addForm = new AddEquipment())
            {
                addForm.ShowDialog(); // Pauses this form
            }
            // Refresh
            LoadEquipmentData(txtSearchEquipment.Text);
        }

        private void btnMarkMaintained_Click(object sender, EventArgs e)
        {
            if (dataGridViewEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to mark as maintained.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int equipmentId = Convert.ToInt32(dataGridViewEquipment.SelectedRows[0].Cells["id"].Value);
            string equipmentName = dataGridViewEquipment.SelectedRows[0].Cells["name"].Value.ToString();

            DialogResult confirm = MessageBox.Show($"Mark '{equipmentName}' as maintained today?\n\nThis will reset its 30-day timer.", "Confirm Maintenance", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string updateQuery = "UPDATE equipment SET last_maintained_date = @today, is_out_of_service = 0 WHERE id = @id;";
                ExecuteNonQuery(updateQuery, equipmentId);
            }
        }

        private void btnToggleService_Click(object sender, EventArgs e)
        {
            if (dataGridViewEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to change its service status.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int equipmentId = Convert.ToInt32(dataGridViewEquipment.SelectedRows[0].Cells["id"].Value);
            string equipmentName = dataGridViewEquipment.SelectedRows[0].Cells["name"].Value.ToString();
            bool isOutOfService = Convert.ToBoolean(dataGridViewEquipment.SelectedRows[0].Cells["is_out_of_service"].Value);

            string actionMessage;
            string updateQuery;

            if (isOutOfService)
            {
                actionMessage = $"Return '{equipmentName}' to service?\nThis will also reset its maintenance timer.";
                updateQuery = "UPDATE equipment SET is_out_of_service = 0, last_maintained_date = @today WHERE id = @id;";
            }
            else
            {
                actionMessage = $"Take '{equipmentName}' out of service for unscheduled maintenance?";
                updateQuery = "UPDATE equipment SET is_out_of_service = 1 WHERE id = @id;";
            }

            DialogResult confirm = MessageBox.Show(actionMessage, "Confirm Status Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                ExecuteNonQuery(updateQuery, equipmentId);
            }
        }

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        #endregion

        #region Helper Methods

        
        // helper method to execute update queries and refresh.
        
        private void ExecuteNonQuery(string query, int equipmentId)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", equipmentId);
                    command.Parameters.AddWithValue("@today", DateTime.Now); // Safe to add even if not used by all queries

                    connection.Open();
                    command.ExecuteNonQuery();

                    MessageBox.Show("Equipment updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating equipment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // ALWAYS refresh the data to see changes
                LoadEquipmentData(txtSearchEquipment.Text);
            }
        }

        #endregion

        private void btnRemoveEquipment_Click(object sender, EventArgs e)
        {
            if (dataGridViewEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select the equipment you want to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Stop here
            }

            // ID and Name,confirmation message
            int equipmentId = Convert.ToInt32(dataGridViewEquipment.SelectedRows[0].Cells["id"].Value);
            string equipmentName = dataGridViewEquipment.SelectedRows[0].Cells["name"].Value.ToString();

            // deleting permanently
            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to permanently delete '{equipmentName}'?\n\nThis action cannot be undone.",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning); 

            //if the user clicked "Yes"
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        string deleteQuery = "DELETE FROM equipment WHERE id = @id;";
                        MySqlCommand command = new MySqlCommand(deleteQuery, connection);
                        command.Parameters.AddWithValue("@id", equipmentId);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Equipment removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Could not remove the equipment. It may have already been deleted by someone else.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while removing the equipment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    //refresh 
                    LoadEquipmentData(txtSearchEquipment.Text);
                }
            }
        }
    }
}