namespace KorisnickiInterfejs.UserControls
{
    partial class UCVozilo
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
            lblTipVoz = new Label();
            lblCenaPoDanu = new Label();
            txtTipVozila = new TextBox();
            txtCenaPoDanu = new TextBox();
            btnUbaci = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblTipVoz
            // 
            lblTipVoz.Anchor = AnchorStyles.None;
            lblTipVoz.AutoSize = true;
            lblTipVoz.BackColor = SystemColors.ButtonFace;
            lblTipVoz.Location = new Point(32, 100);
            lblTipVoz.Name = "lblTipVoz";
            lblTipVoz.Size = new Size(76, 20);
            lblTipVoz.TabIndex = 1;
            lblTipVoz.Text = "Tip vozila:";
            // 
            // lblCenaPoDanu
            // 
            lblCenaPoDanu.Anchor = AnchorStyles.None;
            lblCenaPoDanu.AutoSize = true;
            lblCenaPoDanu.BackColor = SystemColors.ButtonFace;
            lblCenaPoDanu.Location = new Point(32, 167);
            lblCenaPoDanu.Name = "lblCenaPoDanu";
            lblCenaPoDanu.Size = new Size(104, 20);
            lblCenaPoDanu.TabIndex = 2;
            lblCenaPoDanu.Text = "Cena po danu:";
            // 
            // txtTipVozila
            // 
            txtTipVozila.Anchor = AnchorStyles.None;
            txtTipVozila.Location = new Point(170, 93);
            txtTipVozila.Name = "txtTipVozila";
            txtTipVozila.Size = new Size(157, 27);
            txtTipVozila.TabIndex = 5;
            // 
            // txtCenaPoDanu
            // 
            txtCenaPoDanu.Anchor = AnchorStyles.None;
            txtCenaPoDanu.Location = new Point(170, 160);
            txtCenaPoDanu.Name = "txtCenaPoDanu";
            txtCenaPoDanu.Size = new Size(157, 27);
            txtCenaPoDanu.TabIndex = 6;
            // 
            // btnUbaci
            // 
            btnUbaci.Anchor = AnchorStyles.None;
            btnUbaci.BackColor = SystemColors.ControlDark;
            btnUbaci.Location = new Point(32, 215);
            btnUbaci.Name = "btnUbaci";
            btnUbaci.Size = new Size(337, 29);
            btnUbaci.TabIndex = 9;
            btnUbaci.Text = "Ubaci";
            btnUbaci.UseVisualStyleBackColor = false;
            btnUbaci.Click += btnUbaci_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(92, 0);
            label1.Name = "label1";
            label1.Size = new Size(221, 50);
            label1.TabIndex = 10;
            label1.Text = "Ubaci vozilo";
            // 
            // UCVozilo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(label1);
            Controls.Add(btnUbaci);
            Controls.Add(txtCenaPoDanu);
            Controls.Add(txtTipVozila);
            Controls.Add(lblCenaPoDanu);
            Controls.Add(lblTipVoz);
            Name = "UCVozilo";
            Size = new Size(413, 330);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTipVoz;
        private Label lblCenaPoDanu;
        private Button btnUbaci;
        private Label label1;
        internal TextBox txtTipVozila;
        internal TextBox txtCenaPoDanu;
    }
}
