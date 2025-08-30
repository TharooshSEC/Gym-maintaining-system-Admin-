namespace esoftGYMWindowsFormsApp1
{
    partial class ManageExercises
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageExercises));
            this.btnAddExercise = new System.Windows.Forms.Button();
            this.btnRemoveExercise = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.listBoxExercises = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnAddExercise
            // 
            this.btnAddExercise.Location = new System.Drawing.Point(206, 260);
            this.btnAddExercise.Name = "btnAddExercise";
            this.btnAddExercise.Size = new System.Drawing.Size(135, 23);
            this.btnAddExercise.TabIndex = 2;
            this.btnAddExercise.Text = "Add Exercise";
            this.btnAddExercise.UseVisualStyleBackColor = true;
            this.btnAddExercise.Click += new System.EventHandler(this.btnAddExercise_Click);
            // 
            // btnRemoveExercise
            // 
            this.btnRemoveExercise.BackColor = System.Drawing.SystemColors.Control;
            this.btnRemoveExercise.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnRemoveExercise.Location = new System.Drawing.Point(12, 260);
            this.btnRemoveExercise.Name = "btnRemoveExercise";
            this.btnRemoveExercise.Size = new System.Drawing.Size(135, 23);
            this.btnRemoveExercise.TabIndex = 2;
            this.btnRemoveExercise.Text = "Remove Exercise";
            this.btnRemoveExercise.UseVisualStyleBackColor = false;
            this.btnRemoveExercise.Click += new System.EventHandler(this.btnRemoveExercise_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(394, 260);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(110, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Schedules ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listBoxExercises
            // 
            this.listBoxExercises.BackColor = System.Drawing.Color.White;
            this.listBoxExercises.FormattingEnabled = true;
            this.listBoxExercises.ItemHeight = 16;
            this.listBoxExercises.Location = new System.Drawing.Point(0, 0);
            this.listBoxExercises.Name = "listBoxExercises";
            this.listBoxExercises.Size = new System.Drawing.Size(535, 196);
            this.listBoxExercises.TabIndex = 4;
            // 
            // ManageExercises
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(532, 341);
            this.Controls.Add(this.listBoxExercises);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnRemoveExercise);
            this.Controls.Add(this.btnAddExercise);
            this.Name = "ManageExercises";
            this.Text = "ManageExercises";
            this.Load += new System.EventHandler(this.ManageExercises_Load_1);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnAddExercise;
        private System.Windows.Forms.Button btnRemoveExercise;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox listBoxExercises;
    }
}