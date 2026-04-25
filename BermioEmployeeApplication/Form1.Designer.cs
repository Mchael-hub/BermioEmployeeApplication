using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BermioEmployeeApplication
{
    partial class frmEmployeeDatabase
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            txtPosition = new TextBox();
            button2 = new Button();
            label6 = new Label();
            txtLastName = new TextBox();
            label5 = new Label();
            txtFirstName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txtEmployeeID = new TextBox();
            dgvEmployees = new DataGridView();
            label2 = new Label();
            button3 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(9, 0, 91);
            panel1.Controls.Add(txtPosition);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtLastName);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtFirstName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtEmployeeID);
            panel1.Location = new Point(0, -5);
            panel1.Name = "panel1";
            panel1.Size = new Size(264, 657);
            panel1.TabIndex = 0;
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(6, 263);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(232, 23);
            txtPosition.TabIndex = 12;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(9, 0, 91);
            button2.ForeColor = Color.FromArgb(227, 224, 190);
            button2.Location = new Point(56, 363);
            button2.Name = "button2";
            button2.Size = new Size(115, 42);
            button2.TabIndex = 11;
            button2.Text = "SUBMIT";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.FromArgb(227, 224, 190);
            label6.Location = new Point(6, 233);
            label6.Name = "label6";
            label6.Size = new Size(60, 15);
            label6.TabIndex = 8;
            label6.Text = "POSITION";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(6, 194);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(232, 23);
            txtLastName.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.FromArgb(227, 224, 190);
            label5.Location = new Point(6, 168);
            label5.Name = "label5";
            label5.Size = new Size(71, 15);
            label5.TabIndex = 6;
            label5.Text = "LAST NAME";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(6, 119);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(232, 23);
            txtFirstName.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.FromArgb(227, 224, 190);
            label4.Location = new Point(6, 92);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 4;
            label4.Text = "FIRST NAME";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.FromArgb(227, 224, 190);
            label3.Location = new Point(6, 26);
            label3.Name = "label3";
            label3.Size = new Size(79, 15);
            label3.TabIndex = 3;
            label3.Text = "EMPLOYEE ID";
            // 
            // txtEmployeeID
            // 
            txtEmployeeID.Location = new Point(6, 50);
            txtEmployeeID.Name = "txtEmployeeID";
            txtEmployeeID.Size = new Size(232, 23);
            txtEmployeeID.TabIndex = 2;
            // 
            // dgvEmployees
            // 
            dgvEmployees.BackgroundColor = Color.White;
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.Location = new Point(282, 189);
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.Size = new Size(836, 276);
            dgvEmployees.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new System.Drawing.Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(227, 224, 190);
            label2.Location = new Point(282, 136);
            label2.Name = "label2";
            label2.Size = new Size(237, 32);
            label2.TabIndex = 3;
            label2.Text = "DATA OF EMPLOYEES";
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(74, 0, 52);
            button3.ForeColor = Color.FromArgb(227, 224, 190);
            button3.Location = new Point(1003, 485);
            button3.Name = "button3";
            button3.Size = new Size(115, 42);
            button3.TabIndex = 13;
            button3.Text = "CLEAR";
            button3.UseVisualStyleBackColor = false;
            // 
            // frmEmployeeDatabase
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(74, 0, 52);
            ClientSize = new Size(1143, 653);
            Controls.Add(button3);
            Controls.Add(label2);
            Controls.Add(dgvEmployees);
            Controls.Add(panel1);
            Name = "frmEmployeeDatabase";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private DataGridView dgvEmployees;
        private TextBox txtEmployeeID;
        private Label label6;
        private TextBox txtLastName;
        private Label label5;
        private TextBox txtFirstName;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button button2;
        private TextBox txtPosition;
        private Button button3;
    }
}