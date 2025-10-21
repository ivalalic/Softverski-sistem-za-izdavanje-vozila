namespace Klijent.UserControls.Potvrda
{
    partial class UCKreirajPotvrda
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
            labelKreirajPotvrda = new Label();
            btnKreirajPotvrda = new Button();
            Gsp = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbGsp = new ComboBox();
            cmbPP = new ComboBox();
            dtpDatumIzd = new DateTimePicker();
            txtUkupanIznos = new TextBox();
            groupBox1 = new GroupBox();
            btnDodajStavku = new Button();
            dgvStavkaPotvrde = new DataGridView();
            dtpVracanje = new DateTimePicker();
            dtpPreuzimanje = new DateTimePicker();
            cmbVozilo = new ComboBox();
            txtIznos = new TextBox();
            txtCenaPoDanu = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label1 = new Label();
            btnZapamti = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStavkaPotvrde).BeginInit();
            SuspendLayout();
            // 
            // labelKreirajPotvrda
            // 
            labelKreirajPotvrda.Anchor = AnchorStyles.None;
            labelKreirajPotvrda.AutoSize = true;
            labelKreirajPotvrda.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelKreirajPotvrda.Location = new Point(89, 0);
            labelKreirajPotvrda.Name = "labelKreirajPotvrda";
            labelKreirajPotvrda.Size = new Size(266, 50);
            labelKreirajPotvrda.TabIndex = 0;
            labelKreirajPotvrda.Text = "Kreiraj potvrdu";
            // 
            // btnKreirajPotvrda
            // 
            btnKreirajPotvrda.Anchor = AnchorStyles.None;
            btnKreirajPotvrda.BackColor = SystemColors.ControlDark;
            btnKreirajPotvrda.Location = new Point(25, 108);
            btnKreirajPotvrda.Name = "btnKreirajPotvrda";
            btnKreirajPotvrda.Size = new Size(395, 29);
            btnKreirajPotvrda.TabIndex = 1;
            btnKreirajPotvrda.Text = "Kreiraj";
            btnKreirajPotvrda.UseVisualStyleBackColor = false;
            btnKreirajPotvrda.Click += btnKreirajPotvrda_Click;
            // 
            // Gsp
            // 
            Gsp.Anchor = AnchorStyles.None;
            Gsp.AutoSize = true;
            Gsp.Location = new Point(19, 166);
            Gsp.Name = "Gsp";
            Gsp.Size = new Size(37, 20);
            Gsp.TabIndex = 2;
            Gsp.Text = "Gsp:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(19, 210);
            label2.Name = "label2";
            label2.Size = new Size(118, 20);
            label2.TabIndex = 3;
            label2.Text = "Poslovni partner:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Location = new Point(19, 256);
            label3.Name = "label3";
            label3.Size = new Size(124, 20);
            label3.TabIndex = 4;
            label3.Text = "Datum izdavanja:";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Location = new Point(19, 304);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 5;
            label4.Text = "Ukupan iznos:";
            // 
            // cmbGsp
            // 
            cmbGsp.Anchor = AnchorStyles.None;
            cmbGsp.Enabled = false;
            cmbGsp.FormattingEnabled = true;
            cmbGsp.Location = new Point(176, 158);
            cmbGsp.Name = "cmbGsp";
            cmbGsp.Size = new Size(244, 28);
            cmbGsp.TabIndex = 6;
            // 
            // cmbPP
            // 
            cmbPP.Anchor = AnchorStyles.None;
            cmbPP.Enabled = false;
            cmbPP.FormattingEnabled = true;
            cmbPP.Location = new Point(176, 202);
            cmbPP.Name = "cmbPP";
            cmbPP.Size = new Size(244, 28);
            cmbPP.TabIndex = 7;
            // 
            // dtpDatumIzd
            // 
            dtpDatumIzd.Anchor = AnchorStyles.None;
            dtpDatumIzd.Enabled = false;
            dtpDatumIzd.Location = new Point(176, 251);
            dtpDatumIzd.Name = "dtpDatumIzd";
            dtpDatumIzd.Size = new Size(244, 27);
            dtpDatumIzd.TabIndex = 8;
            // 
            // txtUkupanIznos
            // 
            txtUkupanIznos.Anchor = AnchorStyles.None;
            txtUkupanIznos.Location = new Point(176, 297);
            txtUkupanIznos.Name = "txtUkupanIznos";
            txtUkupanIznos.ReadOnly = true;
            txtUkupanIznos.Size = new Size(244, 27);
            txtUkupanIznos.TabIndex = 9;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.None;
            groupBox1.Controls.Add(btnDodajStavku);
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
            groupBox1.Location = new Point(19, 353);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(401, 511);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Stavka potvrde";
            // 
            // btnDodajStavku
            // 
            btnDodajStavku.Enabled = false;
            btnDodajStavku.Location = new Point(250, 265);
            btnDodajStavku.Name = "btnDodajStavku";
            btnDodajStavku.Size = new Size(120, 29);
            btnDodajStavku.TabIndex = 11;
            btnDodajStavku.Text = "Dodaj stavku";
            btnDodajStavku.UseVisualStyleBackColor = true;
            btnDodajStavku.Click += btnDodajStavku_Click;
            // 
            // dgvStavkaPotvrde
            // 
            dgvStavkaPotvrde.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStavkaPotvrde.Enabled = false;
            dgvStavkaPotvrde.Location = new Point(6, 301);
            dgvStavkaPotvrde.Name = "dgvStavkaPotvrde";
            dgvStavkaPotvrde.RowHeadersWidth = 51;
            dgvStavkaPotvrde.Size = new Size(368, 188);
            dgvStavkaPotvrde.TabIndex = 10;
            // 
            // dtpVracanje
            // 
            dtpVracanje.Enabled = false;
            dtpVracanje.Location = new Point(172, 133);
            dtpVracanje.Name = "dtpVracanje";
            dtpVracanje.Size = new Size(202, 27);
            dtpVracanje.TabIndex = 9;
            // 
            // dtpPreuzimanje
            // 
            dtpPreuzimanje.Enabled = false;
            dtpPreuzimanje.Location = new Point(172, 82);
            dtpPreuzimanje.Name = "dtpPreuzimanje";
            dtpPreuzimanje.Size = new Size(202, 27);
            dtpPreuzimanje.TabIndex = 8;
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
            // txtIznos
            // 
            txtIznos.Location = new Point(172, 182);
            txtIznos.Name = "txtIznos";
            txtIznos.ReadOnly = true;
            txtIznos.Size = new Size(198, 27);
            txtIznos.TabIndex = 6;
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
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 239);
            label8.Name = "label8";
            label8.Size = new Size(53, 20);
            label8.TabIndex = 4;
            label8.Text = "Vozilo:";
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
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 140);
            label6.Name = "label6";
            label6.Size = new Size(116, 20);
            label6.TabIndex = 2;
            label6.Text = "Datum vracanja:";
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 37);
            label1.Name = "label1";
            label1.Size = new Size(104, 20);
            label1.TabIndex = 0;
            label1.Text = "Cena po danu:";
            // 
            // btnZapamti
            // 
            btnZapamti.Anchor = AnchorStyles.None;
            btnZapamti.Enabled = false;
            btnZapamti.Location = new Point(73, 870);
            btnZapamti.Name = "btnZapamti";
            btnZapamti.Size = new Size(282, 29);
            btnZapamti.TabIndex = 11;
            btnZapamti.Text = "Zapamti";
            btnZapamti.UseVisualStyleBackColor = true;
            btnZapamti.Click += btnZapamti_Click;
            // 
            // UCKreirajPotvrda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnZapamti);
            Controls.Add(groupBox1);
            Controls.Add(txtUkupanIznos);
            Controls.Add(dtpDatumIzd);
            Controls.Add(cmbPP);
            Controls.Add(cmbGsp);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Gsp);
            Controls.Add(btnKreirajPotvrda);
            Controls.Add(labelKreirajPotvrda);
            Name = "UCKreirajPotvrda";
            Size = new Size(443, 910);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStavkaPotvrde).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelKreirajPotvrda;
        private Button btnKreirajPotvrda;
        private Label Gsp;
        private Label label2;
        private Label label3;
        private Label label4;
        private GroupBox groupBox1;
        private Label label6;
        private Label label5;
        private Label label1;
        private Label label8;
        private Label label7;
        internal ComboBox cmbGsp;
        internal ComboBox cmbPP;
        internal DateTimePicker dtpDatumIzd;
        internal TextBox txtUkupanIznos;
        internal DateTimePicker dtpVracanje;
        internal DateTimePicker dtpPreuzimanje;
        internal ComboBox cmbVozilo;
        internal TextBox txtIznos;
        internal TextBox txtCenaPoDanu;
        internal DataGridView dgvStavkaPotvrde;
        internal Button btnZapamti;
        internal Button btnDodajStavku;
    }
}
