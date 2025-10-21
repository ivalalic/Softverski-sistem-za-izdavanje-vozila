namespace Klijent.UserControls.Poslovni_partner
{
    partial class UCPravnoLice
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
            txtPib = new TextBox();
            txtNaziv = new TextBox();
            txtAdresa = new TextBox();
            txtTelefon = new TextBox();
            labelTel = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 55);
            label1.Name = "label1";
            label1.Size = new Size(33, 20);
            label1.TabIndex = 0;
            label1.Text = "Pib:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 112);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 1;
            label2.Text = "Naziv:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 178);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 2;
            label3.Text = "Adresa:";
            // 
            // txtPib
            // 
            txtPib.Location = new Point(127, 48);
            txtPib.Name = "txtPib";
            txtPib.Size = new Size(125, 27);
            txtPib.TabIndex = 3;
            // 
            // txtNaziv
            // 
            txtNaziv.Location = new Point(127, 105);
            txtNaziv.Name = "txtNaziv";
            txtNaziv.Size = new Size(125, 27);
            txtNaziv.TabIndex = 4;
            // 
            // txtAdresa
            // 
            txtAdresa.Location = new Point(127, 171);
            txtAdresa.Name = "txtAdresa";
            txtAdresa.Size = new Size(125, 27);
            txtAdresa.TabIndex = 5;
            // 
            // txtTelefon
            // 
            txtTelefon.Anchor = AnchorStyles.None;
            txtTelefon.Location = new Point(127, 227);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(125, 27);
            txtTelefon.TabIndex = 6;
            // 
            // labelTel
            // 
            labelTel.AutoSize = true;
            labelTel.Location = new Point(29, 234);
            labelTel.Name = "labelTel";
            labelTel.Size = new Size(61, 20);
            labelTel.TabIndex = 7;
            labelTel.Text = "Telefon:";
            // 
            // UCPravnoLice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(labelTel);
            Controls.Add(txtTelefon);
            Controls.Add(txtAdresa);
            Controls.Add(txtNaziv);
            Controls.Add(txtPib);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UCPravnoLice";
            Size = new Size(312, 281);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        internal TextBox txtPib;
        internal TextBox txtNaziv;
        internal TextBox txtAdresa;
        internal TextBox txtTelefon;
        internal Label labelTel;
    }
}
