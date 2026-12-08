using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AnimalClinicManagement.Forms
{
    public partial class Pets : Form
    {
        private Main mainForm;
        private Owner? currentOwner;

        public static Pet? CurrentPet;  

        public Pets(Main main)
        {
            InitializeComponent();
            mainForm = main;
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new object[] { "Grooming", "Vaccination", "Checkup", "Treatment", "Other" });

            comboBox3.Items.Clear();
            comboBox3.Items.AddRange(new object[] { "Cat", "Dog", "Bird", "Rabbit", "Fish", "Other" });

            textBox1.ReadOnly = true;   
            textBox2.ReadOnly = true;  

            button1.Click += button1_Click; 
            button2.Click += button2_Click;
        }

        
        private void Pets_Load(object sender, EventArgs e)
        {

        }
        public void SetOwner(string name, string phone)
        {
            textBox1.Text = name;
            textBox2.Text = phone;
            currentOwner = Owners.OwnersList.LastOrDefault(o => o.Name == name && o.Phone == phone);
        }
        private static void SelectByText(ComboBox box, string text)
        {
            for (int i = 0; i < box.Items.Count; i++)
            {
                if (string.Equals(box.Items[i]!.ToString()!.Trim(), text.Trim(),
                                  StringComparison.OrdinalIgnoreCase))
                {
                    box.SelectedIndex = i;
                    return;
                }
            }
        }

       
        private void button1_Click(object? sender, EventArgs e)
        {
            mainForm.Location = this.Location;
            mainForm.Show();
            this.Close();
        }

   
        private void button2_Click(object? sender, EventArgs e)
        {
            if (currentOwner == null)
            {
                MessageBox.Show("No owner selected.");
                return;
            }

            if (textBox3.Text.Trim() == "" || comboBox1.SelectedIndex == -1 ||
                comboBox2.SelectedIndex == -1 || comboBox3.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!int.TryParse(textBox4.Text, out int age))
            {
                MessageBox.Show("Age must be a number.");
                return;
            }

            try
            {
                CurrentPet = new Pet(currentOwner, textBox3.Text.Trim(), age,
                                     comboBox1.Text,    
                                     comboBox3.Text,    
                                     comboBox2.Text); 
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);   
                return;
            }

            MessageBox.Show("Pet saved.");  
        }
    }
}