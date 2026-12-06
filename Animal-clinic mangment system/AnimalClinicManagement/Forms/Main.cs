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
    }
}
