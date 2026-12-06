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
        private Main mainForm;

        public Owners(Main main)
        {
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

       
    }
}
