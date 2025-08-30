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
    public partial class Memberlist : Form
    {
        string connectionString = "server=localhost;database=esoftgym;uid=root;pwd=Tharoosh1234;";

        public Memberlist()
        {
            InitializeComponent();
        }

        #region Form and Control Events

        private void Memberlist_Load(object sender, EventArgs e)
        {
            LoadMemberData();
        }

        private void txtSearchBox_TextChanged(object sender, EventArgs e)
        {
            LoadMemberData(txtSearchBox.Text);
        }

        #endregion

        #region Core Data Loading and Formatting

        private void LoadMemberData(string searchTerm = null)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    string query = @"
                        SELECT
                            m.id,
                            m.fullname,
                            m.contactno,
                            s.name AS schedule_name, 
                            MAX(p.expiry_date) AS latest_expiry,
                            DATEDIFF(MAX(p.expiry_date), CURDATE()) AS days_remaining
                        FROM
                            members m
                        LEFT JOIN
                            payments p ON m.id = p.member_id
                        LEFT JOIN
                            schedules s ON m.schedule_id = s.id
                        ";

                    // Add search condition if provided
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        query += " WHERE m.fullname LIKE @searchTerm";
                    }

                    //final clauses
                    query += @"
                        GROUP BY
                            m.id, m.fullname, m.contactno, s.name
                        ORDER BY
                            m.fullname;";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);

                    //search term parameter to prevent SQL injection
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                    }

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewMembers.DataSource = dataTable;

                    FormatMemberListGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading member data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FormatMemberListGrid()
        {
            if (dataGridViewMembers.Columns.Count == 0) return;

            dataGridViewMembers.Columns["id"].HeaderText = "Member ID";
            dataGridViewMembers.Columns["fullname"].HeaderText = "Full Name";
            dataGridViewMembers.Columns["contactno"].HeaderText = "Contact No.";
            dataGridViewMembers.Columns["schedule_name"].HeaderText = "Schedule";
            dataGridViewMembers.Columns["latest_expiry"].HeaderText = "Expires On";
            dataGridViewMembers.Columns["days_remaining"].HeaderText = "Days Left";

            if (!dataGridViewMembers.Columns.Contains("status"))
            {
                dataGridViewMembers.Columns.Add("status", "Membership Status");
            }

            // Calculate and display the status for each member
            foreach (DataGridViewRow row in dataGridViewMembers.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["days_remaining"].Value == DBNull.Value)
                {
                    row.Cells["status"].Value = "Never Paid";
                }
                else if (Convert.ToInt32(row.Cells["days_remaining"].Value) < 0)
                {
                    row.Cells["status"].Value = "Expired";
                }
                else
                {
                    row.Cells["status"].Value = "Active";
                }
            }

            dataGridViewMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        #endregion

        #region Button Click Handlers

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridViewMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to update.", "No Member Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int memberIdToUpdate = Convert.ToInt32(dataGridViewMembers.SelectedRows[0].Cells["id"].Value);

            UpdateMember updateForm = new UpdateMember();
            updateForm.MemberIdToUpdate = memberIdToUpdate;
            updateForm.ShowDialog();

            //refresh 
            LoadMemberData(txtSearchBox.Text);
        }

        private void btnDeleteMember_Click(object sender, EventArgs e)
        {
            if (dataGridViewMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member from the list to delete.", "No Member Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int memberIdToDelete = Convert.ToInt32(dataGridViewMembers.SelectedRows[0].Cells["id"].Value);
            string memberNameToDelete = dataGridViewMembers.SelectedRows[0].Cells["fullname"].Value.ToString();

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to permanently delete {memberNameToDelete}?\n\nAll of their payment records will also be deleted. This cannot be undone.",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        // The database's foreign key constraints will handle deleting associated payments.
                        string deleteQuery = "DELETE FROM members WHERE id = @id;";
                        MySqlCommand command = new MySqlCommand(deleteQuery, connection);
                        command.Parameters.AddWithValue("@id", memberIdToDelete);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Member deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while deleting the member: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // Refresh 
                    LoadMemberData(txtSearchBox.Text);
                }
            }
        }

        #endregion
    }
}