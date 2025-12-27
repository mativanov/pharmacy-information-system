namespace II_deo_projekta_baze.Forme
{
    partial class LekDetaljiForma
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
            this.lblKomercijaliNaziv = new System.Windows.Forms.Label();
            this.txtKomercijaliNaziv = new System.Windows.Forms.TextBox();
            this.lblHemijskiNaziv = new System.Windows.Forms.Label();
            this.txtHemijskiNaziv = new System.Windows.Forms.TextBox();
            this.lblDejstvo = new System.Windows.Forms.Label();
            this.txtDejstvo = new System.Windows.Forms.TextBox();
            this.lblProizvodjac = new System.Windows.Forms.Label();
            this.cmbProizvodjac = new System.Windows.Forms.ComboBox();
            this.btnSacuvaj = new System.Windows.Forms.Button();
            this.btnOtkazi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblKomercijaliNaziv
            // 
            this.lblKomercijaliNaziv.AutoSize = true;
            this.lblKomercijaliNaziv.Location = new System.Drawing.Point(40, 37);
            this.lblKomercijaliNaziv.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKomercijaliNaziv.Name = "lblKomercijaliNaziv";
            this.lblKomercijaliNaziv.Size = new System.Drawing.Size(117, 16);
            this.lblKomercijaliNaziv.TabIndex = 0;
            this.lblKomercijaliNaziv.Text = "Komercijalni naziv:";
            // 
            // txtKomercijaliNaziv
            // 
            this.txtKomercijaliNaziv.Location = new System.Drawing.Point(200, 33);
            this.txtKomercijaliNaziv.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtKomercijaliNaziv.Name = "txtKomercijaliNaziv";
            this.txtKomercijaliNaziv.Size = new System.Drawing.Size(332, 22);
            this.txtKomercijaliNaziv.TabIndex = 1;
            // 
            // lblHemijskiNaziv
            // 
            this.lblHemijskiNaziv.AutoSize = true;
            this.lblHemijskiNaziv.Location = new System.Drawing.Point(40, 86);
            this.lblHemijskiNaziv.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHemijskiNaziv.Name = "lblHemijskiNaziv";
            this.lblHemijskiNaziv.Size = new System.Drawing.Size(96, 16);
            this.lblHemijskiNaziv.TabIndex = 2;
            this.lblHemijskiNaziv.Text = "Hemijski naziv:";
            // 
            // txtHemijskiNaziv
            // 
            this.txtHemijskiNaziv.Location = new System.Drawing.Point(200, 82);
            this.txtHemijskiNaziv.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtHemijskiNaziv.Name = "txtHemijskiNaziv";
            this.txtHemijskiNaziv.Size = new System.Drawing.Size(332, 22);
            this.txtHemijskiNaziv.TabIndex = 3;
            // 
            // lblDejstvo
            // 
            this.lblDejstvo.AutoSize = true;
            this.lblDejstvo.Location = new System.Drawing.Point(40, 135);
            this.lblDejstvo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDejstvo.Name = "lblDejstvo";
            this.lblDejstvo.Size = new System.Drawing.Size(56, 16);
            this.lblDejstvo.TabIndex = 4;
            this.lblDejstvo.Text = "Dejstvo:";
            // 
            // txtDejstvo
            // 
            this.txtDejstvo.Location = new System.Drawing.Point(200, 132);
            this.txtDejstvo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDejstvo.Multiline = true;
            this.txtDejstvo.Name = "txtDejstvo";
            this.txtDejstvo.Size = new System.Drawing.Size(332, 73);
            this.txtDejstvo.TabIndex = 5;
            // 
            // lblProizvodjac
            // 
            this.lblProizvodjac.AutoSize = true;
            this.lblProizvodjac.Location = new System.Drawing.Point(40, 234);
            this.lblProizvodjac.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProizvodjac.Name = "lblProizvodjac";
            this.lblProizvodjac.Size = new System.Drawing.Size(78, 16);
            this.lblProizvodjac.TabIndex = 6;
            this.lblProizvodjac.Text = "Proizvođač:";
            // 
            // cmbProizvodjac
            // 
            this.cmbProizvodjac.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProizvodjac.FormattingEnabled = true;
            this.cmbProizvodjac.Location = new System.Drawing.Point(200, 230);
            this.cmbProizvodjac.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbProizvodjac.Name = "cmbProizvodjac";
            this.cmbProizvodjac.Size = new System.Drawing.Size(332, 24);
            this.cmbProizvodjac.TabIndex = 7;
            // 
            // btnSacuvaj
            // 
            this.btnSacuvaj.Location = new System.Drawing.Point(267, 283);
            this.btnSacuvaj.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSacuvaj.Name = "btnSacuvaj";
            this.btnSacuvaj.Size = new System.Drawing.Size(100, 28);
            this.btnSacuvaj.TabIndex = 8;
            this.btnSacuvaj.Text = "Sačuvaj";
            this.btnSacuvaj.UseVisualStyleBackColor = true;
            this.btnSacuvaj.Click += new System.EventHandler(this.btnSacuvaj_Click);
            // 
            // btnOtkazi
            // 
            this.btnOtkazi.Location = new System.Drawing.Point(387, 283);
            this.btnOtkazi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnOtkazi.Name = "btnOtkazi";
            this.btnOtkazi.Size = new System.Drawing.Size(100, 28);
            this.btnOtkazi.TabIndex = 9;
            this.btnOtkazi.Text = "Otkaži";
            this.btnOtkazi.UseVisualStyleBackColor = true;
            this.btnOtkazi.Click += new System.EventHandler(this.btnOtkazi_Click);
            // 
            // LekDetaljiForma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(579, 346);
            this.Controls.Add(this.btnOtkazi);
            this.Controls.Add(this.btnSacuvaj);
            this.Controls.Add(this.cmbProizvodjac);
            this.Controls.Add(this.lblProizvodjac);
            this.Controls.Add(this.txtDejstvo);
            this.Controls.Add(this.lblDejstvo);
            this.Controls.Add(this.txtHemijskiNaziv);
            this.Controls.Add(this.lblHemijskiNaziv);
            this.Controls.Add(this.txtKomercijaliNaziv);
            this.Controls.Add(this.lblKomercijaliNaziv);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LekDetaljiForma";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lek - detalji";
            this.Load += new System.EventHandler(this.LekDetaljiForma_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKomercijaliNaziv;
        private System.Windows.Forms.TextBox txtKomercijaliNaziv;
        private System.Windows.Forms.Label lblHemijskiNaziv;
        private System.Windows.Forms.TextBox txtHemijskiNaziv;
        private System.Windows.Forms.Label lblDejstvo;
        private System.Windows.Forms.TextBox txtDejstvo;
        private System.Windows.Forms.Label lblProizvodjac;
        private System.Windows.Forms.ComboBox cmbProizvodjac;
        private System.Windows.Forms.Button btnSacuvaj;
        private System.Windows.Forms.Button btnOtkazi;
    }
}