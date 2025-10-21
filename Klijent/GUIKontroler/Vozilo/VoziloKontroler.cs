using Common.Communication;
using Domen;
using KorisnickiInterfejs.SCommunication;
using KorisnickiInterfejs.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klijent
{
    internal class VoziloKontroler
    {
        private UCVozilo ucVozilo;

        public VoziloKontroler(UCVozilo ucVozilo)
        {
            this.ucVozilo = ucVozilo;
        }
        public void UbaciVozilo()
        {
            try
            {
                Vozilo vozilo = new Vozilo
                {
                    TipVozila = ucVozilo.txtTipVozila.Text,
                    CenaPoDanu = double.Parse(ucVozilo.txtCenaPoDanu.Text)
                };
                Odgovor odgovor = Communication.Instance.UbaciVozilo(vozilo);
                if (odgovor.Signal)
                {
                    MessageBox.Show("Sistem je zapamtio vozilo.", "Ubaci vozilo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Sistem ne može da zapamti vozilo.", "Ubaci vozilo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
