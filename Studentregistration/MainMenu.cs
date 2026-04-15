namespace Studentregistration
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentRegistration f = new StudentRegistration();
            f.Show();
            this.Hide(); // Hide main menu
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StudentList f = new StudentList();
            f.Show();
            this.Hide(); // Hide main menu
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {

        }
    }
}