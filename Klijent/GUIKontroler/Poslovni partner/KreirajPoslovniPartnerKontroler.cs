using Common.Communication;
using Domen;
using Klijent.UserControls.Poslovni_partner;
using Klijent.UserControls.Potvrda;
using KorisnickiInterfejs.SCommunication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klijent.GUIKontroler
{
    internal class KreirajPoslovniPartnerKontroler
    {
        private UCKreirajPoslovniPartner ucPP;
        private int IdPP;

        public KreirajPoslovniPartnerKontroler(UCKreirajPoslovniPartner ucPP)
        {
            this.ucPP = ucPP;
        }

        internal void KreirajPP()
        {
            PoslovniPartner partner = new PoslovniPartner()
            {
                Telefon = "0"
            };
            Odgovor odgovor = Communication.Instance.KreirajPoslovniPartner(partner);
            if (odgovor.Signal)
            {
                IdPP = ((PoslovniPartner)odgovor.Podaci).IdPoslovniPartner;
                MessageBox.Show("Sistem je kreirao poslovnog partnera!", "Obaveštenje",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                ucPP.txtTelefonPP.Enabled = true;
                ucPP.cmbVrstaPP.Enabled = true;
            }
            else
            {
                MessageBox.Show("Sistem ne može da kreira poslovnog partnera!", "Greška",
                                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
            
        internal void ZapamtiPP()
        {
        if (ucPP.cmbVrstaPP.SelectedIndex == -1 || ucPP.cmbVrstaPP.SelectedItem == null)
        {
            MessageBox.Show("Selektujte vrstu poslovnog partnera!", "Upozorenje",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string telefon = ucPP.txtTelefonPP.Text;
        string vrsta = ucPP.cmbVrstaPP.SelectedItem.ToString();
            PoslovniPartner partner = new PoslovniPartner
            {
                Telefon = telefon,
                IdPoslovniPartner = IdPP
            };
        if (partner == null)
            return; 

        Odgovor odg = Communication.Instance.PromeniPoslovniPartner(partner);

            if (vrsta == "Fizičko lice")
            {
                var uc = ucPP.groupBox.Controls[0] as UCFizickoLice;
                FizickoLice fl = new FizickoLice
                {
                    Ime = uc.txtIme.Text,
                    Prezime = uc.txtPrezime.Text,
                    Jmbg = int.Parse(uc.txtJmbg.Text),
                    BrLicneKarte = int.Parse(uc.txtBrLicKar.Text),
                    Telefon = telefon,
                    IdPoslovniPartner = IdPP
                };
                Communication.Instance.KreirajFizickoLice(fl);
            }
            else if (vrsta == "Pravno lice")
            {
                var uc = ucPP.groupBox.Controls[0] as UCPravnoLice;
                PravnoLice pl = new PravnoLice
                {
                    Naziv = uc.txtNaziv.Text,
                    Pib = int.Parse(uc.txtPib.Text),
                    Adresa = uc.txtAdresa.Text,
                    Telefon = telefon,
                    IdPoslovniPartner = IdPP
                };
                Communication.Instance.KreirajPravnoLice(pl);
            }

        if (odg.Signal)
        {
            MessageBox.Show("Sistem je zapamtio poslovnog partnera.", "Obaveštenje",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show("Sistem ne može da zapamti poslovnog partnera.", "Greška",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    }
}
