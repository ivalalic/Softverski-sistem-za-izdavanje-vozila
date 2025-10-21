using Klijent.UserControls.Poslovni_partner;
using Klijent.UserControls.Potvrda;
using KorisnickiInterfejs.SCommunication;
using KorisnickiInterfejs.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KorisnickiInterfejs
{
    public partial class FrmGlavna : Form
    {
        public FrmGlavna()
        {
            InitializeComponent();
        }
        private void PromeniPanel(UserControl UserControl)
        {
            pnlGlavna.Controls.Clear();
            UserControl.Dock = DockStyle.Fill;
            pnlGlavna.Controls.Add(UserControl);

        }
        private void KreirajPotvrdaMenu_Click(object sender, EventArgs e)
        {
            PromeniPanel(new UCKreirajPotvrda());
        }

        private void pretragaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PromeniPanel(new UCPotvrda());
        }

        private void ubaciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PromeniPanel(new UCVozilo());
        }

        private void kreirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PromeniPanel(new UCKreirajPoslovniPartner());
        }

        private void pretragaPoslovnogPartneraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PromeniPanel(new UCPoslovniPartner());
        }
        public void FrmGlavna_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                Communication.Instance.Close();

            }
            catch (IOException ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
    }
}
