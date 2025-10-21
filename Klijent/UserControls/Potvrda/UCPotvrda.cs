using Klijent;
using System;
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
    public partial class UCPotvrda : UserControl
    {
        private PotvrdaKontroler kontroler;

        public UCPotvrda()
        {
            InitializeComponent();
            kontroler = new PotvrdaKontroler(this);

            dgvStavkaPotvrde.AutoGenerateColumns = true;
            dgvStavkaPotvrde.AllowUserToAddRows = false;
            dgvStavkaPotvrde.MultiSelect = false;
            dgvStavkaPotvrde.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            kontroler.VratiListuSviGsp();
            kontroler.VratiListuSviPoslovniPartner();
            kontroler.VratiListuSviVozilo();
            kontroler.VratiListuSviPotvrda();
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            dgvStavkaPotvrde.SelectionChanged += DgvStavkaPotvrde_SelectionChanged;
            cmbVozilo.SelectedIndexChanged += cmbVozilo_SelectedIndexChanged;
            dtpPreuzimanje.ValueChanged += DtpPreuzimanje_ValueChanged;
            dtpVracanje.ValueChanged += DtpVracanje_ValueChanged;
            btnObrisiStavku.Enabled = false;
        }

        private void DtpVracanje_ValueChanged(object? sender, EventArgs e)
        {
            kontroler.AzurirajPrikaz();
        }

        private void DtpPreuzimanje_ValueChanged(object? sender, EventArgs e)
        {
            kontroler.AzurirajPrikaz();
        }

        private void cmbVozilo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            kontroler.AzurirajPrikaz();
        }

        private void DgvStavkaPotvrde_SelectionChanged(object? sender, EventArgs e)
        {
            try
            {
                if (dgvStavkaPotvrde.SelectedRows.Count == 0)
                {
                    btnObrisiStavku.Enabled = false;
                    return;
                }
                var selected = dgvStavkaPotvrde.SelectedRows[0];
                if (selected.IsNewRow)
                {
                    btnObrisiStavku.Enabled = false;
                    return;
                }
                var dataBound = selected.DataBoundItem;
                if (dataBound is Domen.StavkaPotvrde)
                {
                    kontroler.PrikaziStavka();
                    btnObrisiStavku.Enabled = true;
                }
                else
                {
                    btnObrisiStavku.Enabled = false;
                }
            }
            catch
            {
                btnObrisiStavku.Enabled = false;
            }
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

            if (dtpVracanje.Value.Date < dtpPreuzimanje.Value.Date)
            {
                MessageBox.Show("Datum vraćanja ne može biti pre preuzimanja.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbVozilo.SelectedIndex == -1)
            {
                MessageBox.Show("Morate izabrati vozilo.");
                return false;
            }
            return true;
        }

        private void btnPretraga_Click(object sender, EventArgs e)
        {
            kontroler.VratiListuPotvrda();
        }
        public void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
                return;

            kontroler.PrikaziDetalje();
        }

        private void btnObrisiPotvrdu_Click(object sender, EventArgs e)
        {
            kontroler.ObrisiPotvrda();
        }

        private void btnOcistiKriterijume_Click(object sender, EventArgs e)
        {
            cmbGspPret.SelectedIndex = -1;
            cmbPPPret.SelectedIndex = -1;
            cmbVoziloPret.SelectedIndex = -1;
            cmbPotPret.SelectedIndex = -1;
        }

        private void btnPromeni_Click(object sender, EventArgs e)
        {
            if (ValidacijaPotvrda())
            {
                kontroler.Promeni();
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (ValidacijaStavka())
            {
                kontroler.KreirajStavka();
            }
        }

        private void btnObrisiStavku_Click(object sender, EventArgs e)
        {
            kontroler.ObrisiStavka();
        }
    }
}
