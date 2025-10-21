namespace Klijent.UserControls.Poslovni_partner
{
    partial class UCKreirajPoslovniPartner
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
            label5 = new Label();
            btnZapamtiPP = new Button();
            txtTelefonPP = new TextBox();
            label1 = new Label();
            cmbVrstaPP = new ComboBox();
            groupBox = new GroupBox();
            btnKreirajPP = new Button();
            SuspendLayout();
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(13, 7);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(368, 41);
            label5.TabIndex = 27;
            label5.Text = "Kreiraj poslovnog partnera";
            // 
            // btnZapamtiPP
            // 
            btnZapamtiPP.Anchor = AnchorStyles.None;
            btnZapamtiPP.Location = new Point(35, 539);
            btnZapamtiPP.Margin = new Padding(2);
            btnZapamtiPP.Name = "btnZapamtiPP";
            btnZapamtiPP.Size = new Size(313, 36);
            btnZapamtiPP.TabIndex = 26;
            btnZapamtiPP.Text = "Zapamti";
            btnZapamtiPP.UseVisualStyleBackColor = true;
            btnZapamtiPP.Click += btnZapamtiPP_Click_1;
            // 
            // txtTelefonPP
            // 
            txtTelefonPP.Anchor = AnchorStyles.None;
            txtTelefonPP.Enabled = false;
            txtTelefonPP.Location = new Point(126, 122);
            txtTelefonPP.Margin = new Padding(2);
            txtTelefonPP.Name = "txtTelefonPP";
            txtTelefonPP.Size = new Size(202, 27);
            txtTelefonPP.TabIndex = 19;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(35, 129);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 17;
            label1.Text = "Telefon:";
            // 
            // cmbVrstaPP
            // 
            cmbVrstaPP.Anchor = AnchorStyles.None;
            cmbVrstaPP.Enabled = false;
            cmbVrstaPP.FormattingEnabled = true;
            cmbVrstaPP.Location = new Point(46, 171);
            cmbVrstaPP.Name = "cmbVrstaPP";
            cmbVrstaPP.Size = new Size(293, 28);
            cmbVrstaPP.TabIndex = 28;
            // 
            // groupBox
            // 
            groupBox.Anchor = AnchorStyles.None;
            groupBox.Location = new Point(36, 205);
            groupBox.Name = "groupBox";
            groupBox.Size = new Size(312, 329);
            groupBox.TabIndex = 29;
            groupBox.TabStop = false;
            groupBox.Text = "Podaci";
            // 
            // btnKreirajPP
            // 
            btnKreirajPP.Anchor = AnchorStyles.None;
            btnKreirajPP.BackColor = SystemColors.ControlDark;
            btnKreirajPP.Location = new Point(35, 71);
            btnKreirajPP.Name = "btnKreirajPP";
            btnKreirajPP.Size = new Size(293, 29);
            btnKreirajPP.TabIndex = 30;
            btnKreirajPP.Text = "Kreiraj";
            btnKreirajPP.UseVisualStyleBackColor = false;
            btnKreirajPP.Click += btnKreirajPP_Click;
            // 
            // UCKreirajPoslovniPartner
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnKreirajPP);
            Controls.Add(groupBox);
            Controls.Add(cmbVrstaPP);
            Controls.Add(label5);
            Controls.Add(btnZapamtiPP);
            Controls.Add(txtTelefonPP);
            Controls.Add(label1);
            Name = "UCKreirajPoslovniPartner";
            Size = new Size(395, 592);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Button btnZapamtiPP;
        private Label label1;
        internal TextBox txtTelefonPP;
        internal ComboBox cmbVrstaPP;
        internal GroupBox groupBox;
        private Button btnKreirajPP;
    }
}
