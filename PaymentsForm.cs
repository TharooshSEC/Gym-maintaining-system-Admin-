using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace esoftGYMWindowsFormsApp1
{
    public partial class PaymentsForm : Form
    {
        string connectionString = "server=localhost;database=esoftgym;uid=root;pwd=Tharoosh1234;";

        public PaymentsForm()
        {
            InitializeComponent();
        }

        //FORM LOAD 
        private void PaymentsForm_Load(object sender, EventArgs e)
        {
            LoadPaymentStatusData(); 
        }

        //DATA LOADING
        private void LoadPaymentStatusData()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    string query = @"
                        SELECT
                            m.id,
                            m.fullname,
                            MAX(p.expiry_date) AS latest_expiry,
                            DATEDIFF(MAX(p.expiry_date), CURDATE()) AS days_remaining
                        FROM
                            members m
                        LEFT JOIN
                            payments p ON m.id = p.member_id
                        GROUP BY
                            m.id, m.fullname
                        ORDER BY
                            days_remaining;";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewPayments.DataSource = dataTable;

                    FormatPaymentGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payment data: " + ex.Message);
            }
        }

        //GRID FORMATTING
        private void FormatPaymentGrid()
        {
            //column headers
            dataGridViewPayments.Columns["id"].HeaderText = "Member ID";
            dataGridViewPayments.Columns["fullname"].HeaderText = "Full Name";
            dataGridViewPayments.Columns["latest_expiry"].HeaderText = "Membership Expires On";
            dataGridViewPayments.Columns["days_remaining"].HeaderText = "Days Remaining";

            if (!dataGridViewPayments.Columns.Contains("status"))
            {
                dataGridViewPayments.Columns.Add("status", "Status");
            }

            foreach (DataGridViewRow row in dataGridViewPayments.Rows)
            {
                if (row.IsNewRow) continue; // Skip new/empty row at bottom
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
            dataGridViewPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (dataGridViewPayments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member to record a payment for.", "No Member Selected");
                return;
            }

            int memberId = Convert.ToInt32(dataGridViewPayments.SelectedRows[0].Cells["id"].Value);
            string memberName = dataGridViewPayments.SelectedRows[0].Cells["fullname"].Value.ToString();

            DialogResult confirm = MessageBox.Show($"Record a new 30-day membership payment for {memberName}?", "Confirm Payment", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        string insertQuery = @"
                            INSERT INTO payments (member_id, payment_date, expiry_date, amount_paid)
                            VALUES (@member_id, CURDATE(), DATE_ADD(CURDATE(), INTERVAL 30 DAY), @amount);";

                        MySqlCommand command = new MySqlCommand(insertQuery, connection);
                        command.Parameters.AddWithValue("@member_id", memberId);
                        command.Parameters.AddWithValue("@amount", 50.00); // Example

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Payment recorded successfully!");
                        LoadPaymentStatusData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error recording payment: " + ex.Message);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();  
            dashboard.Show();
            this.Hide(); 
        }

        
    }
}