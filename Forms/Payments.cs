using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AnimalClinicManagement.Forms
{
    public partial class Payments : Form
    {
        private Main mainForm;

        public Payments(Main main)
        {
            InitializeComponent();
            mainForm = main;

            textBox1.ReadOnly = true;

            button1.Click += button1_Click;   
            button2.Click += button2_Click;  

            ShowPetData();
        }

      
        private void ShowPetData()
        {
            Pet? pet = Pets.CurrentPet;
            if (pet == null) return;

            Payment payment = new Payment(pet);  

            label2.Text = payment.Pet.Owner.Name;
            label5.Text = payment.Pet.Name + " (" + payment.Pet.Type + ")";
            label6.Text = payment.Pet.Service;
            textBox1.Text = payment.Total.ToString("0.##") + " EGP";
        }

       
        private void button1_Click(object? sender, EventArgs e)
        {
            Pet? pet = Pets.CurrentPet;

            Pets petsForm = new Pets(mainForm);
            if (pet != null)
                petsForm.SetOwner(pet.Owner.Name, pet.Owner.Phone);

            petsForm.StartPosition = FormStartPosition.Manual;
            petsForm.Location = this.Location;
            petsForm.Show();
            this.Close();
        }

        
        private void button2_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Thank you!");
            Pets.CurrentPet = null;

            mainForm.Location = this.Location;
            mainForm.Show();
            this.Close();
        }

        

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel1_Paint_1(object sender, PaintEventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }

}