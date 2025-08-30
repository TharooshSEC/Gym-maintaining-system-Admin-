using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Globalization; 
using System.Windows.Forms;
namespace esoftGYMWindowsFormsApp1
{
    public partial class BillCalculationForm : Form
    {
        string connectionString = "server=localhost;database=esoftgym;uid=root;pwd=Tharoosh1234;";

        public BillCalculationForm()
        {
            InitializeComponent();
        }

        private void BillCalculationForm_Load(object sender, EventArgs e)
        {
            LoadMembersIntoComboBox();
        }

        private void LoadMembersIntoComboBox()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    string query = "SELECT id, fullname FROM members ORDER BY fullname;";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbMembers.DataSource = dt;
                    cmbMembers.DisplayMember = "fullname";
                    cmbMembers.ValueMember = "id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members: " + ex.Message);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (cmbMembers.SelectedValue == null)
            {
                MessageBox.Show("Please select a member from the list.", "No Member Selected");
                return;
            }

            int selectedMemberId = Convert.ToInt32(cmbMembers.SelectedValue);

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    string query = @"
                        SELECT
                            mp.plan_name,
                            mp.price,
                            DATEDIFF(MAX(p.expiry_date), CURDATE()) AS days_remaining
                        FROM
                            members m
                        LEFT JOIN
                            membership_plans mp ON m.plan_id = mp.plan_id
                        LEFT JOIN
                            payments p ON m.id = p.member_id
                        WHERE
                            m.id = @member_id
                        GROUP BY
                            mp.plan_name, mp.price;";

                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@member_id", selectedMemberId);

                    connection.Open();
                    MySqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        if (reader["plan_name"] == DBNull.Value)
                        {
                            MessageBox.Show("This member has not been assigned a membership plan.", "No Plan Found");
                            txtPlanName.Text = "N/A";
                            txtStatus.Text = "N/A";
                            txtAmountDue.Text = "N/A";
                            return;
                        }

                        txtPlanName.Text = reader["plan_name"].ToString();
                        decimal price = Convert.ToDecimal(reader["price"]);

                        string status;
                        decimal amountDue;

                        if (reader["days_remaining"] == DBNull.Value || Convert.ToInt32(reader["days_remaining"]) < 0)
                        {
                            status = "Expired / Payment Due";
                            amountDue = price;
                        }
                        else
                        {
                            status = "Active";
                            amountDue = 0.00m;
                        }

                        txtStatus.Text = status;
                        txtAmountDue.Text = string.Format("Rs. {0:N2}", amountDue);
                    }
                    else
                    {
                        //handles a member who exists but has no plan
                        txtPlanName.Text = "Plan not found";
                        txtStatus.Text = "N/A";
                        txtAmountDue.Text = "N/A";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating bill: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}