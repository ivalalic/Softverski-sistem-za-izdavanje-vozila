namespace Klijent.UserControls.Poslovni_partner
{
    partial class UCPoslovniPartner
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
            btnPretraziPP = new Button();
            groupBox = new GroupBox();
            btnObrisiPP = new Button();
            btnPromeni = new Button();
            dataGridView1 = new DataGridView();
            cmbVrsta = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(44, 31);
            label1.Name = "label1";
            label1.Size = new Size(232, 41);
            label1.TabIndex = 0;
            label1.Text = "Poslovni partner";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(44, 128);
            label2.Name = "label2";
            label2.Size = new Size(193, 20);
            label2.TabIndex = 1;
            label2.Text = "Pretraži poslovnog partnera";
            // 
            // btnPretraziPP
            // 
            btnPretraziPP.Anchor = AnchorStyles.None;
            btnPretraziPP.Location = new Point(305, 171);
            btnPretraziPP.Name = "btnPretraziPP";
            btnPretraziPP.Size = new Size(94, 29);
            btnPretraziPP.TabIndex = 3;
            btnPretraziPP.Text = "Pretrazi";
            btnPretraziPP.UseVisualStyleBackColor = true;
            btnPretraziPP.Click += btnPretraziPP_Click;
            // 
            // groupBox
            // 
            groupBox.Anchor = AnchorStyles.None;
            groupBox.Location = new Point(475, 31);
            groupBox.Name = "groupBox";
            groupBox.Size = new Size(309, 308);
            groupBox.TabIndex = 4;
            groupBox.TabStop = false;
            groupBox.Text = "Podaci";
            // 
            // btnObrisiPP
            // 
            btnObrisiPP.Anchor = AnchorStyles.None;
            btnObrisiPP.Location = new Point(475, 345);
            btnObrisiPP.Name = "btnObrisiPP";
            btnObrisiPP.Size = new Size(94, 29);
            btnObrisiPP.TabIndex = 5;
            btnObrisiPP.Text = "Obrisi";
            btnObrisiPP.UseVisualStyleBackColor = true;
            btnObrisiPP.Click += btnObrisiPP_Click;
            // 
            // btnPromeni
            // 
            btnPromeni.Anchor = AnchorStyles.None;
            btnPromeni.Location = new Point(690, 345);
            btnPromeni.Name = "btnPromeni";
            btnPromeni.Size = new Size(94, 29);
            btnPromeni.TabIndex = 6;
            btnPromeni.Text = "Promeni";
            btnPromeni.UseVisualStyleBackColor = true;
            btnPromeni.Click += btnPromeni_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(44, 226);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(355, 323);
            dataGridView1.TabIndex = 7;
            // 
            // cmbVrsta
            // 
            cmbVrsta.Anchor = AnchorStyles.None;
            cmbVrsta.FormattingEnabled = true;
            cmbVrsta.Location = new Point(248, 120);
            cmbVrsta.Name = "cmbVrsta";
            cmbVrsta.Size = new Size(151, 28);
            cmbVrsta.TabIndex = 8;
            // 
            // UCPoslovniPartner
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cmbVrsta);
            Controls.Add(dataGridView1);
            Controls.Add(btnPromeni);
            Controls.Add(btnObrisiPP);
            Controls.Add(groupBox);
            Controls.Add(btnPretraziPP);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UCPoslovniPartner";
            Size = new Size(813, 601);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnPretraziPP;
        private Button btnObrisiPP;
        private Button btnPromeni;
        internal DataGridView dataGridView1;
        internal ComboBox cmbVrsta;
        internal GroupBox groupBox;
    }
}
