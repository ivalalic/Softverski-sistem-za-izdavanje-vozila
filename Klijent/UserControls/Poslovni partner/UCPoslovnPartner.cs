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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Klijent.UserControls.Poslovni_partner
{
    public partial class UCPoslovniPartner : UserControl
    {
        UserControl uc;
        PoslovniPartnerKontroler kontroler;
        public UCPoslovniPartner()
        {
            InitializeComponent();
            kontroler = new PoslovniPartnerKontroler(this);
            cmbVrsta.DataSource = new List<string> { "Fizicko lice", "Pravno lice" };
            cmbVrsta.SelectedIndexChanged += CmbVrsta_SelectedIndexChanged;
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            cmbVrsta.SelectedIndex = -1;

        }

        private void DataGridView1_SelectionChanged(object? sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
                return;

            kontroler.PrikaziPP();
        }

        private void CmbVrsta_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbVrsta.SelectedItem == null)
            {
                groupBox.Controls.Clear();
                return; 
            }
            groupBox.Controls.Clear();

            if (cmbVrsta.SelectedItem.ToString() == "Fizicko lice")
            {
                uc = new UCFizickoLice();
            }
            else if (cmbVrsta.SelectedItem.ToString() == "Pravno lice")
            {
                uc = new UCPravnoLice();
            }

            if (uc != null)
            {
                uc.Dock = DockStyle.Fill;
                groupBox.Controls.Add(uc);
            }
        }

        private void btnPretraziPP_Click(object sender, EventArgs e)
        {
            if (cmbVrsta.SelectedIndex == -1 || cmbVrsta.SelectedItem == null)
            {
                MessageBox.Show("Selektujte vrstu!", "Upozorenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                kontroler.PretraziPP();

            }
        }

        private void btnPromeni_Click(object sender, EventArgs e)
        {
            kontroler.PromeniPP();
        }

        private void btnObrisiPP_Click(object sender, EventArgs e)
        {
            kontroler.ObrisiPP();
        }

    }
}
