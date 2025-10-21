namespace KorisnickiInterfejs
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            bindingSource1 = new BindingSource(components);
            lblKorIme = new Label();
            lblLoz = new Label();
            txtKorIme = new TextBox();
            txtLoz = new TextBox();
            btnPrijava = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // lblKorIme
            // 
            lblKorIme.Anchor = AnchorStyles.None;
            lblKorIme.AutoSize = true;
            lblKorIme.Location = new Point(25, 101);
            lblKorIme.Name = "lblKorIme";
            lblKorIme.Size = new Size(109, 20);
            lblKorIme.TabIndex = 0;
            lblKorIme.Text = "Korisničko ime:";
            // 
            // lblLoz
            // 
            lblLoz.Anchor = AnchorStyles.None;
            lblLoz.AutoSize = true;
            lblLoz.Location = new Point(25, 162);
            lblLoz.Name = "lblLoz";
            lblLoz.Size = new Size(62, 20);
            lblLoz.TabIndex = 1;
            lblLoz.Text = "Lozinka:";
            // 
            // txtKorIme
            // 
            txtKorIme.Anchor = AnchorStyles.None;
            txtKorIme.Location = new Point(151, 94);
            txtKorIme.Name = "txtKorIme";
            txtKorIme.Size = new Size(178, 27);
            txtKorIme.TabIndex = 2;
            // 
            // txtLoz
            // 
            txtLoz.Anchor = AnchorStyles.None;
            txtLoz.Location = new Point(151, 155);
            txtLoz.Name = "txtLoz";
            txtLoz.PasswordChar = '*';
            txtLoz.Size = new Size(178, 27);
            txtLoz.TabIndex = 3;
            // 
            // btnPrijava
            // 
            btnPrijava.Anchor = AnchorStyles.None;
            btnPrijava.Location = new Point(151, 221);
            btnPrijava.Name = "btnPrijava";
            btnPrijava.Size = new Size(178, 29);
            btnPrijava.TabIndex = 4;
            btnPrijava.Text = "Prijava";
            btnPrijava.UseVisualStyleBackColor = true;
            btnPrijava.Click += btnPrijava_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 20);
            label1.Name = "label1";
            label1.Size = new Size(112, 28);
            label1.TabIndex = 5;
            label1.Text = "GSP prijava";
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(393, 343);
            Controls.Add(label1);
            Controls.Add(btnPrijava);
            Controls.Add(txtLoz);
            Controls.Add(txtKorIme);
            Controls.Add(lblLoz);
            Controls.Add(lblKorIme);
            Name = "FrmLogin";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Prijava";
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private BindingSource bindingSource1;
        private Label lblKorIme;
        private Label lblLoz;
        private TextBox txtKorIme;
        private TextBox txtLoz;
        private Button btnPrijava;
        private Label label1;

        public BindingSource BindingSource1 { get => bindingSource1; set => bindingSource1 = value; }
        public Label LblKorIme { get => lblKorIme; set => lblKorIme = value; }
        public Label LblLoz { get => lblLoz; set => lblLoz = value; }
        public TextBox TxtKorIme { get => txtKorIme; set => txtKorIme = value; }
        public TextBox TxtLoz { get => txtLoz; set => txtLoz = value; }
        public Button BtnPrijava { get => btnPrijava; set => btnPrijava = value; }
    }
}
