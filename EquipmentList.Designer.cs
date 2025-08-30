namespace esoftGYMWindowsFormsApp1
{
    partial class EquipmentList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewEquipment = new System.Windows.Forms.DataGridView();
            this.btnBackToDashboard = new System.Windows.Forms.Button();
            this.btnMarkMaintained = new System.Windows.Forms.Button();
            this.btnAddEquipment = new System.Windows.Forms.Button();
            this.btnToggleService = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearchEquipment = new System.Windows.Forms.TextBox();
            this.btnRemoveEquipment = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEquipment)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewEquipment
            // 
            this.dataGridViewEquipment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEquipment.Location = new System.Drawing.Point(0, 62);
            this.dataGridViewEquipment.Name = "dataGridViewEquipment";
            this.dataGridViewEquipment.RowHeadersWidth = 51;
            this.dataGridViewEquipment.RowTemplate.Height = 24;
            this.dataGridViewEquipment.Size = new System.Drawing.Size(1138, 414);
            this.dataGridViewEquipment.TabIndex = 0;
            // 
            // btnBackToDashboard
            // 
            this.btnBackToDashboard.Location = new System.Drawing.Point(38, 503);
            this.btnBackToDashboard.Name = "btnBackToDashboard";
            this.btnBackToDashboard.Size = new System.Drawing.Size(160, 23);
            this.btnBackToDashboard.TabIndex = 1;
            this.btnBackToDashboard.Text = "Back to Dashboard";
            this.btnBackToDashboard.UseVisualStyleBackColor = true;
            this.btnBackToDashboard.Click += new System.EventHandler(this.btnBackToDashboard_Click);
            // 
            // btnMarkMaintained
            // 
            this.btnMarkMaintained.Location = new System.Drawing.Point(757, 503);
            this.btnMarkMaintained.Name = "btnMarkMaintained";
            this.btnMarkMaintained.Size = new System.Drawing.Size(148, 23);
            this.btnMarkMaintained.TabIndex = 1;
            this.btnMarkMaintained.Text = "Mark as Maintained";
            this.btnMarkMaintained.UseVisualStyleBackColor = true;
            this.btnMarkMaintained.Click += new System.EventHandler(this.btnMarkMaintained_Click);
            // 
            // btnAddEquipment
            // 
            this.btnAddEquipment.Location = new System.Drawing.Point(947, 503);
            this.btnAddEquipment.Name = "btnAddEquipment";
            this.btnAddEquipment.Size = new System.Drawing.Size(169, 23);
            this.btnAddEquipment.TabIndex = 1;
            this.btnAddEquipment.Text = "Add New Equipment";
            this.btnAddEquipment.UseVisualStyleBackColor = true;
            this.btnAddEquipment.Click += new System.EventHandler(this.btnAddEquipment_Click);
            // 
            // btnToggleService
            // 
            this.btnToggleService.Location = new System.Drawing.Point(557, 503);
            this.btnToggleService.Name = "btnToggleService";
            this.btnToggleService.Size = new System.Drawing.Size(159, 23);
            this.btnToggleService.TabIndex = 2;
            this.btnToggleService.Text = "Toggle Service Status";
            this.btnToggleService.UseVisualStyleBackColor = true;
            this.btnToggleService.Click += new System.EventHandler(this.btnToggleService_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(80, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Search Equipment";
            // 
            // txtSearchEquipment
            // 
            this.txtSearchEquipment.Location = new System.Drawing.Point(216, 23);
            this.txtSearchEquipment.Name = "txtSearchEquipment";
            this.txtSearchEquipment.Size = new System.Drawing.Size(161, 22);
            this.txtSearchEquipment.TabIndex = 4;
            this.txtSearchEquipment.TextChanged += new System.EventHandler(this.txtSearchEquipment_TextChanged);
            // 
            // btnRemoveEquipment
            // 
            this.btnRemoveEquipment.Location = new System.Drawing.Point(361, 503);
            this.btnRemoveEquipment.Name = "btnRemoveEquipment";
            this.btnRemoveEquipment.Size = new System.Drawing.Size(159, 23);
            this.btnRemoveEquipment.TabIndex = 5;
            this.btnRemoveEquipment.Text = "Remove Equipment";
            this.btnRemoveEquipment.UseVisualStyleBackColor = true;
            this.btnRemoveEquipment.Click += new System.EventHandler(this.btnRemoveEquipment_Click);
            // 
            // EquipmentList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1140, 551);
            this.Controls.Add(this.btnRemoveEquipment);
            this.Controls.Add(this.txtSearchEquipment);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnToggleService);
            this.Controls.Add(this.btnAddEquipment);
            this.Controls.Add(this.btnMarkMaintained);
            this.Controls.Add(this.btnBackToDashboard);
            this.Controls.Add(this.dataGridViewEquipment);
            this.Name = "EquipmentList";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.EquipmentList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEquipment)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewEquipment;
        private System.Windows.Forms.Button btnBackToDashboard;
        private System.Windows.Forms.Button btnMarkMaintained;
        private System.Windows.Forms.Button btnAddEquipment;
        private System.Windows.Forms.Button btnToggleService;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearchEquipment;
        private System.Windows.Forms.Button btnRemoveEquipment;
    }
}