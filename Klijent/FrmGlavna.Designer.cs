namespace KorisnickiInterfejs
{
    partial class FrmGlavna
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            potvrdaToolStripMenuItem = new ToolStripMenuItem();
            licencaToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            potvrdaToolStripMenuItem1 = new ToolStripMenuItem();
            KreirajPotvrdaMenu = new ToolStripMenuItem();
            pretragaToolStripMenuItem1 = new ToolStripMenuItem();
            poslovniPartnerToolStripMenuItem = new ToolStripMenuItem();
            kreirToolStripMenuItem = new ToolStripMenuItem();
            pretragaPoslovnogPartneraToolStripMenuItem = new ToolStripMenuItem();
            voziloToolStripMenuItem = new ToolStripMenuItem();
            ubaciToolStripMenuItem = new ToolStripMenuItem();
            pnlGlavna = new Panel();
            contextMenuStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { potvrdaToolStripMenuItem, licencaToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(129, 52);
            // 
            // potvrdaToolStripMenuItem
            // 
            potvrdaToolStripMenuItem.Name = "potvrdaToolStripMenuItem";
            potvrdaToolStripMenuItem.Size = new Size(128, 24);
            potvrdaToolStripMenuItem.Text = "Potvrda";
            // 
            // licencaToolStripMenuItem
            // 
            licencaToolStripMenuItem.Name = "licencaToolStripMenuItem";
            licencaToolStripMenuItem.Size = new Size(128, 24);
            licencaToolStripMenuItem.Text = "Licenca";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { potvrdaToolStripMenuItem1, poslovniPartnerToolStripMenuItem, voziloToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1060, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // potvrdaToolStripMenuItem1
            // 
            potvrdaToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { KreirajPotvrdaMenu, pretragaToolStripMenuItem1 });
            potvrdaToolStripMenuItem1.Name = "potvrdaToolStripMenuItem1";
            potvrdaToolStripMenuItem1.Size = new Size(73, 24);
            potvrdaToolStripMenuItem1.Text = "Potvrda";
            // 
            // KreirajPotvrdaMenu
            // 
            KreirajPotvrdaMenu.Name = "KreirajPotvrdaMenu";
            KreirajPotvrdaMenu.Size = new Size(204, 26);
            KreirajPotvrdaMenu.Text = "Kreiraj potvrdu";
            KreirajPotvrdaMenu.Click += KreirajPotvrdaMenu_Click;
            // 
            // pretragaToolStripMenuItem1
            // 
            pretragaToolStripMenuItem1.Name = "pretragaToolStripMenuItem1";
            pretragaToolStripMenuItem1.Size = new Size(204, 26);
            pretragaToolStripMenuItem1.Text = "Pretraga potvrde";
            pretragaToolStripMenuItem1.Click += pretragaToolStripMenuItem1_Click;
            // 
            // poslovniPartnerToolStripMenuItem
            // 
            poslovniPartnerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { kreirToolStripMenuItem, pretragaPoslovnogPartneraToolStripMenuItem });
            poslovniPartnerToolStripMenuItem.Name = "poslovniPartnerToolStripMenuItem";
            poslovniPartnerToolStripMenuItem.Size = new Size(129, 24);
            poslovniPartnerToolStripMenuItem.Text = "Poslovni partner";
            // 
            // kreirToolStripMenuItem
            // 
            kreirToolStripMenuItem.Name = "kreirToolStripMenuItem";
            kreirToolStripMenuItem.Size = new Size(282, 26);
            kreirToolStripMenuItem.Text = "Kreiraj poslovnog partnera";
            kreirToolStripMenuItem.Click += kreirToolStripMenuItem_Click;
            // 
            // pretragaPoslovnogPartneraToolStripMenuItem
            // 
            pretragaPoslovnogPartneraToolStripMenuItem.Name = "pretragaPoslovnogPartneraToolStripMenuItem";
            pretragaPoslovnogPartneraToolStripMenuItem.Size = new Size(282, 26);
            pretragaPoslovnogPartneraToolStripMenuItem.Text = "Pretraga poslovnog partnera";
            pretragaPoslovnogPartneraToolStripMenuItem.Click += pretragaPoslovnogPartneraToolStripMenuItem_Click;
            // 
            // voziloToolStripMenuItem
            // 
            voziloToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ubaciToolStripMenuItem });
            voziloToolStripMenuItem.Name = "voziloToolStripMenuItem";
            voziloToolStripMenuItem.Size = new Size(64, 24);
            voziloToolStripMenuItem.Text = "Vozilo";
            // 
            // ubaciToolStripMenuItem
            // 
            ubaciToolStripMenuItem.Name = "ubaciToolStripMenuItem";
            ubaciToolStripMenuItem.Size = new Size(174, 26);
            ubaciToolStripMenuItem.Text = "Ubaci vozilo";
            ubaciToolStripMenuItem.Click += ubaciToolStripMenuItem_Click;
            // 
            // pnlGlavna
            // 
            pnlGlavna.Dock = DockStyle.Fill;
            pnlGlavna.Location = new Point(0, 28);
            pnlGlavna.Name = "pnlGlavna";
            pnlGlavna.Size = new Size(1060, 473);
            pnlGlavna.TabIndex = 2;
            // 
            // FrmGlavna
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 501);
            Controls.Add(pnlGlavna);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmGlavna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmMain";
            WindowState = FormWindowState.Maximized;
            contextMenuStrip1.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem potvrdaToolStripMenuItem;
        private ToolStripMenuItem licencaToolStripMenuItem;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem potvrdaToolStripMenuItem1;
        private ToolStripMenuItem poslovniPartnerToolStripMenuItem;
        private ToolStripMenuItem voziloToolStripMenuItem;
        private ToolStripMenuItem KreirajPotvrdaMenu;
        private ToolStripMenuItem pretragaToolStripMenuItem1;
        private ToolStripMenuItem ubaciToolStripMenuItem;
        private Panel pnlGlavna;
        private ToolStripMenuItem kreirToolStripMenuItem;
        private ToolStripMenuItem pretragaPoslovnogPartneraToolStripMenuItem;
    }
}