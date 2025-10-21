namespace Klijent.UserControls.Potvrda
{
    partial class UCPotvrda
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtCenaPoDanu = new TextBox();
            txtIznos = new TextBox();
            cmbVozilo = new ComboBox();
            dtpPreuzimanje = new DateTimePicker();
            dtpVracanje = new DateTimePicker();
            dgvStavkaPotvrde = new DataGridView();
            groupBox1 = new GroupBox();
            btnObrisiStavku = new Button();
            btnDodaj = new Button();
            btnPromeni = new Button();
            Gsp = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbGsp = new ComboBox();
            cmbPP = new ComboBox();
            dtpDatumIzd = new DateTimePicker();
            txtUkupanIznos = new TextBox();
            label9 = new Label();
            dataGridView1 = new DataGridView();
            groupBox2 = new GroupBox();
            btnOcistiKriterijume = new Button();
            cmbPotPret = new ComboBox();
            btnPretraga = new Button();
            Potvrda = new Label();
            cmbVoziloPret = new ComboBox();
            label12 = new Label();
            cmbPPPret = new ComboBox();
            cmbGspPret = new ComboBox();
            label10 = new Label();
            label11 = new Label();
            btnObrisiPotvrdu = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStavkaPotvrde).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 37);
            label1.Name = "label1";
            label1.Size = new Size(104, 20);
            label1.TabIndex = 0;
            label1.Text = "Cena po danu:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 89);
            label5.Name = "label5";
            label5.Size = new Size(143, 20);
            label5.TabIndex = 1;
            label5.Text = "Datum preuzimanja:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 140);
            label6.Name = "label6";
            label6.Size = new Size(116, 20);
            label6.TabIndex = 2;
            label6.Text = "Datum vracanja:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 189);
            label7.Name = "label7";
            label7.Size = new Size(46, 20);
            label7.TabIndex = 3;
            label7.Text = "Iznos:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 239);
            label8.Name = "label8";
            label8.Size = new Size(53, 20);
            label8.TabIndex = 4;
            label8.Text = "Vozilo:";
            // 
            // txtCenaPoDanu
            // 
            txtCenaPoDanu.Enabled = false;
            txtCenaPoDanu.Location = new Point(172, 30);
            txtCenaPoDanu.Name = "txtCenaPoDanu";
            txtCenaPoDanu.ReadOnly = true;
            txtCenaPoDanu.Size = new Size(198, 27);
            txtCenaPoDanu.TabIndex = 5;
            // 
            // txtIznos
            // 
            txtIznos.Location = new Point(172, 182);
            txtIznos.Name = "txtIznos";
            txtIznos.ReadOnly = true;
            txtIznos.Size = new Size(198, 27);
            txtIznos.TabIndex = 6;
            // 
            // cmbVozilo
            // 
            cmbVozilo.Enabled = false;
            cmbVozilo.FormattingEnabled = true;
            cmbVozilo.Location = new Point(172, 231);
            cmbVozilo.Name = "cmbVozilo";
            cmbVozilo.Size = new Size(198, 28);
            cmbVozilo.TabIndex = 7;
            // 
            // dtpPreuzimanje
            // 
            dtpPreuzimanje.Enabled = false;
            dtpPreuzimanje.Location = new Point(172, 82);
            dtpPreuzimanje.Name = "dtpPreuzimanje";
            dtpPreuzimanje.Size = new Size(202, 27);
            dtpPreuzimanje.TabIndex = 8;
            // 
            // dtpVracanje
            // 
            dtpVracanje.Enabled = false;
            dtpVracanje.Location = new Point(172, 133);
            dtpVracanje.Name = "dtpVracanje";
            dtpVracanje.Size = new Size(202, 27);
            dtpVracanje.TabIndex = 9;
            // 
            // dgvStavkaPotvrde
            // 
            dgvStavkaPotvrde.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStavkaPotvrde.Enabled = false;
            dgvStavkaPotvrde.Location = new Point(6, 301);
            dgvStavkaPotvrde.Name = "dgvStavkaPotvrde";
            dgvStavkaPotvrde.RowHeadersWidth = 51;
            dgvStavkaPotvrde.Size = new Size(389, 188);
            dgvStavkaPotvrde.TabIndex = 10;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.None;
            groupBox1.Controls.Add(btnObrisiStavku);
            groupBox1.Controls.Add(btnDodaj);
            groupBox1.Controls.Add(btnPromeni);
            groupBox1.Controls.Add(dgvStavkaPotvrde);
            groupBox1.Controls.Add(dtpVracanje);
            groupBox1.Controls.Add(dtpPreuzimanje);
            groupBox1.Controls.Add(cmbVozilo);
            groupBox1.Controls.Add(txtIznos);
            groupBox1.Controls.Add(txtCenaPoDanu);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(19, 260);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(401, 539);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "Stavka potvrde";
            // 
            // btnObrisiStavku
            // 
            btnObrisiStavku.Enabled = false;
            btnObrisiStavku.Location = new Point(172, 269);
            btnObrisiStavku.Name = "btnObrisiStavku";
            btnObrisiStavku.Size = new Size(94, 29);
            btnObrisiStavku.TabIndex = 28;
            btnObrisiStavku.Text = "Obrisi";
            btnObrisiStavku.UseVisualStyleBackColor = true;
            btnObrisiStavku.Click += btnObrisiStavku_Click;
            // 
            // btnDodaj
            // 
            btnDodaj.Enabled = false;
            btnDodaj.Location = new Point(301, 269);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(94, 29);
            btnDodaj.TabIndex = 27;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnPromeni
            // 
            btnPromeni.Enabled = false;
            btnPromeni.Location = new Point(301, 504);
            btnPromeni.Name = "btnPromeni";
            btnPromeni.Size = new Size(94, 29);
            btnPromeni.TabIndex = 26;
            btnPromeni.Text = "Promeni";
            btnPromeni.UseVisualStyleBackColor = true;
            btnPromeni.Click += btnPromeni_Click;
            // 
            // Gsp
            // 
            Gsp.Anchor = AnchorStyles.None;
            Gsp.AutoSize = true;
            Gsp.Location = new Point(19, 73);
            Gsp.Name = "Gsp";
            Gsp.Size = new Size(37, 20);
            Gsp.TabIndex = 13;
            Gsp.Text = "Gsp:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(19, 117);
            label2.Name = "label2";
            label2.Size = new Size(118, 20);
            label2.TabIndex = 14;
            label2.Text = "Poslovni partner:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Location = new Point(19, 163);
            label3.Name = "label3";
            label3.Size = new Size(124, 20);
            label3.TabIndex = 15;
            label3.Text = "Datum izdavanja:";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Location = new Point(19, 211);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 16;
            label4.Text = "Ukupan iznos:";
            // 
            // cmbGsp
            // 
            cmbGsp.Anchor = AnchorStyles.None;
            cmbGsp.Enabled = false;
            cmbGsp.FormattingEnabled = true;
            cmbGsp.Location = new Point(176, 65);
            cmbGsp.Name = "cmbGsp";
            cmbGsp.Size = new Size(244, 28);
            cmbGsp.TabIndex = 17;
            // 
            // cmbPP
            // 
            cmbPP.Anchor = AnchorStyles.None;
            cmbPP.Enabled = false;
            cmbPP.FormattingEnabled = true;
            cmbPP.Location = new Point(176, 109);
            cmbPP.Name = "cmbPP";
            cmbPP.Size = new Size(244, 28);
            cmbPP.TabIndex = 18;
            // 
            // dtpDatumIzd
            // 
            dtpDatumIzd.Anchor = AnchorStyles.None;
            dtpDatumIzd.Enabled = false;
            dtpDatumIzd.Location = new Point(176, 156);
            dtpDatumIzd.Name = "dtpDatumIzd";
            dtpDatumIzd.Size = new Size(244, 27);
            dtpDatumIzd.TabIndex = 19;
            // 
            // txtUkupanIznos
            // 
            txtUkupanIznos.Anchor = AnchorStyles.None;
            txtUkupanIznos.Location = new Point(176, 204);
            txtUkupanIznos.Name = "txtUkupanIznos";
            txtUkupanIznos.ReadOnly = true;
            txtUkupanIznos.Size = new Size(244, 27);
            txtUkupanIznos.TabIndex = 20;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.None;
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(92, -10);
            label9.Name = "label9";
            label9.Size = new Size(149, 50);
            label9.TabIndex = 22;
            label9.Text = "Potvrda";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 247);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(589, 277);
            dataGridView1.TabIndex = 23;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.None;
            groupBox2.Controls.Add(btnOcistiKriterijume);
            groupBox2.Controls.Add(cmbPotPret);
            groupBox2.Controls.Add(btnPretraga);
            groupBox2.Controls.Add(Potvrda);
            groupBox2.Controls.Add(cmbVoziloPret);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(cmbPPPret);
            groupBox2.Controls.Add(cmbGspPret);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Location = new Point(473, 34);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(589, 530);
            groupBox2.TabIndex = 24;
            groupBox2.TabStop = false;
            groupBox2.Text = "Pretraga";
            // 
            // btnOcistiKriterijume
            // 
            btnOcistiKriterijume.Location = new Point(453, 120);
            btnOcistiKriterijume.Name = "btnOcistiKriterijume";
            btnOcistiKriterijume.Size = new Size(94, 29);
            btnOcistiKriterijume.TabIndex = 32;
            btnOcistiKriterijume.Text = "Ocisti";
            btnOcistiKriterijume.UseVisualStyleBackColor = true;
            btnOcistiKriterijume.Click += btnOcistiKriterijume_Click;
            // 
            // cmbPotPret
            // 
            cmbPotPret.FormattingEnabled = true;
            cmbPotPret.Location = new Point(163, 174);
            cmbPotPret.Name = "cmbPotPret";
            cmbPotPret.Size = new Size(244, 28);
            cmbPotPret.TabIndex = 31;
            // 
            // btnPretraga
            // 
            btnPretraga.Location = new Point(453, 174);
            btnPretraga.Name = "btnPretraga";
            btnPretraga.Size = new Size(94, 29);
            btnPretraga.TabIndex = 26;
            btnPretraga.Text = "Pretrazi";
            btnPretraga.UseVisualStyleBackColor = true;
            btnPretraga.Click += btnPretraga_Click;
            // 
            // Potvrda
            // 
            Potvrda.AutoSize = true;
            Potvrda.Location = new Point(6, 182);
            Potvrda.Name = "Potvrda";
            Potvrda.Size = new Size(62, 20);
            Potvrda.TabIndex = 30;
            Potvrda.Text = "Potvrda:";
            // 
            // cmbVoziloPret
            // 
            cmbVoziloPret.FormattingEnabled = true;
            cmbVoziloPret.Location = new Point(163, 124);
            cmbVoziloPret.Name = "cmbVoziloPret";
            cmbVoziloPret.Size = new Size(244, 28);
            cmbVoziloPret.TabIndex = 29;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 129);
            label12.Name = "label12";
            label12.Size = new Size(53, 20);
            label12.TabIndex = 28;
            label12.Text = "Vozilo:";
            // 
            // cmbPPPret
            // 
            cmbPPPret.FormattingEnabled = true;
            cmbPPPret.Location = new Point(163, 75);
            cmbPPPret.Name = "cmbPPPret";
            cmbPPPret.Size = new Size(244, 28);
            cmbPPPret.TabIndex = 27;
            // 
            // cmbGspPret
            // 
            cmbGspPret.FormattingEnabled = true;
            cmbGspPret.Location = new Point(163, 31);
            cmbGspPret.Name = "cmbGspPret";
            cmbGspPret.Size = new Size(244, 28);
            cmbGspPret.TabIndex = 26;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 83);
            label10.Name = "label10";
            label10.Size = new Size(118, 20);
            label10.TabIndex = 25;
            label10.Text = "Poslovni partner:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 39);
            label11.Name = "label11";
            label11.Size = new Size(37, 20);
            label11.TabIndex = 24;
            label11.Text = "Gsp:";
            // 
            // btnObrisiPotvrdu
            // 
            btnObrisiPotvrdu.Anchor = AnchorStyles.None;
            btnObrisiPotvrdu.Location = new Point(932, 570);
            btnObrisiPotvrdu.Name = "btnObrisiPotvrdu";
            btnObrisiPotvrdu.Size = new Size(130, 29);
            btnObrisiPotvrdu.TabIndex = 25;
            btnObrisiPotvrdu.Text = "Obrisi potvrdu";
            btnObrisiPotvrdu.UseVisualStyleBackColor = true;
            btnObrisiPotvrdu.Click += btnObrisiPotvrdu_Click;
            // 
            // UCPotvrda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnObrisiPotvrdu);
            Controls.Add(groupBox2);
            Controls.Add(label9);
            Controls.Add(groupBox1);
            Controls.Add(txtUkupanIznos);
            Controls.Add(dtpDatumIzd);
            Controls.Add(cmbPP);
            Controls.Add(cmbGsp);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Gsp);
            Name = "UCPotvrda";
            Size = new Size(1095, 873);
            ((System.ComponentModel.ISupportInitialize)dgvStavkaPotvrde).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private GroupBox groupBox1;
        private Label Gsp;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label9;
        private GroupBox groupBox2;
        private Label label12;
        private Label label10;
        private Label label11;
        private Button btnObrisiPotvrdu;
        private Button btnPretraga;
        private Label Potvrda;
        internal ComboBox cmbVozilo;
        internal ComboBox cmbGsp;
        internal ComboBox cmbPP;
        internal DateTimePicker dtpDatumIzd;
        internal DataGridView dataGridView1;
        internal ComboBox cmbVoziloPret;
        internal ComboBox cmbPPPret;
        internal ComboBox cmbGspPret;
        internal ComboBox cmbPotPret;
        internal DataGridView dgvStavkaPotvrde;
        internal TextBox txtCenaPoDanu;
        internal DateTimePicker dtpPreuzimanje;
        internal DateTimePicker dtpVracanje;
        internal TextBox txtIznos;
        internal TextBox txtUkupanIznos;
        private Button btnOcistiKriterijume;
        internal Button btnPromeni;
        internal Button btnObrisiStavku;
        internal Button btnDodaj;
    }
}
