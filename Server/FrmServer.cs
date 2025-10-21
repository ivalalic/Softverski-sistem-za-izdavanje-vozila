namespace Server
{
    public partial class FrmServer : Form
    {
        private Server server;
        public FrmServer()
        {
            InitializeComponent();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }


        public void btnStart_Click(object sender, EventArgs e)
        {
            server = new Server();
            if (server.Start())
            {
                MessageBox.Show("Server je pokrenut", "Pokretanje servera", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                Thread nit = new Thread(server.Listen);
                nit.IsBackground = true;
                nit.Start();
            }
            else
            {
                MessageBox.Show("Greska!");
            }

        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Server je zaustavljen", "Zastavljanje servera", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            server.Stop();
        }

        private void FrmServer_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
