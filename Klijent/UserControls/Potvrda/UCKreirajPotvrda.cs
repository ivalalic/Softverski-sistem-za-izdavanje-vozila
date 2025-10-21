using Klijent;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Klijent.UserControls.Potvrda
{
    public partial class UCKreirajPotvrda : UserControl
    {
        private KreirajPotvrdaKontroler kontroler;
        public UCKreirajPotvrda()
        {
            InitializeComponent();
            kontroler = new KreirajPotvrdaKontroler(this);
            kontroler.VratiListuSviGsp();
            kontroler.VratiListuSviPoslovniPartner();
            kontroler.VratiListuSviVozilo();
        }

        public bool ValidacijaPotvrda()
        {
            if (cmbGsp.SelectedItem == null)
            {
                MessageBox.Show("Morate izabrati gsp.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbPP.SelectedItem == null)
            {
                MessageBox.Show("Morate izabrati poslovnog partnera.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpDatumIzd.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Datum izdavanja ne može biti u prošlosti.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbGsp.SelectedIndex == -1)
            {
                MessageBox.Show("Morate izabrati gsp.");
                return false;
            }
            if (cmbPP.SelectedIndex == -1)
            {
                MessageBox.Show("Morate izabrati poslovnog partnera.");
                return false;
            }

            return true;
        }
        public bool ValidacijaStavka()
        {
            if (cmbVozilo.SelectedItem == null)
            {
                MessageBox.Show("Morate izabrati vozilo.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpPreuzimanje.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Datum preuzimanja ne može biti u prošlosti.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (dtpVracanje.Value.Date < dtpPreuzimanje.Value.Date)
            {
                MessageBox.Show("Datum vraćanja ne može biti pre preuzimanja časova.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbVozilo.SelectedIndex == -1)
            {
                MessageBox.Show("Morate izabrati vozilo.");
                return false;
            }
            return true;
        }

        private void btnKreirajPotvrda_Click(object sender, EventArgs e)
        {
            kontroler.KreirajPotvrda();
        }

        private void btnZapamti_Click(object sender, EventArgs e)
        {
            if (ValidacijaPotvrda())
            {
                kontroler.PromeniPotvrda();
            }

        }

        private void btnDodajStavku_Click(object sender, EventArgs e)
        {
            if (ValidacijaStavka())
            {
                kontroler.KreirajStavka();
            }
        }

    }
}
