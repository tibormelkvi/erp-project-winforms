namespace VectorCukraszda.Forms
{
    partial class KimutatasBelsoForm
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
            this.lblCim = new System.Windows.Forms.Label();
            this.dgvKimutatas = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKimutatas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.White;
            this.lblCim.Location = new System.Drawing.Point(20, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(551, 38);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "ÜGYFELENKÉNTI FORGALMI KIMUTATÁS";
            // 
            // dgvKimutatas
            // 
            this.dgvKimutatas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKimutatas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKimutatas.Location = new System.Drawing.Point(20, 70);
            this.dgvKimutatas.Name = "dgvKimutatas";
            this.dgvKimutatas.RowHeadersWidth = 51;
            this.dgvKimutatas.RowTemplate.Height = 24;
            this.dgvKimutatas.Size = new System.Drawing.Size(840, 540);
            this.dgvKimutatas.TabIndex = 1;
            // 
            // KimutatasBelsoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(40)))), ((int)(((byte)(43)))));
            this.ClientSize = new System.Drawing.Size(880, 640);
            this.Controls.Add(this.dgvKimutatas);
            this.Controls.Add(this.lblCim);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "KimutatasBelsoForm";
            this.Text = "KimutatasBelsoForm";
            this.Load += new System.EventHandler(this.KimutatasBelsoForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKimutatas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.DataGridView dgvKimutatas;
    }
}