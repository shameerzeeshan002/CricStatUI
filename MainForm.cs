namespace CricStatUI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void ButtonLogout_Click(object sender, EventArgs e)
        {
            Session.Role = "";
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();

        }

        private void ButtonPlayers_Click(object sender, EventArgs e)
        {
            PanelContent.Controls.Clear();
            PlayerControl pc = new PlayerControl();
            pc.Dock = DockStyle.Fill;
            PanelContent.Controls.Add(pc);

        }

        private void ButtonRanking_Click(object sender, EventArgs e)
        {
            PanelContent.Controls.Clear();
            PanelContent.Controls.Add(new RankingControl() { Dock = DockStyle.Fill });

        }
    }
}
