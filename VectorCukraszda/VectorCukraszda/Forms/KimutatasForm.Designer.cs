namespace VectorCukraszda.Forms
{
    partial class KimutatasForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvKimutatas = new System.Windows.Forms.DataGridView();
            this.btnBezaras = new System.Windows.Forms.Button();
            this.lblOsszforgalom = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKimutatas)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvKimutatas
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvKimutatas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvKimutatas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKimutatas.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvKimutatas.Location = new System.Drawing.Point(0, 0);
            this.dgvKimutatas.Name = "dgvKimutatas";
            this.dgvKimutatas.RowHeadersWidth = 51;
            this.dgvKimutatas.RowTemplate.Height = 24;
            this.dgvKimutatas.Size = new System.Drawing.Size(800, 150);
            this.dgvKimutatas.TabIndex = 0;
            // 
            // btnBezaras
            // 
            this.btnBezaras.Location = new System.Drawing.Point(0, 157);
            this.btnBezaras.Name = "btnBezaras";
            this.btnBezaras.Size = new System.Drawing.Size(75, 23);
            this.btnBezaras.TabIndex = 1;
            this.btnBezaras.Text = "Bezárás";
            this.btnBezaras.UseVisualStyleBackColor = true;
            this.btnBezaras.Click += new System.EventHandler(this.btnBezaras_Click);
            // 
            // lblOsszforgalom
            // 
            this.lblOsszforgalom.AutoSize = true;
            this.lblOsszforgalom.Location = new System.Drawing.Point(106, 163);
            this.lblOsszforgalom.Name = "lblOsszforgalom";
            this.lblOsszforgalom.Size = new System.Drawing.Size(0, 16);
            this.lblOsszforgalom.TabIndex = 2;
            // 
            // KimutatasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblOsszforgalom);
            this.Controls.Add(this.btnBezaras);
            this.Controls.Add(this.dgvKimutatas);
            this.Name = "KimutatasForm";
            this.Text = "KimutatasForm";
            this.Load += new System.EventHandler(this.KimutatasForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKimutatas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvKimutatas;
        private System.Windows.Forms.Button btnBezaras;
        private System.Windows.Forms.Label lblOsszforgalom;
    }
}