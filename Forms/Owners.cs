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
            Pets.Items.AddRange(new object[] { "Cat", "Dog", "Bird", "Rabbit" });
            SPT.Items.AddRange(new object[] { "Grooming", "Vaccination", "Checkup", "Boarding" });

            InitializeComponent();
            mainForm = main;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Owners_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            mainForm.Location = this.Location;
            mainForm.Show();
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

            label7.Text = "NO.of accounts: " + OwnersList.Count;   // label العدد
            MessageBox.Show("Account added successfully.");

            OwnerName.Clear();
            Phone.Clear();
            Address.Clear();
            Pets.SelectedIndex = -1;
            SPT.SelectedIndex = -1;
            OwnerName.Focus();
        }
    }
}
