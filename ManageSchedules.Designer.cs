namespace esoftGYMWindowsFormsApp1
{
    partial class ManageSchedules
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageSchedules));
            this.listBoxSchedules = new System.Windows.Forms.ListBox();
            this.btnAddSchedule = new System.Windows.Forms.Button();
            this.btnRemoveSchedule = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listBoxAssigned = new System.Windows.Forms.CheckedListBox();
            this.btnSaveChanges = new System.Windows.Forms.Button();
            this.btnBackToDashboard = new System.Windows.Forms.Button();
            this.listBoxAvailable = new System.Windows.Forms.ListBox();
            this.btnAddToSchedule = new System.Windows.Forms.Button();
            this.btnRemoveFromSchedule = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBoxSchedules
            // 
            this.listBoxSchedules.FormattingEnabled = true;
            this.listBoxSchedules.ItemHeight = 16;
            this.listBoxSchedules.Location = new System.Drawing.Point(7, 56);
            this.listBoxSchedules.Name = "listBoxSchedules";
            this.listBoxSchedules.Size = new System.Drawing.Size(308, 180);
            this.listBoxSchedules.TabIndex = 0;
            this.listBoxSchedules.SelectedIndexChanged += new System.EventHandler(this.listBoxSchedules_SelectedIndexChanged);
            // 
            // btnAddSchedule
            // 
            this.btnAddSchedule.Location = new System.Drawing.Point(7, 337);
            this.btnAddSchedule.Name = "btnAddSchedule";
            this.btnAddSchedule.Size = new System.Drawing.Size(163, 23);
            this.btnAddSchedule.TabIndex = 1;
            this.btnAddSchedule.Text = "Add Schedule";
            this.btnAddSchedule.UseVisualStyleBackColor = true;
            this.btnAddSchedule.Click += new System.EventHandler(this.btnAddSchedule_Click);
            // 
            // btnRemoveSchedule
            // 
            this.btnRemoveSchedule.Location = new System.Drawing.Point(209, 337);
            this.btnRemoveSchedule.Name = "btnRemoveSchedule";
            this.btnRemoveSchedule.Size = new System.Drawing.Size(163, 23);
            this.btnRemoveSchedule.TabIndex = 1;
            this.btnRemoveSchedule.Text = "Remove Schedule";
            this.btnRemoveSchedule.UseVisualStyleBackColor = true;
            this.btnRemoveSchedule.Click += new System.EventHandler(this.btnRemoveSchedule_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(430, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Exercises for selected schedule";
            // 
            // listBoxAssigned
            // 
            this.listBoxAssigned.FormattingEnabled = true;
            this.listBoxAssigned.Location = new System.Drawing.Point(321, 56);
            this.listBoxAssigned.Name = "listBoxAssigned";
            this.listBoxAssigned.Size = new System.Drawing.Size(180, 174);
            this.listBoxAssigned.TabIndex = 3;
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.Location = new System.Drawing.Point(558, 337);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(177, 23);
            this.btnSaveChanges.TabIndex = 4;
            this.btnSaveChanges.Text = "Save Changes";
            this.btnSaveChanges.UseVisualStyleBackColor = true;
            this.btnSaveChanges.Click += new System.EventHandler(this.btnSaveChanges_Click);
            // 
            // btnBackToDashboard
            // 
            this.btnBackToDashboard.Location = new System.Drawing.Point(12, 12);
            this.btnBackToDashboard.Name = "btnBackToDashboard";
            this.btnBackToDashboard.Size = new System.Drawing.Size(360, 25);
            this.btnBackToDashboard.TabIndex = 5;
            this.btnBackToDashboard.Text = "Back to Dashboard";
            this.btnBackToDashboard.UseVisualStyleBackColor = true;
            this.btnBackToDashboard.Click += new System.EventHandler(this.btnBackToDashboard_Click_1);
            // 
            // listBoxAvailable
            // 
            this.listBoxAvailable.FormattingEnabled = true;
            this.listBoxAvailable.ItemHeight = 16;
            this.listBoxAvailable.Location = new System.Drawing.Point(588, 56);
            this.listBoxAvailable.Name = "listBoxAvailable";
            this.listBoxAvailable.Size = new System.Drawing.Size(204, 180);
            this.listBoxAvailable.TabIndex = 7;
            // 
            // btnAddToSchedule
            // 
            this.btnAddToSchedule.Location = new System.Drawing.Point(509, 176);
            this.btnAddToSchedule.Name = "btnAddToSchedule";
            this.btnAddToSchedule.Size = new System.Drawing.Size(75, 23);
            this.btnAddToSchedule.TabIndex = 8;
            this.btnAddToSchedule.Text = "<";
            this.btnAddToSchedule.UseVisualStyleBackColor = true;
            this.btnAddToSchedule.Click += new System.EventHandler(this.btnAddToSchedule_Click);
            // 
            // btnRemoveFromSchedule
            // 
            this.btnRemoveFromSchedule.Location = new System.Drawing.Point(507, 77);
            this.btnRemoveFromSchedule.Name = "btnRemoveFromSchedule";
            this.btnRemoveFromSchedule.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveFromSchedule.TabIndex = 8;
            this.btnRemoveFromSchedule.Text = ">";
            this.btnRemoveFromSchedule.UseVisualStyleBackColor = true;
            this.btnRemoveFromSchedule.Click += new System.EventHandler(this.btnRemoveFromSchedule_Click);
            // 
            // ManageSchedules
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 392);
            this.Controls.Add(this.btnRemoveFromSchedule);
            this.Controls.Add(this.btnAddToSchedule);
            this.Controls.Add(this.listBoxAvailable);
            this.Controls.Add(this.btnBackToDashboard);
            this.Controls.Add(this.btnSaveChanges);
            this.Controls.Add(this.listBoxAssigned);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRemoveSchedule);
            this.Controls.Add(this.btnAddSchedule);
            this.Controls.Add(this.listBoxSchedules);
            this.Name = "ManageSchedules";
            this.Text = "ManageSchedules";
            this.Load += new System.EventHandler(this.ManageSchedules_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxSchedules;
        private System.Windows.Forms.Button btnAddSchedule;
        private System.Windows.Forms.Button btnRemoveSchedule;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckedListBox listBoxAssigned;
        private System.Windows.Forms.Button btnSaveChanges;
        private System.Windows.Forms.Button btnBackToDashboard;
        private System.Windows.Forms.ListBox listBoxAvailable;
        private System.Windows.Forms.Button btnAddToSchedule;
        private System.Windows.Forms.Button btnRemoveFromSchedule;
    }
}