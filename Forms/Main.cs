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
            Owners owners = new Owners(this);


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

        private void button4_Click(object sender, EventArgs e)
        {
            Appointments appointments = new Appointments();


            appointments.StartPosition = FormStartPosition.Manual;


            appointments.Location = this.Location;

            appointments.Show();

            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MedicalRecords medicalRecords = new MedicalRecords();


            medicalRecords.StartPosition = FormStartPosition.Manual;


            medicalRecords.Location = this.Location;

            medicalRecords.Show();

            this.Hide();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Payments billing = new Payments();


            billing.StartPosition = FormStartPosition.Manual;


            billing.Location = this.Location;

            billing.Show();

            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        { 
            Application.Exit();
        }
    }
    }

