namespace Cizim_Programi
{
    partial class Form1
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
            this.pctCizimAlani = new System.Windows.Forms.PictureBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnYukle = new System.Windows.Forms.Button();
            this.btnDikdortgen = new System.Windows.Forms.Button();
            this.btnUcgen = new System.Windows.Forms.Button();
            this.btnDaire = new System.Windows.Forms.Button();
            this.btnParalelKenar = new System.Windows.Forms.Button();
            this.btnKenarlikRengi = new System.Windows.Forms.Button();
            this.btnDolguRengi = new System.Windows.Forms.Button();
            this.lblKalinlik = new System.Windows.Forms.Label();
            this.nudKalinlik = new System.Windows.Forms.NumericUpDown();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pctCizimAlani)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKalinlik)).BeginInit();
            this.SuspendLayout();
            
            // btnKaydet
            
            this.btnKaydet.Location = new System.Drawing.Point(12, 12);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(90, 30);
            this.btnKaydet.TabIndex = 1;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            
            // btnYukle
            
            this.btnYukle.Location = new System.Drawing.Point(108, 12);
            this.btnYukle.Name = "btnYukle";
            this.btnYukle.Size = new System.Drawing.Size(90, 30);
            this.btnYukle.TabIndex = 2;
            this.btnYukle.Text = "Yükle";
            this.btnYukle.Click += new System.EventHandler(this.btnYukle_Click);
            
            // btnDikdortgen
            
            this.btnDikdortgen.Location = new System.Drawing.Point(204, 12);
            this.btnDikdortgen.Name = "btnDikdortgen";
            this.btnDikdortgen.Size = new System.Drawing.Size(120, 30);
            this.btnDikdortgen.TabIndex = 3;
            this.btnDikdortgen.Text = "Dikdörtgen Çiz";
            this.btnDikdortgen.Click += new System.EventHandler(this.btnDikdortgen_Click);
            
            // btnUcgen
            
            this.btnUcgen.Location = new System.Drawing.Point(330, 12);
            this.btnUcgen.Name = "btnUcgen";
            this.btnUcgen.Size = new System.Drawing.Size(120, 30);
            this.btnUcgen.TabIndex = 4;
            this.btnUcgen.Text = "Üçgen Çiz";
            this.btnUcgen.Click += new System.EventHandler(this.btnUcgen_Click);
            
            // btnDaire
            
            this.btnDaire.Location = new System.Drawing.Point(456, 12);
            this.btnDaire.Name = "btnDaire";
            this.btnDaire.Size = new System.Drawing.Size(120, 30);
            this.btnDaire.TabIndex = 5;
            this.btnDaire.Text = "Daire Çiz";
            this.btnDaire.Click += new System.EventHandler(this.btnDaire_Click);
             
            // btnParalelKenar
            
            this.btnParalelKenar.Location = new System.Drawing.Point(582, 12);
            this.btnParalelKenar.Name = "btnParalelKenar";
            this.btnParalelKenar.Size = new System.Drawing.Size(120, 30);
            this.btnParalelKenar.TabIndex = 6;
            this.btnParalelKenar.Text = "Paralel Kenar";
            this.btnParalelKenar.Click += new System.EventHandler(this.btnParalelKenar_Click);
            
            // btnKenarlikRengi
            
            this.btnKenarlikRengi.Location = new System.Drawing.Point(12, 48);
            this.btnKenarlikRengi.Name = "btnKenarlikRengi";
            this.btnKenarlikRengi.Size = new System.Drawing.Size(120, 30);
            this.btnKenarlikRengi.TabIndex = 7;
            this.btnKenarlikRengi.Text = "Kenarlık Rengi";
            this.btnKenarlikRengi.Click += new System.EventHandler(this.btnKenarlikRengi_Click);
            
            // btnDolguRengi
            
            this.btnDolguRengi.Location = new System.Drawing.Point(138, 48);
            this.btnDolguRengi.Name = "btnDolguRengi";
            this.btnDolguRengi.Size = new System.Drawing.Size(120, 30);
            this.btnDolguRengi.TabIndex = 8;
            this.btnDolguRengi.Text = "Dolgu Rengi";
            this.btnDolguRengi.Click += new System.EventHandler(this.btnDolguRengi_Click);
            
            // blKalinlik
            
            this.lblKalinlik.AutoSize = true;
            this.lblKalinlik.Location = new System.Drawing.Point(270, 55);
            this.lblKalinlik.Name = "lblKalinlik";
            this.lblKalinlik.Size = new System.Drawing.Size(52, 16);
            this.lblKalinlik.TabIndex = 9;
            this.lblKalinlik.Text = "Kalınlık:";
            
            // nudKalinlik
            
            this.nudKalinlik.Location = new System.Drawing.Point(328, 53);
            this.nudKalinlik.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudKalinlik.Name = "nudKalinlik";
            this.nudKalinlik.Size = new System.Drawing.Size(50, 22);
            this.nudKalinlik.TabIndex = 10;
            this.nudKalinlik.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.nudKalinlik.ValueChanged += new System.EventHandler(this.nudKalinlik_ValueChanged);
            
            // pctCizimAlani
            
            this.pctCizimAlani.BackColor = System.Drawing.Color.White;
            this.pctCizimAlani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pctCizimAlani.Location = new System.Drawing.Point(0, 0);
            this.pctCizimAlani.Name = "pctCizimAlani";
            this.pctCizimAlani.Size = new System.Drawing.Size(800, 450);
            this.pctCizimAlani.TabIndex = 0;
            this.pctCizimAlani.TabStop = false;
            this.pctCizimAlani.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pctCizimAlani_MouseDown);
            this.pctCizimAlani.Paint += new System.Windows.Forms.PaintEventHandler(this.pctCizimAlani_Paint);
            
            // Form1
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.nudKalinlik);
            this.Controls.Add(this.lblKalinlik);
            this.Controls.Add(this.btnDolguRengi);
            this.Controls.Add(this.btnKenarlikRengi);
            this.Controls.Add(this.btnParalelKenar);
            this.Controls.Add(this.btnDaire);
            this.Controls.Add(this.btnUcgen);
            this.Controls.Add(this.btnDikdortgen);
            this.Controls.Add(this.btnYukle);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.pctCizimAlani);
            this.Name = "Form1";
            this.Text = "Nesneye Dayalı Çizim Programı";
            ((System.ComponentModel.ISupportInitialize)(this.pctCizimAlani)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKalinlik)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pctCizimAlani;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnYukle;
        private System.Windows.Forms.Button btnDikdortgen;
        private System.Windows.Forms.Button btnUcgen;
        private System.Windows.Forms.Button btnDaire;
        private System.Windows.Forms.Button btnParalelKenar;
        private System.Windows.Forms.Button btnKenarlikRengi;
        private System.Windows.Forms.Button btnDolguRengi;
        private System.Windows.Forms.Label lblKalinlik;
        private System.Windows.Forms.NumericUpDown nudKalinlik;
        private System.Windows.Forms.ColorDialog colorDialog1;
    }
}