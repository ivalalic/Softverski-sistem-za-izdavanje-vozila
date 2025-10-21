namespace Klijent.UserControls.Poslovni_partner
{
    partial class UCFizickoLice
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtIme = new TextBox();
            txtPrezime = new TextBox();
            txtJmbg = new TextBox();
            txtBrLicKar = new TextBox();
            labelTel = new Label();
            txtTelefon = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(28, 135);
            label1.Name = "label1";
            label1.Size = new Size(48, 20);
            label1.TabIndex = 0;
            label1.Text = "Jmbg:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(28, 183);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 1;
            label2.Text = "Broj lične karte:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Location = new Point(28, 41);
            label3.Name = "label3";
            label3.Size = new Size(37, 20);
            label3.TabIndex = 2;
            label3.Text = "Ime:";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Location = new Point(28, 86);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 3;
            label4.Text = "Prezime:";
            // 
            // txtIme
            // 
            txtIme.Anchor = AnchorStyles.None;
            txtIme.Location = new Point(155, 34);
            txtIme.Name = "txtIme";
            txtIme.Size = new Size(125, 27);
            txtIme.TabIndex = 4;
            // 
            // txtPrezime
            // 
            txtPrezime.Anchor = AnchorStyles.None;
            txtPrezime.Location = new Point(155, 79);
            txtPrezime.Name = "txtPrezime";
            txtPrezime.Size = new Size(125, 27);
            txtPrezime.TabIndex = 5;
            // 
            // txtJmbg
            // 
            txtJmbg.Anchor = AnchorStyles.None;
            txtJmbg.Location = new Point(155, 128);
            txtJmbg.Name = "txtJmbg";
            txtJmbg.Size = new Size(125, 27);
            txtJmbg.TabIndex = 6;
            // 
            // txtBrLicKar
            // 
            txtBrLicKar.Anchor = AnchorStyles.None;
            txtBrLicKar.Location = new Point(155, 176);
            txtBrLicKar.Name = "txtBrLicKar";
            txtBrLicKar.Size = new Size(125, 27);
            txtBrLicKar.TabIndex = 7;
            // 
            // labelTel
            // 
            labelTel.Anchor = AnchorStyles.None;
            labelTel.AutoSize = true;
            labelTel.Location = new Point(28, 223);
            labelTel.Name = "labelTel";
            labelTel.Size = new Size(61, 20);
            labelTel.TabIndex = 8;
            labelTel.Text = "Telefon:";
            // 
            // txtTelefon
            // 
            txtTelefon.Anchor = AnchorStyles.None;
            txtTelefon.Location = new Point(155, 220);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(125, 27);
            txtTelefon.TabIndex = 9;
            // 
            // UCFizickoLice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtTelefon);
            Controls.Add(labelTel);
            Controls.Add(txtBrLicKar);
            Controls.Add(txtJmbg);
            Controls.Add(txtPrezime);
            Controls.Add(txtIme);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UCFizickoLice";
            Size = new Size(312, 282);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        internal TextBox txtIme;
        internal TextBox txtPrezime;
        internal TextBox txtJmbg;
        internal TextBox txtBrLicKar;
        internal TextBox txtTelefon;
        internal Label labelTel;
    }
}
