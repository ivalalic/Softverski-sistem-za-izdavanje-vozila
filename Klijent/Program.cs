using KorisnickiInterfejs.GUIKontroler;

namespace KorisnickiInterfejs
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetCompatibleTextRenderingDefault(false);
            FrmLoginKontroler.Instance.ShowFrmLogin();
                //FrmLogin FrmLogin = new FrmLogin();
                //DialogResult Rezultat = FrmLogin.ShowDialog();
                //FrmLogin.Dispose();
                //if (Rezultat == DialogResult.OK)
                //{
                //    Application.Run(new FrmGlavna());
                //}
        }
    }
}