using AnimalClinicManagement.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AnimalClinicManagement
{
    public partial class Owners : Form
    {

        public static List<Owner> OwnersList = new List<Owner>();
        private Main mainForm;

        public Owners(Main main)

        {
            InitializeComponent();   // لازم يكون أول سطر
            mainForm = main;
            Pets.Items.AddRange(new object[] { "Cat", "Dog", "Bird", "Rabbit" ,"fish","other"});
            SPT.Items.AddRange(new object[] { "Grooming", "Vaccination", "Checkup", "treatment","other" });


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Owners_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (OwnersList.Count == 0)
            {
                MessageBox.Show("Please add an account first.");
                return;
            }

            Owner last = OwnersList[OwnersList.Count - 1];   // آخر عميل اتضاف

            // كتبنا الاسم كامل عشان فيه قايمة اسمها Pets كمان
            var petsForm = new Pets (mainForm);
            petsForm.SetOwner(last.Name, last.Phone);
            petsForm.Location = this.Location;
            petsForm.Show();
            this.Close();
            
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (OwnerName.Text.Trim() == "" || Phone.Text.Trim() == "" || Address.Text.Trim() == "" ||
               Pets.SelectedIndex == -1 || SPT.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!Phone.Text.Trim().All(char.IsDigit))
            {
                MessageBox.Show("Phone must contain numbers only.");
                return;
            }

            OwnersList.Add(new Owner(OwnerName.Text.Trim(), Phone.Text.Trim(),
                         Address.Text.Trim(), Pets.Text, SPT.Text));
            Accounts.Text = OwnersList.Count.ToString();   // غيري label7 لاسم label الصفر
            
            MessageBox.Show("Account added successfully.");

            OwnerName.Clear();
            Phone.Clear();
            Address.Clear();
            Pets.SelectedIndex = -1;
            SPT.SelectedIndex = -1;
            OwnerName.Focus();
        }

        private void OwnerName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
