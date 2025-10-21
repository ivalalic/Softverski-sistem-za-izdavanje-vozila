using Azure;
using Common.Communication;
using Common.Domen;
using Domen;
using Klijent.UserControls.Poslovni_partner;
using KorisnickiInterfejs.SCommunication;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klijent.GUIKontroler
{
    internal class PoslovniPartnerKontroler
    {
        private UCPoslovniPartner ucPP;
        FizickoLice fizickoLice;
        PravnoLice pravnoLice;
        string vrsta;
        public PoslovniPartnerKontroler(UCPoslovniPartner ucPP)
        {
            this.ucPP = ucPP;
        }
        internal void VratiListuSviPoslovniPartner()
        {
            Odgovor odg = Communication.Instance.VratiListuSviPoslovniPartner();
            if (odg.Signal)
            {
                List<PoslovniPartner> partneri = (List<PoslovniPartner>)odg.Podaci;
                if (partneri == null | partneri.Count == 0)
                {
                    MessageBox.Show("Trenutno nema unetih partnera.");
                    ucPP.dataGridView1.DataSource = null;
                    return;
                }
                ucPP.dataGridView1.DataSource = partneri;
                PodesiPrikazKolona();

            }
            else MessageBox.Show("Sistem ne može da nađe partnere!", "Partneri", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void PodesiPrikazKolona()
        {
            DataGridView dgv = ucPP.dataGridView1;

            string[] koloneZaSkrivanje = { "IdPoslovniPartner", "TableName", "Values", "UpdateText", "WhereCondition", "IdColumn", "ColumnName", "Jmbg", "BrLicneKarte", "Pib", "Adresa" };

            //prolazim foreach petljom i skrivam kolone za skrivanje

            foreach(string kolona in koloneZaSkrivanje)
    {
                if (dgv.Columns.Contains(kolona))
                {
                    dgv.Columns[kolona].Visible = false;
                }
            }

            //ne desava se dalje nista jer ne prepoznaje fizicko i pravno lice

            //za fizicko lice
            if (dgv.Columns.Contains("Ime"))
            {
                dgv.Columns["Ime"].HeaderText = "Ime";
                dgv.Columns["Ime"].Visible = true;
            }
            if (dgv.Columns.Contains("Prezime"))
            {
                dgv.Columns["Prezime"].HeaderText = "Prezime";
                dgv.Columns["Prezime"].Visible = true;
            }

            //za pravno lice
            if (dgv.Columns.Contains("Naziv"))
            {
                dgv.Columns["Naziv"].HeaderText = "Naziv kompanije";
                dgv.Columns["Naziv"].Visible = true;
            }

            if (dgv.Columns.Contains("Telefon"))
            {
                dgv.Columns["Telefon"].HeaderText = "Telefon";
                dgv.Columns["Telefon"].Visible = true;
            }

        }

        internal void ObrisiPP()
        {
            if (ucPP.dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Odaberite partnera za brisanje!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            VratiPartneraIzDgv();

            Odgovor odg = null;
            PoslovniPartner partnerZaBrisanje = null;

            if (pravnoLice != null)
            {
                partnerZaBrisanje = pravnoLice;
            }
            else if (fizickoLice != null)
            {
                partnerZaBrisanje = fizickoLice;
            }
            else
            {
                MessageBox.Show("Sistem nije mogao da prepozna selektovanog partnera.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            odg = Communication.Instance.ObrisiPoslovniPartner(partnerZaBrisanje);

            if (odg.Signal)
            {
                MessageBox.Show("Poslovni partner je uspešno obrisan.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VratiListuSviPoslovniPartner();
                ucPP.cmbVrsta.SelectedIndex = -1;
                ucPP.groupBox.Controls.Clear();
                fizickoLice = null;
                pravnoLice = null;
                this.vrsta = null;
            }
            else
            {
                MessageBox.Show($"Sistem ne može da obriše poslovnog partnera.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        internal void PretraziPP()
        {
            if (ucPP.cmbVrsta.SelectedIndex == -1 || ucPP.cmbVrsta.SelectedItem == null)
            {
                MessageBox.Show("Selektujte vrstu poslovnog partnera!", "Upozorenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            vrsta = ucPP.cmbVrsta.SelectedItem.ToString();

            Odgovor odg = Communication.Instance.PretraziPoslovniPartner(vrsta);

            if (!odg.Signal)
            {
                MessageBox.Show("Sistem ne može da nađe poslovne partnere po zadatom kriterijumu.",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                MessageBox.Show("Sistem je našao poslovne partnere po zadatom kriterijumu.",
                    "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            ucPP.dataGridView1.DataSource = (List<PoslovniPartner>)odg.Podaci;
            //if(vrsta == "Fizicko lice")  ovo ne moze jer su odg podaci tipa PoslovniPartner
            //{
            //    ucPP.dataGridView1.DataSource = (List<FizickoLice>)odg.Podaci;

            //}
            //else
            //{
            //    ucPP.dataGridView1.DataSource = (List<PravnoLice>)odg.Podaci;

            //}
            PodesiPrikazKolona();
        }
        private void VratiPartneraIzDgv()
        {
            if (ucPP.dataGridView1.SelectedRows.Count == 0 || string.IsNullOrEmpty(vrsta))
            {
                MessageBox.Show("Odaberite vrstu partnera za prikaz.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PoslovniPartner partner = (PoslovniPartner)ucPP.dataGridView1.SelectedRows[0].DataBoundItem;

            if (vrsta == "Fizicko lice")
            {
                Odgovor odg = Communication.Instance.VratiListuFizickoLice(partner);
                if (odg.Signal)
                {
                    MessageBox.Show("Sistem je našao partnera.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    fizickoLice = ((List<FizickoLice>)odg.Podaci)[0];
                }
                else
                {
                    MessageBox.Show("Sistem ne može da nađe partnera.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else if (vrsta == "Pravno lice")
            {
                Odgovor odgv = Communication.Instance.VratiListuPravnoLice(partner);
                if (odgv.Signal)
                {
                    MessageBox.Show("Sistem je našao partnera.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    pravnoLice = ((List<PravnoLice>)odgv.Podaci)[0];
                }
                else
                {
                    MessageBox.Show("Sistem ne može da nađe partnera.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Izaberite vrstu partnera.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        internal void PrikaziPP()
        {

            VratiPartneraIzDgv();
            

            // Proveri vrstu partnera i popuni odgovarajući UserControl
            if (vrsta =="Fizicko lice" && fizickoLice!=null)
            {
                var uc = ucPP.groupBox.Controls[0] as UCFizickoLice;
                if (uc != null)
                {
                    uc.txtIme.Text = fizickoLice.Ime;
                    uc.txtPrezime.Text = fizickoLice.Prezime;
                    uc.txtJmbg.Text = fizickoLice.Jmbg.ToString();
                    uc.txtBrLicKar.Text = fizickoLice.BrLicneKarte.ToString();
                    uc.txtTelefon.Text = fizickoLice.Telefon.ToString();
                }
            }
            else if (vrsta == "Pravno lice" && pravnoLice!=null)
            {
                var uc = ucPP.groupBox.Controls[0] as UCPravnoLice;
                if (uc != null)
                {
                    uc.txtPib.Text = pravnoLice.Pib.ToString();
                    uc.txtNaziv.Text = pravnoLice.Naziv;
                    uc.txtAdresa.Text = pravnoLice.Adresa;
                    uc.txtTelefon.Text = pravnoLice.Telefon.ToString();
                }
            }
        }

        internal void PromeniPP()
        {
            if (ucPP.dataGridView1.SelectedRows.Count == 0) return;

            if (fizickoLice == null && pravnoLice == null)
            {
                VratiPartneraIzDgv();
            }
            Odgovor odgPP = null;
            Odgovor odgV = null;

            if (vrsta == "Fizicko lice" && fizickoLice != null)
            {
                var uc = ucPP.groupBox.Controls[0] as UCFizickoLice;
                if (uc != null)
                {
                    fizickoLice.Ime = uc.txtIme.Text;
                    fizickoLice.Prezime = uc.txtPrezime.Text;
                    fizickoLice.Jmbg = int.Parse(uc.txtJmbg.Text);
                    fizickoLice.BrLicneKarte = int.Parse(uc.txtBrLicKar.Text);
                    fizickoLice.Telefon = uc.txtTelefon.Text;

                     odgPP = Communication.Instance.PromeniPoslovniPartner(fizickoLice);
                     odgV = Communication.Instance.PromeniFizickoLice(fizickoLice);
                }
            }
            else if (vrsta == "Pravno lice" && pravnoLice != null)
            {
                var uc = ucPP.groupBox.Controls[0] as UCPravnoLice;
                if (uc != null)
                {
                    pravnoLice.Naziv = uc.txtNaziv.Text;
                    pravnoLice.Pib = int.Parse(uc.txtPib.Text);
                    pravnoLice.Adresa = uc.txtAdresa.Text;
                    pravnoLice.Telefon = uc.txtTelefon.Text;


                    odgPP = Communication.Instance.PromeniPoslovniPartner(pravnoLice);
                    odgV = Communication.Instance.PromeniPravnoLice(pravnoLice);
                }
            }

            if (odgPP!=null && odgV!=null && odgPP.Signal && odgV.Signal)
            {
                MessageBox.Show("Sistem je zapamtio partnera.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PretraziPP();
            }
            else
                MessageBox.Show("Sistem ne može da zapamti partnera.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

    }
}
