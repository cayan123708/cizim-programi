using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Cizim_Programi
{
    public partial class Form1 : Form
    {
        private List<CizimNesnesi> CizilenNesneler;
        private string SeciliArac = "Secici";

        private Color GecerliKenarlikRengi = Color.Black;
        private Color GecerliDolguRengi = Color.Transparent;
        private int GecerliCizgiKalinligi = 2;

        public Form1()
        {
            InitializeComponent();
            CizilenNesneler = new List<CizimNesnesi>();
        }

        private void pctCizimAlani_MouseDown(object sender, MouseEventArgs e)
        {
            CizimNesnesi yeniNesne = null;

            if (SeciliArac == "Dikdortgen") yeniNesne = new Dikdortgen();
            else if (SeciliArac == "Ucgen") yeniNesne = new Ucgen();
            else if (SeciliArac == "Daire") yeniNesne = new Daire();
            else if (SeciliArac == "ParalelKenar") yeniNesne = new ParalelKenar();

            if (yeniNesne != null)
            {
                AyarlariUygula(yeniNesne, e.Location);
                CizilenNesneler.Add(yeniNesne);
                pctCizimAlani.Invalidate();
            }
        }

        private void AyarlariUygula(CizimNesnesi nesne, Point konum)
        {
            nesne.KenarlikRengi = GecerliKenarlikRengi;
            nesne.DolguRengi = GecerliDolguRengi;
            nesne.CizgiKalinligi = GecerliCizgiKalinligi;
            // 80x80 boyutunda şekil oluştur
            nesne.BaslangicNoktasi = new Point(konum.X - 40, konum.Y - 40);
            nesne.BitisNoktasi = new Point(konum.X + 40, konum.Y + 40);
        }

        private void pctCizimAlani_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            foreach (CizimNesnesi nesne in CizilenNesneler)
            {
                nesne.Ciz(e.Graphics);
            }
        }

        private void btnKenarlikRengi_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                GecerliKenarlikRengi = colorDialog1.Color;
                btnKenarlikRengi.BackColor = GecerliKenarlikRengi;
            }
        }

        private void btnDolguRengi_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                GecerliDolguRengi = colorDialog1.Color;
                btnDolguRengi.BackColor = GecerliDolguRengi;
            }
        }

        private void nudKalinlik_ValueChanged(object sender, EventArgs e)
        {
            GecerliCizgiKalinligi = (int)nudKalinlik.Value;
        }

        // Araç Seçim btn ları
        private void btnDikdortgen_Click(object sender, EventArgs e) { SeciliArac = "Dikdortgen"; }
        private void btnUcgen_Click(object sender, EventArgs e) { SeciliArac = "Ucgen"; }
        private void btnDaire_Click(object sender, EventArgs e) { SeciliArac = "Daire"; }
        private void btnParalelKenar_Click(object sender, EventArgs e) { SeciliArac = "ParalelKenar"; }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Çizim Dosyası (*.czm)|*.czm";
                sfd.Title = "Çizimi Kaydet";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
                        bf.Serialize(fs, CizilenNesneler);
                    }

                    // işlem bitince bilgi mesajı
                    MessageBox.Show("Çizim başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kaydetme sırasında bir sorun oluştu:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYukle_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Çizim Dosyası (*.czm)|*.czm";
                ofd.Title = "Çizim Yükle";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
                        CizilenNesneler = (List<CizimNesnesi>)bf.Deserialize(fs);
                    }

                    pctCizimAlani.Invalidate();

                    // işlem bitince bilgi mesajı
                    MessageBox.Show("Çizim başarıyla yüklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Yükleme sırasında bir sorun oluştu:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}