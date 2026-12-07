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
            panel1 = new Panel();
            label8 = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(63, 69);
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
            Next.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Next.Location = new Point(748, 560);
            Next.Margin = new Padding(4);
            Next.Name = "Next";
            Next.Size = new Size(220, 46);
            Next.TabIndex = 1;
            Next.Text = "Next>";
            Next.UseVisualStyleBackColor = false;
            Next.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(63, 110);
            label2.Name = "label2";
            label2.Size = new Size(71, 28);
            label2.TabIndex = 2;
            label2.Text = "Phone";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(49, 156);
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
            label4.Location = new Point(29, 222);
            label4.Name = "label4";
            label4.Size = new Size(90, 28);
            label4.TabIndex = 4;
            label4.Text = "Services";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(63, 268);
            label5.Name = "label5";
            label5.Size = new Size(51, 28);
            label5.TabIndex = 5;
            label5.Text = "Pets";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(63, 313);
            label6.Name = "label6";
            label6.Size = new Size(54, 28);
            label6.TabIndex = 6;
            label6.Text = "S.P.T";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(20, 394);
            label7.Name = "label7";
            label7.Size = new Size(162, 28);
            label7.TabIndex = 7;
            label7.Text = "NO.of accounts:";
            // 
            // OwnerName
            // 
            OwnerName.BackColor = Color.Lavender;
            OwnerName.Location = new Point(142, 68);
            OwnerName.Name = "OwnerName";
            OwnerName.Size = new Size(598, 29);
            OwnerName.TabIndex = 8;
            // 
            // Phone
            // 
            Phone.BackColor = Color.Lavender;
            Phone.Location = new Point(142, 109);
            Phone.Name = "Phone";
            Phone.Size = new Size(598, 29);
            Phone.TabIndex = 9;
            // 
            // Address
            // 
            Address.BackColor = Color.Lavender;
            Address.Location = new Point(142, 155);
            Address.Name = "Address";
            Address.Size = new Size(598, 29);
            Address.TabIndex = 10;
            // 
            // Pets
            // 
            Pets.BackColor = Color.Lavender;
            Pets.FormattingEnabled = true;
            Pets.Location = new Point(142, 267);
            Pets.Name = "Pets";
            Pets.Size = new Size(598, 29);
            Pets.TabIndex = 11;
            // 
            // SPT
            // 
            SPT.BackColor = Color.Lavender;
            SPT.FormattingEnabled = true;
            SPT.Location = new Point(142, 312);
            SPT.Name = "SPT";
            SPT.Size = new Size(598, 29);
            SPT.TabIndex = 12;
            // 
            // Add
            // 
            Add.BackColor = Color.FromArgb(156, 107, 152);
            Add.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Add.Location = new Point(667, 382);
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
            Accounts.Location = new Point(201, 394);
            Accounts.Name = "Accounts";
            Accounts.Size = new Size(24, 28);
            Accounts.TabIndex = 14;
            Accounts.Text = "0";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(Accounts);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(Add);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(SPT);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(OwnerName);
            panel1.Controls.Add(Address);
            panel1.Controls.Add(Pets);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(Phone);
            panel1.Controls.Add(label7);
            panel1.Location = new Point(64, 32);
            panel1.Name = "panel1";
            panel1.Size = new Size(846, 489);
            panel1.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(157, 107, 152);
            label8.Location = new Point(20, 20);
            label8.Name = "label8";
            label8.Size = new Size(138, 28);
            label8.TabIndex = 15;
            label8.Text = "Owner's info ";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(157, 107, 152);
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1.Location = new Point(42, 560);
            button1.Name = "button1";
            button1.Size = new Size(259, 46);
            button1.TabIndex = 16;
            button1.Text = "< Back";
            button1.UseVisualStyleBackColor = false;
            // 
            // Owners
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1029, 630);
            Controls.Add(button1);
            Controls.Add(panel1);
            Controls.Add(Next);
            Margin = new Padding(4);
            Name = "Owners";
            Text = "Owners";
            Load += Owners_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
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
        private Panel panel1;
        private Label label8;
        private Button button1;
    }
}