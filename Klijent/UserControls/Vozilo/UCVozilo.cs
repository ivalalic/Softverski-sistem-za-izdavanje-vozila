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

namespace KorisnickiInterfejs.UserControls
{
    public partial class UCVozilo : UserControl
    {
        private VoziloKontroler kontroler;
        public UCVozilo()
        {
            InitializeComponent();
            kontroler = new VoziloKontroler(this);
        }

        public bool Validacija()
        {
            bool isValid = true;
            if (string.IsNullOrWhiteSpace(txtTipVozila.Text))
            {
                MessageBox.Show("Morate uneti tip vozila.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
            }
            else if (!IspravanTip(txtTipVozila.Text))
            {
                MessageBox.Show("Morate uneti ispravan tip vozila.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
            }
            else if (string.IsNullOrEmpty(txtCenaPoDanu.Text))
            {
                MessageBox.Show("Morate uneti cenu po danu.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                isValid = false;
            }
            else if (!decimal.TryParse(txtCenaPoDanu.Text, out decimal cena))
            {

                MessageBox.Show("Morate uneti broj.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;

            }

            return isValid;

        }
        private bool IspravanTip(string tip)
        {
            string lower = tip.ToLower().Trim();
            return lower.Equals("bus") || lower.Equals("minibus") || lower.Equals("bbus") || lower.Equals("tramvaj") || lower.Equals("slep");
        }

        private void btnUbaci_Click(object sender, EventArgs e)
        {
            if (Validacija())
            {
                kontroler.UbaciVozilo();
            }
        }
    }
}
