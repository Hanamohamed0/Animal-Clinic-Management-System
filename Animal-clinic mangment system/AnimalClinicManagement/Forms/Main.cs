using AnimalClinicManagement.Forms;

namespace AnimalClinicManagement
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Owners owners = new Owners();


            owners.StartPosition = FormStartPosition.Manual;
            owners.Location = this.Location;

            owners.Show();

            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Pets pets = new Pets();


            pets.StartPosition = FormStartPosition.Manual;
            pets.Location = this.Location;

            pets.Show();

            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Doctors doctors = new Doctors();


            doctors.StartPosition = FormStartPosition.Manual;
            doctors.Location = this.Location;
            doctors.Show();

            this.Hide();
        }
    }
}
