using System;
using System.Drawing;

namespace Cizim_Programi
{
    [Serializable]
    public class Dikdortgen : CizimNesnesi
    {
        public override void Ciz(Graphics cizimAraci)
        {
            int genislik = Math.Abs(BitisNoktasi.X - BaslangicNoktasi.X);
            int yukseklik = Math.Abs(BitisNoktasi.Y - BaslangicNoktasi.Y);
            int solUstX = Math.Min(BaslangicNoktasi.X, BitisNoktasi.X);
            int solUstY = Math.Min(BaslangicNoktasi.Y, BitisNoktasi.Y);

            Rectangle sinirlar = new Rectangle(solUstX, solUstY, genislik, yukseklik);

            if (DolguRengi != Color.Transparent)
            {
                using (SolidBrush firca = new SolidBrush(DolguRengi))
                {
                    cizimAraci.FillRectangle(firca, sinirlar);
                }
            }

            using (Pen kalem = new Pen(KenarlikRengi, CizgiKalinligi))
            {
                cizimAraci.DrawRectangle(kalem, sinirlar);
            }
        }

        public override bool NoktaIceriyormu(Point testNoktasi)
        {
            int solUstX = Math.Min(BaslangicNoktasi.X, BitisNoktasi.X);
            int solUstY = Math.Min(BaslangicNoktasi.Y, BitisNoktasi.Y);
            int genislik = Math.Abs(BitisNoktasi.X - BaslangicNoktasi.X);
            int yukseklik = Math.Abs(BitisNoktasi.Y - BaslangicNoktasi.Y);

            Rectangle sinirlar = new Rectangle(solUstX, solUstY, genislik, yukseklik);
            return sinirlar.Contains(testNoktasi);
        }
    }
}