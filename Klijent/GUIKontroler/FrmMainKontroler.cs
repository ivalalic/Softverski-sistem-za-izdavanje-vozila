using KorisnickiInterfejs.GUIKontroler;
using KorisnickiInterfejs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klijent.GUIKontroler
{
    internal class FrmMainKontroler
    {
        private static FrmMainKontroler instance;
        private FrmGlavna frmMain;
        private FrmMainKontroler() { }
        public static FrmMainKontroler Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new FrmMainKontroler();
                }
                return instance;
            }
        }
        internal void ShowFrmMain()
        {
            try
            {
                frmMain = new FrmGlavna();
                frmMain.AutoSize = true;
                frmMain.ShowDialog();
            }
            catch
            {
                MessageBox.Show("Ne može da se otvori glavna forma i meni");
            }
        }

    }
}
