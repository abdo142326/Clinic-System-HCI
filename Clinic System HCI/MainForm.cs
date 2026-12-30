namespace Clinic_System_HCI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnDepartments_Click(object sender, EventArgs e)
        {

        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            using var form = new AppointmentsForm();
            form.ShowDialog();
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {

        }

        private void btnReports_Click(object sender, EventArgs e)
        {

        }

        private void btnDoctors_Click(object sender, EventArgs e)
           
        {
            using var form = new DoctorsForm();
            form.ShowDialog();
        }
        private void btnPatients_Click(object sender, EventArgs e)
        {
            using var form = new PatientsForm();
            form.ShowDialog();
        }
    }
}
