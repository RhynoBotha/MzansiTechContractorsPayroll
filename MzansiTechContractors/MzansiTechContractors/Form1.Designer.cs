namespace MzansiTechContractors
{
    partial class Form1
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
            txtName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtHours = new TextBox();
            label3 = new Label();
            txtDependants = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtGrossPay = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtNetPay = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            txtPaye = new TextBox();
            txtUIF = new TextBox();
            txtmembership = new TextBox();
            txtTotalDeduct = new TextBox();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(253, 127);
            txtName.Name = "txtName";
            txtName.Size = new Size(212, 27);
            txtName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(322, 33);
            label1.Name = "label1";
            label1.Size = new Size(360, 41);
            label1.TabIndex = 1;
            label1.Text = "Mzansi Tech Contractors";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(67, 123);
            label2.Name = "label2";
            label2.Size = new Size(180, 28);
            label2.TabIndex = 2;
            label2.Text = "Contractor Name:";
            // 
            // txtHours
            // 
            txtHours.Location = new Point(253, 219);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(212, 27);
            txtHours.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(95, 215);
            label3.Name = "label3";
            label3.Size = new Size(152, 28);
            label3.TabIndex = 4;
            label3.Text = "Hours Worked:";
            // 
            // txtDependants
            // 
            txtDependants.Location = new Point(253, 305);
            txtDependants.Name = "txtDependants";
            txtDependants.Size = new Size(212, 27);
            txtDependants.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(8, 301);
            label4.Name = "label4";
            label4.Size = new Size(239, 28);
            label4.TabIndex = 6;
            label4.Text = "Number of Dependants:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(641, 119);
            label5.Name = "label5";
            label5.Size = new Size(109, 28);
            label5.TabIndex = 7;
            label5.Text = "Gross Pay:";
            label5.Click += label5_Click;
            // 
            // txtGrossPay
            // 
            txtGrossPay.Location = new Point(756, 123);
            txtGrossPay.Name = "txtGrossPay";
            txtGrossPay.ReadOnly = true;
            txtGrossPay.Size = new Size(216, 27);
            txtGrossPay.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(583, 171);
            label6.Name = "label6";
            label6.Size = new Size(167, 28);
            label6.TabIndex = 9;
            label6.Text = "PAYE Deduction:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(599, 219);
            label7.Name = "label7";
            label7.Size = new Size(151, 28);
            label7.TabIndex = 11;
            label7.Text = "UIF Deduction:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ButtonHighlight;
            label8.Location = new Point(577, 264);
            label8.Name = "label8";
            label8.Size = new Size(173, 28);
            label8.TabIndex = 13;
            label8.Text = "Membership Fee:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ButtonFace;
            label9.Location = new Point(573, 317);
            label9.Name = "label9";
            label9.Size = new Size(177, 28);
            label9.TabIndex = 15;
            label9.Text = "Total Deductions:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ButtonFace;
            label10.Location = new Point(658, 362);
            label10.Name = "label10";
            label10.Size = new Size(92, 28);
            label10.TabIndex = 17;
            label10.Text = "Net Pay:";
            // 
            // txtNetPay
            // 
            txtNetPay.Location = new Point(756, 366);
            txtNetPay.Name = "txtNetPay";
            txtNetPay.ReadOnly = true;
            txtNetPay.Size = new Size(216, 27);
            txtNetPay.TabIndex = 18;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(87, 413);
            button1.Name = "button1";
            button1.Size = new Size(160, 54);
            button1.TabIndex = 19;
            button1.Text = "Calculate Net Pay";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(267, 413);
            button2.Name = "button2";
            button2.Size = new Size(110, 54);
            button2.TabIndex = 20;
            button2.Text = "Reset";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(413, 413);
            button3.Name = "button3";
            button3.Size = new Size(110, 54);
            button3.TabIndex = 21;
            button3.Text = "Exit";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // txtPaye
            // 
            txtPaye.Location = new Point(756, 175);
            txtPaye.Name = "txtPaye";
            txtPaye.ReadOnly = true;
            txtPaye.Size = new Size(216, 27);
            txtPaye.TabIndex = 22;
            // 
            // txtUIF
            // 
            txtUIF.Location = new Point(756, 223);
            txtUIF.Name = "txtUIF";
            txtUIF.ReadOnly = true;
            txtUIF.Size = new Size(215, 27);
            txtUIF.TabIndex = 23;
            // 
            // txtmembership
            // 
            txtmembership.Location = new Point(756, 268);
            txtmembership.Name = "txtmembership";
            txtmembership.ReadOnly = true;
            txtmembership.Size = new Size(216, 27);
            txtmembership.TabIndex = 24;
            // 
            // txtTotalDeduct
            // 
            txtTotalDeduct.Location = new Point(756, 321);
            txtTotalDeduct.Name = "txtTotalDeduct";
            txtTotalDeduct.ReadOnly = true;
            txtTotalDeduct.Size = new Size(216, 27);
            txtTotalDeduct.TabIndex = 25;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(1207, 564);
            Controls.Add(txtTotalDeduct);
            Controls.Add(txtmembership);
            Controls.Add(txtUIF);
            Controls.Add(txtPaye);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtNetPay);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtGrossPay);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtDependants);
            Controls.Add(label3);
            Controls.Add(txtHours);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtName);
            Name = "Form1";
            Text = "Mzansi Tech Contractors Payroll System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Label label1;
        private Label label2;
        private TextBox txtHours;
        private Label label3;
        private TextBox txtDependants;
        private Label label4;
        private Label label5;
        private TextBox txtGrossPay;
        private Label label6;
        private TextBox textBox3;
        private Label label7;
        private TextBox textBox4;
        private Label label8;
        private TextBox textBox5;
        private Label label9;
        private TextBox textBox6;
        private Label label10;
        private TextBox txtNetPay;
        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox txtPaye;
        private TextBox txtUIF;
        private TextBox txtmembership;
        private TextBox txtTotalDeduct;
    }
}
