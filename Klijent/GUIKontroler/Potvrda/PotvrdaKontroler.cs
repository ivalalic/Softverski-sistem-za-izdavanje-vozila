using Common.Communication;
using Common.Domen;
using Domen;
using Klijent.UserControls.Potvrda;
using KorisnickiInterfejs.SCommunication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klijent
{
    internal class PotvrdaKontroler
    {
        private Potvrda glavnaPotvrda;
        private StavkaPotvrde trenutnaStavkaZaIzmenu;
        private UCPotvrda ucPotvrda;
        private List<StavkaPotvrde> stavkaPotvrde = new List<StavkaPotvrde>();
        private List<StavkaPotvrde> stavkeZaBrisanje = new List<StavkaPotvrde>();
        private List<Gsp> sviGsp = new List<Gsp>();
        private List<PoslovniPartner> sviPP = new List<PoslovniPartner>();
        private List<Vozilo> sviVozilo = new List<Vozilo>();

        private int idPotvrda;
        private double ukupanIznos = 0;

        public PotvrdaKontroler(UCPotvrda ucPotvrda)
        {
            this.ucPotvrda = ucPotvrda;
        }
        internal void VratiListuSviPotvrda()
        {

            Odgovor odgovor = Communication.Instance.VratiListuSviPotvrda();
            if (odgovor.Signal)
            {
                List<Potvrda> pot = (List<Potvrda>)odgovor.Podaci;

                // mora anoonimni objekat zato sto datetime nema vrednosti za display member i value member
                var jedinstveniDatumi = pot.Select(p => p.DatumIzdavanja.Date).Distinct().OrderByDescending(d => d)
                    .Select(d => new { Datum = d, Prikaz = d.ToShortDateString() }).ToList();

                ucPotvrda.cmbPotPret.DataSource = jedinstveniDatumi;
                ucPotvrda.cmbPotPret.DisplayMember = "Prikaz";
                ucPotvrda.cmbPotPret.ValueMember = "Datum";
                ucPotvrda.cmbPotPret.SelectedIndex = -1;

                if (pot == null || pot.Count == 0)
                {
                    MessageBox.Show("Trenutno nema unetih potvrda.");
                    return;
                }
                PostaviPotvrda(pot);
            }
            else MessageBox.Show("Sistem ne može da učita potvrdu.");
            UkljuciDGVEvent();

        }

        private void PostaviPotvrda(List<Potvrda> pot)
        {
            foreach (var p in pot)
            {
               if (p.Gsp != null) 
                   p.Gsp = sviGsp.FirstOrDefault(g => g.IdGsp == p.Gsp.IdGsp);

                if (p.PoslovniPartner != null)
                    p.PoslovniPartner = sviPP.FirstOrDefault(pp => pp.IdPoslovniPartner == p.PoslovniPartner.IdPoslovniPartner);
            }

            ucPotvrda.dataGridView1.DataSource = pot;


            ucPotvrda.dataGridView1.Columns["IdPotvrda"].Visible = false;
            ucPotvrda.dataGridView1.Columns["TableName"].Visible = false;
            ucPotvrda.dataGridView1.Columns["Values"].Visible = false;
            ucPotvrda.dataGridView1.Columns["UpdateText"].Visible = false;
            ucPotvrda.dataGridView1.Columns["WhereCondition"].Visible = false;
            ucPotvrda.dataGridView1.Columns["IdColumn"].Visible = false;
            ucPotvrda.dataGridView1.Columns["ColumnName"].Visible = false;
        }

        internal void VratiListuSviGsp()
        {
            Odgovor odgovor = Communication.Instance.VratiListuSviGsp();
            if (odgovor.Signal)
            {
                List<Gsp> gsp = (List<Gsp>)odgovor.Podaci;

                if (gsp == null || gsp.Count == 0)
                {
                    MessageBox.Show("Trenutno nema unetih gradskih saobracajnih preduzeca.");
                    ucPotvrda.cmbGsp.DataSource = null;
                    return;
                }
                sviGsp = gsp;
                ucPotvrda.cmbGspPret.DataSource = gsp;
                ucPotvrda.cmbGspPret.DisplayMember = "Naziv";
                ucPotvrda.cmbGspPret.ValueMember = "IdGsp";
                ucPotvrda.cmbGspPret.SelectedIndex = -1;

                ucPotvrda.cmbGsp.DataSource = gsp;
                ucPotvrda.cmbGsp.DisplayMember = "Naziv";
                ucPotvrda.cmbGsp.ValueMember = "IdGsp";
                ucPotvrda.cmbGsp.SelectedIndex = -1;

            }
            else MessageBox.Show("Sistem ne može da učita gsp.");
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
                sviPP = pp;
                ucPotvrda.cmbPPPret.DataSource = pp;
                ucPotvrda.cmbPPPret.DisplayMember = "Telefon";
                ucPotvrda.cmbPPPret.ValueMember = "IdPoslovniPartner";
                ucPotvrda.cmbPPPret.SelectedIndex = -1;

                ucPotvrda.cmbPP.DataSource = pp;
                ucPotvrda.cmbPP.DisplayMember = "Telefon";
                ucPotvrda.cmbPP.ValueMember = "IdPoslovniPartner";
                ucPotvrda.cmbPP.SelectedIndex = -1;

            }
            else MessageBox.Show("Sistem ne može da učita poslovne partnere.");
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
                sviVozilo = vozilo;
                ucPotvrda.cmbVoziloPret.DataSource = vozilo;
                ucPotvrda.cmbVoziloPret.DisplayMember = "TipVozila";
                ucPotvrda.cmbVoziloPret.ValueMember = "IdVozilo";
                ucPotvrda.cmbVoziloPret.SelectedIndex = -1;

                ucPotvrda.cmbVozilo.DataSource = vozilo;
                ucPotvrda.cmbVozilo.DisplayMember = "TipVozila";
                ucPotvrda.cmbVozilo.ValueMember = "IdVozilo";
                ucPotvrda.cmbVozilo.SelectedIndex = -1;

            }
            else MessageBox.Show("Sistem ne može da učita poslovne partnere.");
        }
        private List<Potvrda> VratiPotvrdu()
        {

            if (ucPotvrda.dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Odaberite potvrdu za prikaz!", "Odabir potvrde", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            Potvrda potvrda = (Potvrda)ucPotvrda.dataGridView1.SelectedRows[0].DataBoundItem;
            Odgovor odg = Communication.Instance.VratiListuPotvrda(potvrda); //uzima potvrdu i popunjava listu stavki tako sto uzima i stavke vezane za tu potvrdu
            if (odg.Signal)
            {
                return (List<Potvrda>)odg.Podaci;
            }
            else
            {
                MessageBox.Show("Sistem ne može da nađe potvrdu.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public void VratiListuPotvrda()
        {
            UkljuciDGVEvent();

            Vozilo vozilo = (Vozilo)ucPotvrda.cmbVoziloPret.SelectedItem;
            Gsp gsp = (Gsp)ucPotvrda.cmbGspPret.SelectedItem;
            PoslovniPartner pp = (PoslovniPartner)ucPotvrda.cmbPPPret.SelectedItem;
            Potvrda potvrdaKriterijum = null;
            if (ucPotvrda.cmbPotPret.SelectedValue is DateTime selectedDate)
            {
                potvrdaKriterijum = new Potvrda { DatumIzdavanja = selectedDate };
            }
            PotvrdaKriterijum kriterijumi = new PotvrdaKriterijum
            {
                vozilo = vozilo,
                poslovniPartner = pp,
                potvrda = potvrdaKriterijum,
                gsp = gsp
            };

            if (kriterijumi.potvrda == null && kriterijumi.gsp == null && kriterijumi.poslovniPartner == null && kriterijumi.vozilo == null)
            {
                MessageBox.Show("Niste izabrali kriterijume za pretragu!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Odgovor odg = Communication.Instance.PretraziPotvrda(kriterijumi);
            if (odg.Signal)
            {
                List<Potvrda> potvrde = (List<Potvrda>)odg.Podaci;

                if (potvrde.Count > 0)
                {
                    MessageBox.Show("Sistem je našao potvrde po zadatim kriterijumima.", "Pretraga potvrde", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    PostaviPotvrda(potvrde);
                }
                else MessageBox.Show("Nema potvrda koji odgovaraju pretrazi.", "Pretraga potvrde", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
                MessageBox.Show("Sistem ne može da nađe potvrde po zadatim kriterijumima.", "Pretraga potvrde", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        internal void PrikaziDetalje()
        {
            PodesiPolja(true);

            List<Potvrda> potvrde = VratiPotvrdu();
            if (potvrde == null) return;
            if (potvrde.Count > 0)
            {
                //PostaviPotvrda(potvrde);
                //MessageBox.Show("Sistem je našao potvrdu.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                glavnaPotvrda = potvrde[0];
                stavkaPotvrde = glavnaPotvrda.StavkaPotvrde;

                stavkeZaBrisanje.Clear();
                this.ukupanIznos = glavnaPotvrda.UkupanIznos;
                ucPotvrda.btnDodaj.Enabled = true;
                ucPotvrda.btnObrisiStavku.Enabled = stavkaPotvrde != null && stavkaPotvrde.Count > 0;
            }
            if (stavkaPotvrde != null)
            {
                foreach (var stavka in stavkaPotvrde)
                {
                    // povezujemo Vozilo, Gsp i PP ako objekti nisu potpuno popunjeni sa servera
                    if (stavka.Vozilo != null)
                    {
                        stavka.Vozilo = sviVozilo.FirstOrDefault(v => v.IdVozilo == stavka.Vozilo.IdVozilo);
                    }
                }
            }
            ucPotvrda.btnPromeni.Enabled = true;

            if (glavnaPotvrda.Gsp != null)
                ucPotvrda.cmbGsp.SelectedValue = glavnaPotvrda.Gsp.IdGsp;
            else
                ucPotvrda.cmbGsp.SelectedIndex = -1;

            if (glavnaPotvrda.PoslovniPartner != null)
                ucPotvrda.cmbPP.SelectedValue = glavnaPotvrda.PoslovniPartner.IdPoslovniPartner;
            else
                ucPotvrda.cmbPP.SelectedIndex = -1;


            ucPotvrda.dtpDatumIzd.Value = glavnaPotvrda.DatumIzdavanja;
            ucPotvrda.txtUkupanIznos.Text = glavnaPotvrda.UkupanIznos.ToString();


            ucPotvrda.dgvStavkaPotvrde.DataSource = null;
            ucPotvrda.dgvStavkaPotvrde.AutoGenerateColumns = true;
            ucPotvrda.dgvStavkaPotvrde.DataSource = stavkaPotvrde;
            ucPotvrda.dgvStavkaPotvrde.ClearSelection();

            ResetujPoljaStavke();
            SakrijKoloneStavki();
            ucPotvrda.btnObrisiStavku.Enabled = stavkaPotvrde != null && stavkaPotvrde.Count > 0;
        }

        private void SakrijKoloneStavki()
        {
            ucPotvrda.dgvStavkaPotvrde.Columns["Potvrda"].Visible = false;
            ucPotvrda.dgvStavkaPotvrde.Columns["TableName"].Visible = false;
            ucPotvrda.dgvStavkaPotvrde.Columns["Values"].Visible = false;
            ucPotvrda.dgvStavkaPotvrde.Columns["UpdateText"].Visible = false;
            ucPotvrda.dgvStavkaPotvrde.Columns["WhereCondition"].Visible = false;
            ucPotvrda.dgvStavkaPotvrde.Columns["IdColumn"].Visible = false;
            ucPotvrda.dgvStavkaPotvrde.Columns["ColumnName"].Visible = false;
        }

        private void PodesiPolja(bool vrednost)
        {
          
            ucPotvrda.dtpDatumIzd.Enabled = vrednost;
            ucPotvrda.cmbGsp.Enabled = vrednost;
            ucPotvrda.cmbPP.Enabled = vrednost;
            ucPotvrda.cmbVozilo.Enabled = vrednost;
            ucPotvrda.dtpVracanje.Enabled = vrednost;
            ucPotvrda.dtpPreuzimanje.Enabled = vrednost;
            ucPotvrda.dgvStavkaPotvrde.Enabled = vrednost;
        }

        private void ResetujPoljaStavke()
        {
            ucPotvrda.txtCenaPoDanu.Text = string.Empty;
            ucPotvrda.dtpPreuzimanje.Value = DateTime.Now;
            ucPotvrda.dtpVracanje.Value = DateTime.Now;
            ucPotvrda.txtIznos.Text = string.Empty;
            ucPotvrda.cmbVozilo.SelectedIndex = -1;
        }

        internal void ObrisiPotvrda()
        {

            List<Potvrda> potvrde = VratiPotvrdu();
            if (potvrde == null || potvrde.Count == 0)
            {
                MessageBox.Show("Sistem ne može da obriše potvrdu!", "Brisanje potvrde", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (potvrde[0].Gsp == null || potvrde[0].PoslovniPartner == null)
            {
                MessageBox.Show("Potvrda nema vezan GSP ili Poslovnog Partnera!");
                return;
            }

            Odgovor odg = Communication.Instance.ObrisiPotvrda(potvrde[0]);

            if (odg.Signal)
            {
                MessageBox.Show("Sistem je obrisao potvrdu!", "Brisanje potvrde", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VratiListuSviPotvrda();
            }
            else MessageBox.Show("Sistem ne može da obriše potvrdu!", "Brisanje potvrde", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
            UkljuciDGVEvent();

        }
        internal void PrikaziStavka()
        {
            try
            {
                if (ucPotvrda.dgvStavkaPotvrde.SelectedRows.Count == 0)
                {
                    return;
                }
                if (glavnaPotvrda == null)
                {
                    MessageBox.Show("Nije selektovana potvrda.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var selectedRow = ucPotvrda.dgvStavkaPotvrde.SelectedRows[0];
                if (selectedRow.IsNewRow)
                {
                    return;
                }
                var dataBound = selectedRow.DataBoundItem;
                if (dataBound == null)
                {
                    return;
                }
                StavkaPotvrde stavka = dataBound as StavkaPotvrde;
                if (stavka == null)
                {
                    return;
                }

                if (stavka.Vozilo != null && sviVozilo != null)
                {
                    stavka.Vozilo = sviVozilo.FirstOrDefault(v => v.IdVozilo == stavka.Vozilo.IdVozilo);
                }

                this.trenutnaStavkaZaIzmenu = stavka;
                OsveziPolja();

                if (stavka.Vozilo != null)
                {
                    ucPotvrda.cmbVozilo.SelectedValue = stavka.Vozilo.IdVozilo;
                }
                else
                {
                    ucPotvrda.cmbVozilo.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da prikaže stavku. " + ex.Message);
                return;
            }
        }
        internal void OsveziPolja()
        {
            if (trenutnaStavkaZaIzmenu == null)
            {
                ResetujPoljaStavke();
                return;
            }
            if (trenutnaStavkaZaIzmenu.Vozilo != null)
            {
                ucPotvrda.txtCenaPoDanu.Text = trenutnaStavkaZaIzmenu.Vozilo.CenaPoDanu.ToString();
            }
            else
            {
                ucPotvrda.txtCenaPoDanu.Text = string.Empty;
            }
            ucPotvrda.dtpPreuzimanje.Value = trenutnaStavkaZaIzmenu.DatumPreuzimanja;
            ucPotvrda.dtpVracanje.Value = trenutnaStavkaZaIzmenu.DatumVracanja;
            ucPotvrda.txtIznos.Text = trenutnaStavkaZaIzmenu.Iznos.ToString();
            ucPotvrda.txtUkupanIznos.Text = ukupanIznos.ToString();
        }
        internal void IskljuciDGVEvent()
        {
            ucPotvrda.dataGridView1.SelectionChanged -= ucPotvrda.dataGridView1_SelectionChanged;
        }

        internal void UkljuciDGVEvent()
        {
            ucPotvrda.dataGridView1.SelectionChanged -= ucPotvrda.dataGridView1_SelectionChanged;
            ucPotvrda.dataGridView1.SelectionChanged += ucPotvrda.dataGridView1_SelectionChanged;
        }

        internal void Promeni()
        {
            if (PromeniStavku())
            {
                if (glavnaPotvrda == null)
                {
                    MessageBox.Show("Nije učitana potvrda za izmenu!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Potvrda potvrdaZaIzmenu = new Potvrda
                {
                    IdPotvrda = glavnaPotvrda.IdPotvrda,
                    Gsp = (Gsp)ucPotvrda.cmbGsp.SelectedItem,
                    PoslovniPartner = (PoslovniPartner)ucPotvrda.cmbPP.SelectedItem,
                    DatumIzdavanja = DateTime.Parse(ucPotvrda.dtpDatumIzd.Text),
                    UkupanIznos = ukupanIznos,
                    StavkaPotvrde = stavkaPotvrde,
                    StavkeZaBrisanje = stavkeZaBrisanje
                };
                if (potvrdaZaIzmenu.Gsp == null || potvrdaZaIzmenu.PoslovniPartner == null)
                {
                    MessageBox.Show("Morate odabrati GSP i Poslovnog Partnera.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Odgovor odgovor = Communication.Instance.PromeniPotvrda(potvrdaZaIzmenu);

                if (odgovor.Signal)
                {
                    MessageBox.Show("Sistem je promenio potvrdu!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    VratiListuSviPotvrda();
                    PodesiPolja(false);
                    ResetujPoljaStavke();
                    stavkaPotvrde.Clear();
                    stavkeZaBrisanje.Clear();
                    ucPotvrda.dgvStavkaPotvrde.DataSource = null;
                    this.ukupanIznos = 0;
                    glavnaPotvrda = null;
                }
                else
                {
                    MessageBox.Show($"Sistem ne može da promeni potvrdu.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        internal bool PromeniStavku()
        {
            if (trenutnaStavkaZaIzmenu == null)
            {
                MessageBox.Show("Nije odabrana stavka za izmenu!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                if (ucPotvrda.cmbVozilo.SelectedItem == null)
                {
                    MessageBox.Show("Izaberite vozilo.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                DateTime datumPreuzimanja = ucPotvrda.dtpPreuzimanje.Value.Date;
                DateTime datumVracanja = ucPotvrda.dtpVracanje.Value.Date;
                Vozilo novoVozilo = (Vozilo)ucPotvrda.cmbVozilo.SelectedItem;

                if (datumPreuzimanja >= datumVracanja)
                {
                    MessageBox.Show("Datum preuzimanja mora biti pre datuma vraćanja.", "Greška unosa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                ukupanIznos -= trenutnaStavkaZaIzmenu.Iznos;

                trenutnaStavkaZaIzmenu.Vozilo = novoVozilo;
                trenutnaStavkaZaIzmenu.DatumPreuzimanja = datumPreuzimanja;
                trenutnaStavkaZaIzmenu.DatumVracanja = datumVracanja;
                trenutnaStavkaZaIzmenu.CenaPoDanu = novoVozilo.CenaPoDanu;
                trenutnaStavkaZaIzmenu.Iznos = novoVozilo.CenaPoDanu * (datumVracanja-datumPreuzimanja).Days;

                ucPotvrda.dgvStavkaPotvrde.DataSource = null;
                ucPotvrda.dgvStavkaPotvrde.DataSource = stavkaPotvrde;
                SakrijKoloneStavki();

                ukupanIznos += trenutnaStavkaZaIzmenu.Iznos;

                glavnaPotvrda.UkupanIznos = ukupanIznos;

                ResetujPoljaStavke();
                ucPotvrda.btnPromeni.Enabled = false; 
                trenutnaStavkaZaIzmenu = null; 

                MessageBox.Show("Stavka je uspešno izmenjena!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom izmene stavke!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        internal void AzurirajPrikaz()
        {
            if (trenutnaStavkaZaIzmenu == null || ucPotvrda.cmbVozilo.SelectedItem == null)
            {
                return;
            }

            try
            {
                Vozilo odabranoVozilo = (Vozilo)ucPotvrda.cmbVozilo.SelectedItem;
                DateTime datumPreuzimanja = ucPotvrda.dtpPreuzimanje.Value.Date;
                DateTime datumVracanja = ucPotvrda.dtpVracanje.Value.Date;

                double novaCenaPoDanu = odabranoVozilo.CenaPoDanu;
                double noviIznos = 0;

                if (datumPreuzimanja < datumVracanja)
                {
                    int brojDana = (datumVracanja - datumPreuzimanja).Days;
                    noviIznos = novaCenaPoDanu * brojDana;
                }

                ucPotvrda.txtCenaPoDanu.Text = novaCenaPoDanu.ToString();
                ucPotvrda.txtIznos.Text = noviIznos.ToString();

                ucPotvrda.txtUkupanIznos.Text = ukupanIznos.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška");
            }
        }

        internal void KreirajStavka()
        {
            try
            {
                if (glavnaPotvrda == null)
                {
                    MessageBox.Show("Prvo odaberite potvrdu.");
                    return;
                }
                if (ucPotvrda.cmbVozilo.SelectedItem == null)
                {
                    MessageBox.Show("Izaberite vozilo.");
                    return;
                }
                StavkaPotvrde stavka = new StavkaPotvrde();

                Vozilo ucitanoVozilo = (Vozilo)ucPotvrda.cmbVozilo.SelectedItem;

                stavka.Rb = 0;
                stavka.Potvrda = new Potvrda { IdPotvrda = glavnaPotvrda.IdPotvrda };
                stavka.Vozilo = ucitanoVozilo;
                stavka.DatumPreuzimanja = ucPotvrda.dtpPreuzimanje.Value.Date;
                stavka.DatumVracanja = ucPotvrda.dtpVracanje.Value.Date;
                stavka.CenaPoDanu = ucitanoVozilo.CenaPoDanu;
                stavka.Iznos = stavka.CenaPoDanu * (stavka.DatumVracanja - stavka.DatumPreuzimanja).Days;

                stavkaPotvrde.Add(stavka);

                ucPotvrda.dgvStavkaPotvrde.DataSource = null;
                ucPotvrda.dgvStavkaPotvrde.DataSource = stavkaPotvrde;

                ucPotvrda.dgvStavkaPotvrde.ClearSelection();
                if (ucPotvrda.dgvStavkaPotvrde.Rows.Count > 0)
                {
                    int lastIndex = ucPotvrda.dgvStavkaPotvrde.Rows.Count - 1;
                    if (!ucPotvrda.dgvStavkaPotvrde.Rows[lastIndex].IsNewRow)
                    {
                        ucPotvrda.dgvStavkaPotvrde.Rows[lastIndex].Selected = true;
                    }
                }

                ukupanIznos += stavka.Iznos;
                glavnaPotvrda.UkupanIznos = ukupanIznos;
                ucPotvrda.txtUkupanIznos.Text = ukupanIznos.ToString();

                ucPotvrda.btnObrisiStavku.Enabled = true;
                SakrijKoloneStavki();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne moze da doda stavku! " + ex.Message);
            }
        }

        internal void ObrisiStavka()
        {
            if (ucPotvrda.dgvStavkaPotvrde.SelectedRows.Count == 0)
            {
                MessageBox.Show("Odaberite stavku za brisanje.");
                return;
            }
            int IdZaBrisanje = ucPotvrda.dgvStavkaPotvrde.SelectedRows[0].Index;
            var stavka = ucPotvrda.dgvStavkaPotvrde.Rows[IdZaBrisanje].DataBoundItem as StavkaPotvrde;
            if (stavka == null)
            {
                return;
            }

            ukupanIznos -= stavka.Iznos;
            if (ukupanIznos < 0) ukupanIznos = 0;
            ucPotvrda.txtUkupanIznos.Text = ukupanIznos.ToString();

            if (stavka.Rb > 0)
            {
                stavkeZaBrisanje.Add(stavka);
            }

            stavkaPotvrde.Remove(stavka);
            ucPotvrda.dgvStavkaPotvrde.DataSource = null;
            ucPotvrda.dgvStavkaPotvrde.AutoGenerateColumns = true;
            ucPotvrda.dgvStavkaPotvrde.DataSource = stavkaPotvrde;
            SakrijKoloneStavki();

            if (stavkaPotvrde.Count > 0)
            {
                int newIndex = Math.Min(IdZaBrisanje, ucPotvrda.dgvStavkaPotvrde.Rows.Count - 1);
                if (newIndex >= 0 && !ucPotvrda.dgvStavkaPotvrde.Rows[newIndex].IsNewRow)
                {
                    ucPotvrda.dgvStavkaPotvrde.ClearSelection();
                    ucPotvrda.dgvStavkaPotvrde.Rows[newIndex].Selected = true;
                    var nova = ucPotvrda.dgvStavkaPotvrde.Rows[newIndex].DataBoundItem as StavkaPotvrde;
                    if (nova != null)
                    {
                        trenutnaStavkaZaIzmenu = nova;
                        OsveziPolja();
                    }
                }
                ucPotvrda.btnObrisiStavku.Enabled = true;
            }
            else
            {
                ucPotvrda.btnObrisiStavku.Enabled = false;
            }
        }
    }
}
