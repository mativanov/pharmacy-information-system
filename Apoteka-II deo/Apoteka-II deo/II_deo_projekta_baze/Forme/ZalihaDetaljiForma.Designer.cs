namespace II_deo_projekta_baze.Forme
{
    partial class ZalihaDetaljiForma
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
            this.lblLek = new System.Windows.Forms.Label();
            this.cmbLek = new System.Windows.Forms.ComboBox();
            this.lblProdajnaJedinica = new System.Windows.Forms.Label();
            this.cmbProdajnaJedinica = new System.Windows.Forms.ComboBox();
            this.lblKolicina = new System.Windows.Forms.Label();
            this.numKolicina = new System.Windows.Forms.NumericUpDown();
            this.lblDatumIsporuke = new System.Windows.Forms.Label();
            this.dtpDatumIsporuke = new System.Windows.Forms.DateTimePicker();
            this.lblMagacioner = new System.Windows.Forms.Label();
            this.cmbMagacioner = new System.Windows.Forms.ComboBox();
            this.btnSacuvaj = new System.Windows.Forms.Button();
            this.btnOtkazi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numKolicina)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLek
            // 
            this.lblLek.AutoSize = true;
            this.lblLek.Location = new System.Drawing.Point(40, 37);
            this.lblLek.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLek.Name = "lblLek";
            this.lblLek.Size = new System.Drawing.Size(32, 16);
            this.lblLek.TabIndex = 0;
            this.lblLek.Text = "Lek:";
            // 
            // cmbLek
            // 
            this.cmbLek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLek.FormattingEnabled = true;
            this.cmbLek.Location = new System.Drawing.Point(200, 33);
            this.cmbLek.Margin = new System.Windows.Forms.Padding(4);
            this.cmbLek.Name = "cmbLek";
            this.cmbLek.Size = new System.Drawing.Size(332, 24);
            this.cmbLek.TabIndex = 1;
            // 
            // lblProdajnaJedinica
            // 
            this.lblProdajnaJedinica.AutoSize = true;
            this.lblProdajnaJedinica.Location = new System.Drawing.Point(40, 86);
            this.lblProdajnaJedinica.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProdajnaJedinica.Name = "lblProdajnaJedinica";
            this.lblProdajnaJedinica.Size = new System.Drawing.Size(115, 16);
            this.lblProdajnaJedinica.TabIndex = 2;
            this.lblProdajnaJedinica.Text = "Prodajna jedinica:";
            // 
            // cmbProdajnaJedinica
            // 
            this.cmbProdajnaJedinica.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProdajnaJedinica.FormattingEnabled = true;
            this.cmbProdajnaJedinica.Location = new System.Drawing.Point(200, 82);
            this.cmbProdajnaJedinica.Margin = new System.Windows.Forms.Padding(4);
            this.cmbProdajnaJedinica.Name = "cmbProdajnaJedinica";
            this.cmbProdajnaJedinica.Size = new System.Drawing.Size(332, 24);
            this.cmbProdajnaJedinica.TabIndex = 3;
            // 
            // lblKolicina
            // 
            this.lblKolicina.AutoSize = true;
            this.lblKolicina.Location = new System.Drawing.Point(40, 135);
            this.lblKolicina.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKolicina.Name = "lblKolicina";
            this.lblKolicina.Size = new System.Drawing.Size(57, 16);
            this.lblKolicina.TabIndex = 4;
            this.lblKolicina.Text = "Količina:";
            // 
            // numKolicina
            // 
            this.numKolicina.Location = new System.Drawing.Point(200, 132);
            this.numKolicina.Margin = new System.Windows.Forms.Padding(4);
            this.numKolicina.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numKolicina.Name = "numKolicina";
            this.numKolicina.Size = new System.Drawing.Size(333, 22);
            this.numKolicina.TabIndex = 5;
            // 
            // lblDatumIsporuke
            // 
            this.lblDatumIsporuke.AutoSize = true;
            this.lblDatumIsporuke.Location = new System.Drawing.Point(40, 185);
            this.lblDatumIsporuke.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDatumIsporuke.Name = "lblDatumIsporuke";
            this.lblDatumIsporuke.Size = new System.Drawing.Size(104, 16);
            this.lblDatumIsporuke.TabIndex = 6;
            this.lblDatumIsporuke.Text = "Datum isporuke:";
            // 
            // dtpDatumIsporuke
            // 
            this.dtpDatumIsporuke.Location = new System.Drawing.Point(200, 181);
            this.dtpDatumIsporuke.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDatumIsporuke.Name = "dtpDatumIsporuke";
            this.dtpDatumIsporuke.Size = new System.Drawing.Size(332, 22);
            this.dtpDatumIsporuke.TabIndex = 7;
            // 
            // lblMagacioner
            // 
            this.lblMagacioner.AutoSize = true;
            this.lblMagacioner.Location = new System.Drawing.Point(40, 234);
            this.lblMagacioner.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMagacioner.Name = "lblMagacioner";
            this.lblMagacioner.Size = new System.Drawing.Size(82, 16);
            this.lblMagacioner.TabIndex = 8;
            this.lblMagacioner.Text = "Magacioner:";
            // 
            // cmbMagacioner
            // 
            this.cmbMagacioner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMagacioner.FormattingEnabled = true;
            this.cmbMagacioner.Location = new System.Drawing.Point(200, 230);
            this.cmbMagacioner.Margin = new System.Windows.Forms.Padding(4);
            this.cmbMagacioner.Name = "cmbMagacioner";
            this.cmbMagacioner.Size = new System.Drawing.Size(332, 24);
            this.cmbMagacioner.TabIndex = 9;
            // 
            // btnSacuvaj
            // 
            this.btnSacuvaj.Location = new System.Drawing.Point(267, 283);
            this.btnSacuvaj.Margin = new System.Windows.Forms.Padding(4);
            this.btnSacuvaj.Name = "btnSacuvaj";
            this.btnSacuvaj.Size = new System.Drawing.Size(100, 28);
            this.btnSacuvaj.TabIndex = 10;
            this.btnSacuvaj.Text = "Sačuvaj";
            this.btnSacuvaj.UseVisualStyleBackColor = true;
            this.btnSacuvaj.Click += new System.EventHandler(this.btnSacuvaj_Click);
            // 
            // btnOtkazi
            // 
            this.btnOtkazi.Location = new System.Drawing.Point(387, 283);
            this.btnOtkazi.Margin = new System.Windows.Forms.Padding(4);
            this.btnOtkazi.Name = "btnOtkazi";
            this.btnOtkazi.Size = new System.Drawing.Size(100, 28);
            this.btnOtkazi.TabIndex = 11;
            this.btnOtkazi.Text = "Otkaži";
            this.btnOtkazi.UseVisualStyleBackColor = true;
            this.btnOtkazi.Click += new System.EventHandler(this.btnOtkazi_Click);
            // 
            // ZalihaDetaljiForma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 346);
            this.Controls.Add(this.btnOtkazi);
            this.Controls.Add(this.btnSacuvaj);
            this.Controls.Add(this.cmbMagacioner);
            this.Controls.Add(this.lblMagacioner);
            this.Controls.Add(this.dtpDatumIsporuke);
            this.Controls.Add(this.lblDatumIsporuke);
            this.Controls.Add(this.numKolicina);
            this.Controls.Add(this.lblKolicina);
            this.Controls.Add(this.cmbProdajnaJedinica);
            this.Controls.Add(this.lblProdajnaJedinica);
            this.Controls.Add(this.cmbLek);
            this.Controls.Add(this.lblLek);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ZalihaDetaljiForma";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Zaliha - detalji";
            this.Load += new System.EventHandler(this.ZalihaDetaljiForma_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numKolicina)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLek;
        private System.Windows.Forms.ComboBox cmbLek;
        private System.Windows.Forms.Label lblProdajnaJedinica;
        private System.Windows.Forms.ComboBox cmbProdajnaJedinica;
        private System.Windows.Forms.Label lblKolicina;
        private System.Windows.Forms.NumericUpDown numKolicina;
        private System.Windows.Forms.Label lblDatumIsporuke;
        private System.Windows.Forms.DateTimePicker dtpDatumIsporuke;
        private System.Windows.Forms.Label lblMagacioner;
        private System.Windows.Forms.ComboBox cmbMagacioner;
        private System.Windows.Forms.Button btnSacuvaj;
        private System.Windows.Forms.Button btnOtkazi;
    }
}