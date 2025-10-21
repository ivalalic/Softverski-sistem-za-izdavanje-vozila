using Domen;
using Klijent.GUIKontroler;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Klijent.UserControls.Poslovni_partner
{
    public partial class UCKreirajPoslovniPartner : UserControl
    {
        UserControl uc;
        KreirajPoslovniPartnerKontroler kontroler;
        public UCKreirajPoslovniPartner()
        {
            InitializeComponent();
            kontroler = new KreirajPoslovniPartnerKontroler(this);
            cmbVrstaPP.DataSource = new List<string> { "Fizičko lice", "Pravno lice" };
            cmbVrstaPP.SelectedIndex = -1;
            cmbVrstaPP.SelectedIndexChanged += CmbVrstaPP_SelectedIndexChanged;
        }
        private bool ValidacijaOsnovniPodaci()
        {
            if (string.IsNullOrWhiteSpace(txtTelefonPP.Text))
            {
                MessageBox.Show("Unesite telefon!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbVrstaPP.SelectedIndex == -1)
            {
                MessageBox.Show("Izaberite vrstu poslovnog partnera!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private void CmbVrstaPP_SelectedIndexChanged(object? sender, EventArgs e)
        {
            groupBox.Controls.Clear();

            if (cmbVrstaPP.SelectedItem.ToString() == "Fizičko lice")
            {
                uc = new UCFizickoLice();
                if (uc is UCFizickoLice flUc)
                {
                    flUc.txtTelefon.Visible = false;
                    flUc.labelTel.Visible = false; 
                }
            }
            else if (cmbVrstaPP.SelectedItem.ToString() == "Pravno lice")
            {
                uc = new UCPravnoLice();
                if (uc is UCPravnoLice plUc)
                {
                    plUc.txtTelefon.Visible = false;
                    plUc.labelTel.Visible = false;
                }
            }

            if (uc != null)
            {
                uc.Dock = DockStyle.Fill;
                groupBox.Controls.Add(uc);
            }
        }
        private bool ValidacijaFizickoLice(UCFizickoLice uc)
        {
            if (string.IsNullOrWhiteSpace(uc.txtIme.Text))
            {
                MessageBox.Show("Unesite ime!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(uc.txtPrezime.Text))
            {
                MessageBox.Show("Unesite prezime!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(uc.txtJmbg.Text, out _))
            {
                MessageBox.Show("JMBG mora biti broj!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(uc.txtBrLicKar.Text, out _))
            {
                MessageBox.Show("Broj lične karte mora biti broj!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool ValidacijaPravnoLice(UCPravnoLice uc)
        {
            if (string.IsNullOrWhiteSpace(uc.txtNaziv.Text))
            {
                MessageBox.Show("Unesite naziv!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(uc.txtPib.Text, out _))
            {
                MessageBox.Show("PIB mora biti broj!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(uc.txtAdresa.Text))
            {
                MessageBox.Show("Unesite adresu!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void btnKreirajPP_Click(object sender, EventArgs e)
        {
            kontroler.KreirajPP();

        }

        private void btnZapamtiPP_Click_1(object sender, EventArgs e)
        {

            if (!ValidacijaOsnovniPodaci())
                return;
            if (uc is UCFizickoLice fizickoUC)
            {
                if (ValidacijaFizickoLice(fizickoUC))
                {
                    kontroler.ZapamtiPP();
                }
                else
                {
                    MessageBox.Show("Unesite sve podatke!", "Upozorenje",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (uc is UCPravnoLice pravnoUC)
            {
                if (ValidacijaPravnoLice(pravnoUC))
                {
                    kontroler.ZapamtiPP();
                }
                else
                {
                    MessageBox.Show("Unesite sve podatke!", "Upozorenje",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

    }
}
