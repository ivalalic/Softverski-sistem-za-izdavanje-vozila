using Common.Communication;
using Domen;
using Klijent.UserControls.Poslovni_partner;
using Klijent.UserControls.Potvrda;
using KorisnickiInterfejs.SCommunication;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klijent
{
    internal class KreirajPotvrdaKontroler
    {
        private UCKreirajPotvrda ucPotvrda;
        private List<StavkaPotvrde> stavkaPotvrde = new List<StavkaPotvrde>();
        private int idPotvrda;
        private double ukupanIznos;
        private Potvrda kreiranaPotvrda;

        public KreirajPotvrdaKontroler(UCKreirajPotvrda ucPotvrda)
        {
            this.ucPotvrda = ucPotvrda;
            ucPotvrda.dgvStavkaPotvrde.Columns.Clear();

            ucPotvrda.dgvStavkaPotvrde.Columns.Add("DatumPreuzimanja", "Datum preuzimanja");
            ucPotvrda.dgvStavkaPotvrde.Columns.Add("DatumVracanja", "Datum vraćanja");
            ucPotvrda.dgvStavkaPotvrde.Columns.Add("Vozilo", "Vozilo");
            ucPotvrda.dgvStavkaPotvrde.Columns.Add("CenaPoDanu", "CenaPoDanu");

            ucPotvrda.dgvStavkaPotvrde.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        public void KreirajPotvrda()
        {
            Potvrda potvrda = new Potvrda()
            {
                DatumIzdavanja = DateTime.Now,
                Gsp = new Gsp { IdGsp = 1 },  // defaultni Gsp i PP
                PoslovniPartner = new PoslovniPartner { IdPoslovniPartner = 1 },
                UkupanIznos = 0
            };
            Odgovor odgovor = Communication.Instance.KreirajPotvrda(potvrda);
            if (odgovor.Signal)
            {
                kreiranaPotvrda = ((Potvrda)odgovor.Podaci);
                idPotvrda = kreiranaPotvrda.IdPotvrda;

                foreach (var stavka in stavkaPotvrde)
                {
                    stavka.Potvrda = kreiranaPotvrda;
                }
                MessageBox.Show("Sistem je kreirao potvrdu!", "Kreiranje potvrde", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ucPotvrda.cmbGsp.Enabled = true;
                ucPotvrda.cmbPP.Enabled = true;
                ucPotvrda.dtpDatumIzd.Enabled = true;
                ucPotvrda.txtCenaPoDanu.Enabled = true;
                ucPotvrda.dtpPreuzimanje.Enabled = true;
                ucPotvrda.dtpVracanje.Enabled = true;
                ucPotvrda.cmbVozilo.Enabled = true;
                ucPotvrda.btnZapamti.Enabled = true;
                ucPotvrda.btnDodajStavku.Enabled = true;
                ucPotvrda.dgvStavkaPotvrde.Enabled = true;
            }
            else
            {
                MessageBox.Show("Sistem ne može da kreira potvrdu!", "Kreiranje potvrde", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void KreirajStavka()
        {
            StavkaPotvrde stavka = new StavkaPotvrde();

            Vozilo selektovanoVozilo = (Vozilo)ucPotvrda.cmbVozilo.SelectedItem;
            stavka.Potvrda = kreiranaPotvrda;
            stavka.Vozilo = selektovanoVozilo;
            stavka.DatumPreuzimanja = DateTime.Parse(ucPotvrda.dtpPreuzimanje.Text);
            stavka.DatumVracanja = DateTime.Parse(ucPotvrda.dtpVracanje.Text);
            stavka.CenaPoDanu = selektovanoVozilo.CenaPoDanu;
            stavka.Iznos = (stavka.DatumVracanja - stavka.DatumPreuzimanja).Days * stavka.CenaPoDanu;
            
            stavkaPotvrde.Add(stavka);

            ukupanIznos = stavkaPotvrde.Sum(s => s.Iznos);
            ucPotvrda.txtUkupanIznos.Text = ukupanIznos.ToString();
            ucPotvrda.txtIznos.Text = stavka.Iznos.ToString();
            ucPotvrda.txtCenaPoDanu.Text = stavka.CenaPoDanu.ToString();

            ucPotvrda.dgvStavkaPotvrde.Rows.Add(
            stavka.DatumPreuzimanja.ToString("dd.MM.yyyy"),
            stavka.DatumVracanja.ToString("dd.MM.yyyy"),
            stavka.Vozilo.TipVozila,
            stavka.CenaPoDanu);
        }

            internal void PromeniPotvrda()
            {
                Potvrda potvrda = new Potvrda();
                potvrda.IdPotvrda = idPotvrda;
                potvrda.DatumIzdavanja = DateTime.Parse(ucPotvrda.dtpDatumIzd.Text);
                potvrda.Gsp = (Gsp)ucPotvrda.cmbGsp.SelectedItem;
                potvrda.PoslovniPartner = (PoslovniPartner)ucPotvrda.cmbPP.SelectedItem;
                potvrda.UkupanIznos = ukupanIznos;
                potvrda.StavkaPotvrde = stavkaPotvrde;
                
            Console.WriteLine($"Broj stavki pre slanja: {stavkaPotvrde.Count}");
            Odgovor odgovor = Communication.Instance.PromeniPotvrda(potvrda);
                if (odgovor.Signal)
                {
                    MessageBox.Show("Sistem je zapamtio potvrdu!", "Kreiranje potvrde", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Sistem ne može da zapamti potvrdu!", "Kreiranje potvrde", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            internal void VratiListuSviGsp()
            {
                Odgovor odgovor = Communication.Instance.VratiListuSviGsp();
            if (odgovor.Signal)
            {
                List<Gsp> gsp = (List<Gsp>)odgovor.Podaci;

                if (gsp == null || gsp.Count == 0)
                {
                    MessageBox.Show("Trenutno nema unetih gradskih saobraćajnih preduzeća.");
                    ucPotvrda.cmbGsp.DataSource = null;
                    return;
                }
                ucPotvrda.cmbGsp.DataSource = gsp;
                ucPotvrda.cmbGsp.DisplayMember = "Naziv";
                ucPotvrda.cmbGsp.ValueMember = "IdGsp";
                ucPotvrda.cmbGsp.SelectedIndex = -1;
            }
            else MessageBox.Show("Sistem ne može da učita gsp.", "Gsp", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        internal void VratiListuSviPoslovniPartner()
        {
            Odgovor odgovor = Communication.Instance.VratiListuSviPoslovniPartner();
            if (odgovor.Signal)
            {
                List<PoslovniPartner> pp = (List<PoslovniPartner>)odgovor.Podaci;

                if (pp == null || pp.Count == 0)
                {
                    MessageBox.Show("Trenutno nema unetih poslovnih partnera.");
                    ucPotvrda.cmbPP.DataSource = null;
                    return;
                }
                ucPotvrda.cmbPP.DataSource = pp;
                ucPotvrda.cmbPP.DisplayMember = "Telefon";
                ucPotvrda.cmbPP.ValueMember = "IdPoslovniPartner";
                ucPotvrda.cmbPP.SelectedIndex = -1;
            }
            else MessageBox.Show("Sistem ne može da učita poslovne partnere.", "Poslovni partner", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        internal void VratiListuSviVozilo()
        {
            Odgovor odgovor = Communication.Instance.VratiListuSviVozilo();
            if (odgovor.Signal)
            {
                List<Vozilo> vozilo = (List<Vozilo>)odgovor.Podaci;

                if (vozilo == null || vozilo.Count == 0)
                {
                    MessageBox.Show("Trenutno nema unetih vozila.");
                    ucPotvrda.cmbVozilo.DataSource = null;
                    return;
                }
                ucPotvrda.cmbVozilo.DataSource = vozilo;
                ucPotvrda.cmbVozilo.DisplayMember = "TipVozila";
                ucPotvrda.cmbVozilo.ValueMember = "IdVozilo";
                ucPotvrda.cmbVozilo.SelectedIndex = -1;
            }
            else MessageBox.Show("Sistem ne može da učita poslovne partnere.", "Vozilo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
