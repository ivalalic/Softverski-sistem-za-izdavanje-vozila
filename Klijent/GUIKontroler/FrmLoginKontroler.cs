using KorisnickiInterfejs.SCommunication;
using Domen;
using System.Reflection.Metadata.Ecma335;
using System.Net.Sockets;
using Common.Communication;
using Klijent.GUIKontroler;

namespace KorisnickiInterfejs.GUIKontroler
{
    //cela komunikacija je ovde i prilikom uspesne se tek tada otvara forma, zato nije potrebno prosledjivati celu formu
    //mora kontroler biti singleton kako bi prilikom pozivanja trenutno prijavljenog korisnika sa drugih kontrolera bio isti
    public class FrmLoginKontroler
    {
        private static FrmLoginKontroler instance;
        private FrmLogin frmLogin;
        private FrmLoginKontroler() { }
        public static FrmLoginKontroler Instance
        {
            get
            {
                if (instance == null)
                instance = new FrmLoginKontroler();
                return instance;
            }
        }
        internal void ShowFrmLogin()
        {
            try
            {
                Communication.Instance.Connect();
                frmLogin = new FrmLogin();
                Application.Run(frmLogin);
            }catch(SocketException ex)
            {
                MessageBox.Show(
                   "Neuspešno povezivanje sa serverom.\nProverite da li je server pokrenut.",
                   "Server nije dostupan",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);
            }
        }
        internal void Login() {
            try
            {
                Gsp Gsp = new Gsp()
                {
                    KorisnickoIme = frmLogin.TxtKorIme.Text,
                    Sifra = frmLogin.TxtLoz.Text

                };
                Odgovor odgovor = Communication.Instance.PrijaviGsp(Gsp);
                if (odgovor.Signal)
                {
                    MessageBox.Show("Korisnicko ime i sifra su ispravni!", "Prijava",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                    try
                    {
                        FrmMainKontroler.Instance.ShowFrmMain();
                        frmLogin.Hide();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ne može da se otvori glavna forma i meni", "Greška", MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Korisničko ime i šifra nisu ispravni!","Greška", MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                frmLogin.TxtKorIme.BackColor = Color.Salmon;
                frmLogin.TxtLoz.BackColor = Color.Salmon;
            }

        }
    }
}
