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
            Pets pets = new Pets(this);


            pets.StartPosition = FormStartPosition.Manual;
            pets.Location = this.Location;

            pets.Show();

            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Payments billing = new Payments(this);


            billing.StartPosition = FormStartPosition.Manual;


            billing.Location = this.Location;

            billing.Show();

            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

