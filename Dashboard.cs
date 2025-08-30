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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
           
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
          
        }

        private void toolStripContainer1_ContentPanel_Load(object sender, EventArgs e)
        {

        }

        private void removeMembersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Memberlist form3 = new Memberlist();
            form3.Show();
            this.Hide();
        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {
            Memberlist form3 = new Memberlist();
            form3.Show();
            this.Hide();
        }

        private void updateMemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Memberlist form3 = new Memberlist();
            form3.Show();
            this.Hide();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuStrip3_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void memberbtnSubmenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnmember_Click(object sender, EventArgs e)
        {
         
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void btnRegisterMember_Click(object sender, EventArgs e)
        {
            Memberlist fm3 = new Memberlist();   
            fm3.Show();
            this.Hide();
        }

        private void btnViewMembers_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked_2(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void membersToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Login form1 = new Login(); 
            form1.Show();
            this.Hide();
        }

        private void viewMemberListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Memberlist form3 = new Memberlist();
            form3.Show();   
            this.Hide();
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            Login login = new Login();  
            login.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ManageExercises manageexercisesForm = new ManageExercises();
            manageexercisesForm.Show();
            this.Hide();
        }

        private void registerNewMemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RegisterMember registerForm = new RegisterMember();
            registerForm.Show();
            this.Hide();
        }

        private void updateOrDeleteMemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateMember updateForm = new UpdateMember(); 
            updateForm.Show();  
            this.Hide();
        }

        private void paymentsDueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PaymentsForm paymentsForm = new PaymentsForm(); 
            paymentsForm.Show();
            this.Hide();
        }

        private void billCalculationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BillCalculationForm billCalculationForm = new BillCalculationForm();    
            billCalculationForm.Show();
            this.Hide();
        }

        private void addEquipmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEquipment addEquipmentForm = new AddEquipment();
            addEquipmentForm.Show();
            this.Hide();
        }

        private void avalibleEquipmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EquipmentList equipmentListForm = new EquipmentList();
            equipmentListForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Contact contact = new Contact();
            contact.Show();
            this.Hide();
        }
    }
}
