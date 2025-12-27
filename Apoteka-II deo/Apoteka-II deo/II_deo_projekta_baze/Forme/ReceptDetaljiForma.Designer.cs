namespace II_deo_projekta_baze.Forme
{
    partial class ReceptDetaljiForma
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblSerijskiBroj = new System.Windows.Forms.Label();
            this.txtSerijskiBroj = new System.Windows.Forms.TextBox();
            this.lblDatum = new System.Windows.Forms.Label();
            this.dtpDatum = new System.Windows.Forms.DateTimePicker();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.lblSifraLekara = new System.Windows.Forms.Label();
            this.txtSifraLekara = new System.Windows.Forms.TextBox();
            this.lblProdajnaJedinica = new System.Windows.Forms.Label();
            this.cmbProdajnaJedinica = new System.Windows.Forms.ComboBox();
            this.btnSacuvaj = new System.Windows.Forms.Button();
            this.btnOtkazi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblSerijskiBroj
            // 
            this.lblSerijskiBroj.AutoSize = true;
            this.lblSerijskiBroj.Location = new System.Drawing.Point(40, 37);
            this.lblSerijskiBroj.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSerijskiBroj.Name = "lblSerijskiBroj";
            this.lblSerijskiBroj.Size = new System.Drawing.Size(80, 16);
            this.lblSerijskiBroj.TabIndex = 0;
            this.lblSerijskiBroj.Text = "Serijski broj:";
            // 
            // txtSerijskiBroj
            // 
            this.txtSerijskiBroj.Location = new System.Drawing.Point(200, 33);
            this.txtSerijskiBroj.Margin = new System.Windows.Forms.Padding(4);
            this.txtSerijskiBroj.Name = "txtSerijskiBroj";
            this.txtSerijskiBroj.Size = new System.Drawing.Size(265, 22);
            this.txtSerijskiBroj.TabIndex = 1;
            // 
            // lblDatum
            // 
            this.lblDatum.AutoSize = true;
            this.lblDatum.Location = new System.Drawing.Point(40, 86);
            this.lblDatum.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDatum.Name = "lblDatum";
            this.lblDatum.Size = new System.Drawing.Size(49, 16);
            this.lblDatum.TabIndex = 2;
            this.lblDatum.Text = "Datum:";
            // 
            // dtpDatum
            // 
            this.dtpDatum.Location = new System.Drawing.Point(200, 82);
            this.dtpDatum.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDatum.Name = "dtpDatum";
            this.dtpDatum.Size = new System.Drawing.Size(265, 22);
            this.dtpDatum.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(40, 135);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 16);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status:";
            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(200, 132);
            this.txtStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.Size = new System.Drawing.Size(265, 22);
            this.txtStatus.TabIndex = 5;
            // 
            // lblSifraLekara
            // 
            this.lblSifraLekara.AutoSize = true;
            this.lblSifraLekara.Location = new System.Drawing.Point(40, 185);
            this.lblSifraLekara.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSifraLekara.Name = "lblSifraLekara";
            this.lblSifraLekara.Size = new System.Drawing.Size(78, 16);
            this.lblSifraLekara.TabIndex = 6;
            this.lblSifraLekara.Text = "Šifra lekara:";
            // 
            // txtSifraLekara
            // 
            this.txtSifraLekara.Location = new System.Drawing.Point(200, 181);
            this.txtSifraLekara.Margin = new System.Windows.Forms.Padding(4);
            this.txtSifraLekara.Name = "txtSifraLekara";
            this.txtSifraLekara.Size = new System.Drawing.Size(265, 22);
            this.txtSifraLekara.TabIndex = 7;
            // 
            // lblProdajnaJedinica
            // 
            this.lblProdajnaJedinica.AutoSize = true;
            this.lblProdajnaJedinica.Location = new System.Drawing.Point(40, 224);
            this.lblProdajnaJedinica.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProdajnaJedinica.Name = "lblProdajnaJedinica";
            this.lblProdajnaJedinica.Size = new System.Drawing.Size(115, 16);
            this.lblProdajnaJedinica.TabIndex = 10;
            this.lblProdajnaJedinica.Text = "Prodajna jedinica:";
            // 
            // cmbProdajnaJedinica
            // 
            this.cmbProdajnaJedinica.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProdajnaJedinica.FormattingEnabled = true;
            this.cmbProdajnaJedinica.Location = new System.Drawing.Point(200, 220);
            this.cmbProdajnaJedinica.Margin = new System.Windows.Forms.Padding(4);
            this.cmbProdajnaJedinica.Name = "cmbProdajnaJedinica";
            this.cmbProdajnaJedinica.Size = new System.Drawing.Size(265, 24);
            this.cmbProdajnaJedinica.TabIndex = 11;
            // 
            // btnSacuvaj
            // 
            this.btnSacuvaj.Location = new System.Drawing.Point(200, 273);
            this.btnSacuvaj.Margin = new System.Windows.Forms.Padding(4);
            this.btnSacuvaj.Name = "btnSacuvaj";
            this.btnSacuvaj.Size = new System.Drawing.Size(100, 28);
            this.btnSacuvaj.TabIndex = 12;
            this.btnSacuvaj.Text = "Sačuvaj";
            this.btnSacuvaj.UseVisualStyleBackColor = true;
            this.btnSacuvaj.Click += new System.EventHandler(this.btnSacuvaj_Click);
            // 
            // btnOtkazi
            // 
            this.btnOtkazi.Location = new System.Drawing.Point(320, 273);
            this.btnOtkazi.Margin = new System.Windows.Forms.Padding(4);
            this.btnOtkazi.Name = "btnOtkazi";
            this.btnOtkazi.Size = new System.Drawing.Size(100, 28);
            this.btnOtkazi.TabIndex = 13;
            this.btnOtkazi.Text = "Otkaži";
            this.btnOtkazi.UseVisualStyleBackColor = true;
            this.btnOtkazi.Click += new System.EventHandler(this.btnOtkazi_Click);
            // 
            // ReceptDetaljiForma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(512, 395);
            this.Controls.Add(this.btnOtkazi);
            this.Controls.Add(this.btnSacuvaj);
            this.Controls.Add(this.cmbProdajnaJedinica);
            this.Controls.Add(this.lblProdajnaJedinica);
            this.Controls.Add(this.txtSifraLekara);
            this.Controls.Add(this.lblSifraLekara);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.dtpDatum);
            this.Controls.Add(this.lblDatum);
            this.Controls.Add(this.txtSerijskiBroj);
            this.Controls.Add(this.lblSerijskiBroj);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReceptDetaljiForma";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Recept - detalji";
            this.Load += new System.EventHandler(this.ReceptDetaljiForma_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSerijskiBroj;
        private System.Windows.Forms.TextBox txtSerijskiBroj;
        private System.Windows.Forms.Label lblDatum;
        private System.Windows.Forms.DateTimePicker dtpDatum;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Label lblSifraLekara;
        private System.Windows.Forms.TextBox txtSifraLekara;
        private System.Windows.Forms.Label lblProdajnaJedinica;
        private System.Windows.Forms.ComboBox cmbProdajnaJedinica;
        private System.Windows.Forms.Button btnSacuvaj;
        private System.Windows.Forms.Button btnOtkazi;
    }
}