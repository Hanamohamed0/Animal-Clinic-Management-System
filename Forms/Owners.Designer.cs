namespace AnimalClinicManagement
{
    partial class Owners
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
            label1 = new Label();
            Next = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            OwnerName = new TextBox();
            Phone = new TextBox();
            Address = new TextBox();
            Pets = new ComboBox();
            SPT = new ComboBox();
            Add = new Button();
            Accounts = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(24, 77);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(68, 28);
            label1.TabIndex = 0;
            label1.Text = "Name";
            label1.Click += label1_Click;
            // 
            // Next
            // 
            Next.BackColor = Color.FromArgb(156, 107, 152);
            Next.Location = new Point(360, 524);
            Next.Margin = new Padding(4);
            Next.Name = "Next";
            Next.Size = new Size(257, 57);
            Next.TabIndex = 1;
            Next.Text = "Next";
            Next.UseVisualStyleBackColor = false;
            Next.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(23, 127);
            label2.Name = "label2";
            label2.Size = new Size(71, 28);
            label2.TabIndex = 2;
            label2.Text = "Phone";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(24, 176);
            label3.Name = "label3";
            label3.Size = new Size(87, 28);
            label3.TabIndex = 3;
            label3.Text = "Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(156, 107, 152);
            label4.Location = new Point(12, 227);
            label4.Name = "label4";
            label4.Size = new Size(90, 28);
            label4.TabIndex = 4;
            label4.Text = "Services";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(36, 274);
            label5.Name = "label5";
            label5.Size = new Size(51, 28);
            label5.TabIndex = 5;
            label5.Text = "Pets";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(32, 329);
            label6.Name = "label6";
            label6.Size = new Size(54, 28);
            label6.TabIndex = 6;
            label6.Text = "S.P.T";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(32, 400);
            label7.Name = "label7";
            label7.Size = new Size(162, 28);
            label7.TabIndex = 7;
            label7.Text = "NO.of accounts:";
            // 
            // OwnerName
            // 
            OwnerName.Location = new Point(111, 80);
            OwnerName.Name = "OwnerName";
            OwnerName.Size = new Size(810, 29);
            OwnerName.TabIndex = 8;
            // 
            // Phone
            // 
            Phone.Location = new Point(111, 120);
            Phone.Name = "Phone";
            Phone.Size = new Size(810, 29);
            Phone.TabIndex = 9;
            // 
            // Address
            // 
            Address.Location = new Point(111, 174);
            Address.Name = "Address";
            Address.Size = new Size(810, 29);
            Address.TabIndex = 10;
            // 
            // Pets
            // 
            Pets.FormattingEnabled = true;
            Pets.Location = new Point(111, 267);
            Pets.Name = "Pets";
            Pets.Size = new Size(810, 29);
            Pets.TabIndex = 11;
            // 
            // SPT
            // 
            SPT.FormattingEnabled = true;
            SPT.Location = new Point(111, 321);
            SPT.Name = "SPT";
            SPT.Size = new Size(810, 29);
            SPT.TabIndex = 12;
            // 
            // Add
            // 
            Add.BackColor = Color.FromArgb(156, 107, 152);
            Add.Location = new Point(863, 389);
            Add.Name = "Add";
            Add.Size = new Size(130, 56);
            Add.TabIndex = 13;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = false;
            Add.Click += Add_Click;
            // 
            // Accounts
            // 
            Accounts.AutoSize = true;
            Accounts.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Accounts.Location = new Point(189, 400);
            Accounts.Name = "Accounts";
            Accounts.Size = new Size(24, 28);
            Accounts.TabIndex = 14;
            Accounts.Text = "0";
            // 
            // Owners
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1029, 630);
            Controls.Add(Accounts);
            Controls.Add(Add);
            Controls.Add(SPT);
            Controls.Add(Pets);
            Controls.Add(Address);
            Controls.Add(Phone);
            Controls.Add(OwnerName);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Next);
            Controls.Add(label1);
            Margin = new Padding(4);
            Name = "Owners";
            Text = "Owners";
            Load += Owners_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button Next;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox OwnerName;
        private TextBox Phone;
        private TextBox Address;
        private ComboBox Pets;
        private ComboBox SPT;
        private Button Add;
        private Label Accounts;
    }
}