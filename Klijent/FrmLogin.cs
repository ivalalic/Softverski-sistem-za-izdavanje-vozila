using KorisnickiInterfejs.GUIKontroler;

namespace KorisnickiInterfejs

{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnPrijava_Click(object sender, EventArgs e)
        
        {
            if (ValidacijaPrijave())
                FrmLoginKontroler.Instance.Login();
        }
        public bool ValidacijaPrijave()
        {
            txtKorIme.BackColor = Color.White;
            txtLoz.BackColor = Color.White;
            bool isValid = true;
            if (string.IsNullOrEmpty(txtKorIme.Text))
            {
                txtKorIme.BackColor = Color.Salmon;
                isValid = false;
            }
            if (string.IsNullOrEmpty(txtLoz.Text))
            {
                txtLoz.BackColor = Color.Salmon;
                isValid = false;
            }
            return isValid;
        }

    }
}
