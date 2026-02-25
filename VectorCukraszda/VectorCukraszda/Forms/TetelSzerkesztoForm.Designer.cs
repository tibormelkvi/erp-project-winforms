namespace VectorCukraszda.Forms
{
    partial class TetelSzerkesztoForm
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
            this.cmbPartner = new System.Windows.Forms.ComboBox();
            this.cmbTermek = new System.Windows.Forms.ComboBox();
            this.txtEgysegAr = new System.Windows.Forms.TextBox();
            this.numMennyiseg = new System.Windows.Forms.NumericUpDown();
            this.txtEngedmeny = new System.Windows.Forms.TextBox();
            this.lblNettoErtek = new System.Windows.Forms.Label();
            this.lblBruttoErtek = new System.Windows.Forms.Label();
            this.btnMentes = new System.Windows.Forms.Button();
            this.lblFejlec = new System.Windows.Forms.Label();
            this.txtMegjegyzes = new System.Windows.Forms.TextBox();
            this.pnlCim = new System.Windows.Forms.Panel();
            this.lblClose = new System.Windows.Forms.Label();
            this.pnlValasztok = new System.Windows.Forms.Panel();
            this.lblPartnerCim = new System.Windows.Forms.Label();
            this.lblEgysegar = new System.Windows.Forms.Label();
            this.pnlBevitel = new System.Windows.Forms.Panel();
            this.lblMegjegyzes = new System.Windows.Forms.Label();
            this.lblEngedmeny = new System.Windows.Forms.Label();
            this.lblMennyiseg = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblBrutto = new System.Windows.Forms.Label();
            this.lblNetto = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numMennyiseg)).BeginInit();
            this.pnlCim.SuspendLayout();
            this.pnlValasztok.SuspendLayout();
            this.pnlBevitel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbPartner
            // 
            this.cmbPartner.FormattingEnabled = true;
            this.cmbPartner.Location = new System.Drawing.Point(20, 15);
            this.cmbPartner.Margin = new System.Windows.Forms.Padding(4);
            this.cmbPartner.Name = "cmbPartner";
            this.cmbPartner.Size = new System.Drawing.Size(270, 31);
            this.cmbPartner.TabIndex = 0;
            this.cmbPartner.Text = "Partnerválasztó";
            this.cmbPartner.SelectedIndexChanged += new System.EventHandler(this.cmbPartner_SelectedIndexChanged);
            // 
            // cmbTermek
            // 
            this.cmbTermek.FormattingEnabled = true;
            this.cmbTermek.Location = new System.Drawing.Point(20, 105);
            this.cmbTermek.Margin = new System.Windows.Forms.Padding(4);
            this.cmbTermek.Name = "cmbTermek";
            this.cmbTermek.Size = new System.Drawing.Size(270, 31);
            this.cmbTermek.TabIndex = 1;
            this.cmbTermek.Text = "Termékválasztó";
            this.cmbTermek.SelectedIndexChanged += new System.EventHandler(this.cmbTermek_SelectedIndexChanged);
            // 
            // txtEgysegAr
            // 
            this.txtEgysegAr.Location = new System.Drawing.Point(166, 165);
            this.txtEgysegAr.Margin = new System.Windows.Forms.Padding(4);
            this.txtEgysegAr.Name = "txtEgysegAr";
            this.txtEgysegAr.Size = new System.Drawing.Size(124, 30);
            this.txtEgysegAr.TabIndex = 2;
            // 
            // numMennyiseg
            // 
            this.numMennyiseg.Location = new System.Drawing.Point(166, 15);
            this.numMennyiseg.Margin = new System.Windows.Forms.Padding(4);
            this.numMennyiseg.Name = "numMennyiseg";
            this.numMennyiseg.Size = new System.Drawing.Size(124, 30);
            this.numMennyiseg.TabIndex = 3;
            this.numMennyiseg.ValueChanged += new System.EventHandler(this.numMennyiseg_ValueChanged);
            // 
            // txtEngedmeny
            // 
            this.txtEngedmeny.Location = new System.Drawing.Point(166, 62);
            this.txtEngedmeny.Margin = new System.Windows.Forms.Padding(4);
            this.txtEngedmeny.Name = "txtEngedmeny";
            this.txtEngedmeny.Size = new System.Drawing.Size(124, 30);
            this.txtEngedmeny.TabIndex = 4;
            this.txtEngedmeny.Text = "0";
            this.txtEngedmeny.TextChanged += new System.EventHandler(this.txtEngedmeny_TextChanged);
            // 
            // lblNettoErtek
            // 
            this.lblNettoErtek.AutoSize = true;
            this.lblNettoErtek.Location = new System.Drawing.Point(162, 27);
            this.lblNettoErtek.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNettoErtek.Name = "lblNettoErtek";
            this.lblNettoErtek.Size = new System.Drawing.Size(41, 23);
            this.lblNettoErtek.TabIndex = 5;
            this.lblNettoErtek.Text = "0 Ft";
            // 
            // lblBruttoErtek
            // 
            this.lblBruttoErtek.AutoSize = true;
            this.lblBruttoErtek.Location = new System.Drawing.Point(162, 73);
            this.lblBruttoErtek.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBruttoErtek.Name = "lblBruttoErtek";
            this.lblBruttoErtek.Size = new System.Drawing.Size(41, 23);
            this.lblBruttoErtek.TabIndex = 6;
            this.lblBruttoErtek.Text = "0 Ft";
            // 
            // btnMentes
            // 
            this.btnMentes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMentes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(224)))), ((int)(((byte)(165)))));
            this.btnMentes.Location = new System.Drawing.Point(110, 590);
            this.btnMentes.Margin = new System.Windows.Forms.Padding(4);
            this.btnMentes.Name = "btnMentes";
            this.btnMentes.Size = new System.Drawing.Size(116, 33);
            this.btnMentes.TabIndex = 7;
            this.btnMentes.Text = "Mentés";
            this.btnMentes.UseVisualStyleBackColor = true;
            this.btnMentes.Click += new System.EventHandler(this.btnMentes_Click);
            // 
            // lblFejlec
            // 
            this.lblFejlec.AutoSize = true;
            this.lblFejlec.Location = new System.Drawing.Point(102, 9);
            this.lblFejlec.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFejlec.Name = "lblFejlec";
            this.lblFejlec.Size = new System.Drawing.Size(124, 23);
            this.lblFejlec.TabIndex = 8;
            this.lblFejlec.Text = "TÉTEL ADATAI";
            // 
            // txtMegjegyzes
            // 
            this.txtMegjegyzes.Location = new System.Drawing.Point(166, 111);
            this.txtMegjegyzes.Margin = new System.Windows.Forms.Padding(4);
            this.txtMegjegyzes.Multiline = true;
            this.txtMegjegyzes.Name = "txtMegjegyzes";
            this.txtMegjegyzes.Size = new System.Drawing.Size(124, 42);
            this.txtMegjegyzes.TabIndex = 9;
            // 
            // pnlCim
            // 
            this.pnlCim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(40)))), ((int)(((byte)(43)))));
            this.pnlCim.Controls.Add(this.lblClose);
            this.pnlCim.Controls.Add(this.lblFejlec);
            this.pnlCim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCim.Location = new System.Drawing.Point(0, 0);
            this.pnlCim.Name = "pnlCim";
            this.pnlCim.Size = new System.Drawing.Size(333, 40);
            this.pnlCim.TabIndex = 10;
            this.pnlCim.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Mozgatas_MouseDown);
            // 
            // lblClose
            // 
            this.lblClose.AutoSize = true;
            this.lblClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblClose.Location = new System.Drawing.Point(306, 4);
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(25, 28);
            this.lblClose.TabIndex = 14;
            this.lblClose.Text = "X";
            this.lblClose.Click += new System.EventHandler(this.lblClose_Click);
            this.lblClose.MouseEnter += new System.EventHandler(this.lblClose_MouseEnter);
            this.lblClose.MouseLeave += new System.EventHandler(this.lblClose_MouseLeave);
            // 
            // pnlValasztok
            // 
            this.pnlValasztok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(40)))), ((int)(((byte)(43)))));
            this.pnlValasztok.Controls.Add(this.lblPartnerCim);
            this.pnlValasztok.Controls.Add(this.lblEgysegar);
            this.pnlValasztok.Controls.Add(this.cmbPartner);
            this.pnlValasztok.Controls.Add(this.cmbTermek);
            this.pnlValasztok.Controls.Add(this.txtEgysegAr);
            this.pnlValasztok.Location = new System.Drawing.Point(12, 58);
            this.pnlValasztok.Name = "pnlValasztok";
            this.pnlValasztok.Size = new System.Drawing.Size(307, 217);
            this.pnlValasztok.TabIndex = 11;
            this.pnlValasztok.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlValasztok_Paint);
            // 
            // lblPartnerCim
            // 
            this.lblPartnerCim.AutoSize = true;
            this.lblPartnerCim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblPartnerCim.ForeColor = System.Drawing.Color.DimGray;
            this.lblPartnerCim.Location = new System.Drawing.Point(16, 61);
            this.lblPartnerCim.Name = "lblPartnerCim";
            this.lblPartnerCim.Size = new System.Drawing.Size(168, 20);
            this.lblPartnerCim.TabIndex = 4;
            this.lblPartnerCim.Text = "Partner cémének helye";
            // 
            // lblEgysegar
            // 
            this.lblEgysegar.AutoSize = true;
            this.lblEgysegar.BackColor = System.Drawing.Color.Transparent;
            this.lblEgysegar.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblEgysegar.Location = new System.Drawing.Point(16, 165);
            this.lblEgysegar.Name = "lblEgysegar";
            this.lblEgysegar.Size = new System.Drawing.Size(120, 23);
            this.lblEgysegar.TabIndex = 3;
            this.lblEgysegar.Text = "Egységár (Ft):";
            // 
            // pnlBevitel
            // 
            this.pnlBevitel.BackColor = System.Drawing.Color.DimGray;
            this.pnlBevitel.Controls.Add(this.lblMegjegyzes);
            this.pnlBevitel.Controls.Add(this.lblEngedmeny);
            this.pnlBevitel.Controls.Add(this.lblMennyiseg);
            this.pnlBevitel.Controls.Add(this.numMennyiseg);
            this.pnlBevitel.Controls.Add(this.txtEngedmeny);
            this.pnlBevitel.Controls.Add(this.txtMegjegyzes);
            this.pnlBevitel.Location = new System.Drawing.Point(12, 281);
            this.pnlBevitel.Name = "pnlBevitel";
            this.pnlBevitel.Size = new System.Drawing.Size(307, 166);
            this.pnlBevitel.TabIndex = 12;
            // 
            // lblMegjegyzes
            // 
            this.lblMegjegyzes.AutoSize = true;
            this.lblMegjegyzes.BackColor = System.Drawing.Color.Transparent;
            this.lblMegjegyzes.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblMegjegyzes.ForeColor = System.Drawing.Color.Black;
            this.lblMegjegyzes.Location = new System.Drawing.Point(16, 111);
            this.lblMegjegyzes.Name = "lblMegjegyzes";
            this.lblMegjegyzes.Size = new System.Drawing.Size(109, 23);
            this.lblMegjegyzes.TabIndex = 15;
            this.lblMegjegyzes.Text = "Megjegyzés:";
            // 
            // lblEngedmeny
            // 
            this.lblEngedmeny.AutoSize = true;
            this.lblEngedmeny.BackColor = System.Drawing.Color.Transparent;
            this.lblEngedmeny.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblEngedmeny.ForeColor = System.Drawing.Color.Black;
            this.lblEngedmeny.Location = new System.Drawing.Point(16, 62);
            this.lblEngedmeny.Name = "lblEngedmeny";
            this.lblEngedmeny.Size = new System.Drawing.Size(141, 23);
            this.lblEngedmeny.TabIndex = 14;
            this.lblEngedmeny.Text = "Engedmény (%):";
            // 
            // lblMennyiseg
            // 
            this.lblMennyiseg.AutoSize = true;
            this.lblMennyiseg.BackColor = System.Drawing.Color.Transparent;
            this.lblMennyiseg.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblMennyiseg.ForeColor = System.Drawing.Color.Black;
            this.lblMennyiseg.Location = new System.Drawing.Point(16, 17);
            this.lblMennyiseg.Name = "lblMennyiseg";
            this.lblMennyiseg.Size = new System.Drawing.Size(140, 23);
            this.lblMennyiseg.TabIndex = 13;
            this.lblMennyiseg.Text = "Mennyiség (db):";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.panel1.Controls.Add(this.lblBrutto);
            this.panel1.Controls.Add(this.lblNetto);
            this.panel1.Controls.Add(this.lblNettoErtek);
            this.panel1.Controls.Add(this.lblBruttoErtek);
            this.panel1.Location = new System.Drawing.Point(12, 453);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(307, 120);
            this.panel1.TabIndex = 13;
            // 
            // lblBrutto
            // 
            this.lblBrutto.AutoSize = true;
            this.lblBrutto.BackColor = System.Drawing.Color.Transparent;
            this.lblBrutto.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblBrutto.Location = new System.Drawing.Point(16, 68);
            this.lblBrutto.Name = "lblBrutto";
            this.lblBrutto.Size = new System.Drawing.Size(115, 23);
            this.lblBrutto.TabIndex = 14;
            this.lblBrutto.Text = "Bruttó érték:";
            // 
            // lblNetto
            // 
            this.lblNetto.AutoSize = true;
            this.lblNetto.BackColor = System.Drawing.Color.Transparent;
            this.lblNetto.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblNetto.Location = new System.Drawing.Point(16, 27);
            this.lblNetto.Name = "lblNetto";
            this.lblNetto.Size = new System.Drawing.Size(109, 23);
            this.lblNetto.TabIndex = 3;
            this.lblNetto.Text = "Nettó érték:";
            // 
            // TetelSzerkesztoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(333, 639);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlBevitel);
            this.Controls.Add(this.pnlValasztok);
            this.Controls.Add(this.pnlCim);
            this.Controls.Add(this.btnMentes);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "TetelSzerkesztoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "TetelSzerkesztoForm";
            this.Load += new System.EventHandler(this.TetelSzerkesztoForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numMennyiseg)).EndInit();
            this.pnlCim.ResumeLayout(false);
            this.pnlCim.PerformLayout();
            this.pnlValasztok.ResumeLayout(false);
            this.pnlValasztok.PerformLayout();
            this.pnlBevitel.ResumeLayout(false);
            this.pnlBevitel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbPartner;
        private System.Windows.Forms.ComboBox cmbTermek;
        private System.Windows.Forms.TextBox txtEgysegAr;
        private System.Windows.Forms.NumericUpDown numMennyiseg;
        private System.Windows.Forms.TextBox txtEngedmeny;
        private System.Windows.Forms.Label lblNettoErtek;
        private System.Windows.Forms.Label lblBruttoErtek;
        private System.Windows.Forms.Button btnMentes;
        private System.Windows.Forms.Label lblFejlec;
        private System.Windows.Forms.TextBox txtMegjegyzes;
        private System.Windows.Forms.Panel pnlCim;
        private System.Windows.Forms.Panel pnlValasztok;
        private System.Windows.Forms.Label lblEgysegar;
        private System.Windows.Forms.Panel pnlBevitel;
        private System.Windows.Forms.Label lblEngedmeny;
        private System.Windows.Forms.Label lblMennyiseg;
        private System.Windows.Forms.Label lblMegjegyzes;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblNetto;
        private System.Windows.Forms.Label lblBrutto;
        private System.Windows.Forms.Label lblClose;
        private System.Windows.Forms.Label lblPartnerCim;
    }
}