using System;
using System.Drawing;

namespace Cizim_Programi
{
    [Serializable]
    public class Daire : CizimNesnesi
    {
        public override void Ciz(Graphics cizimAraci)
        {
            int genislik = Math.Abs(BitisNoktasi.X - BaslangicNoktasi.X);
            int yukseklik = Math.Abs(BitisNoktasi.Y - BaslangicNoktasi.Y);
            int cap = Math.Max(genislik, yukseklik);

            int solUstX = Math.Min(BaslangicNoktasi.X, BitisNoktasi.X);
            int solUstY = Math.Min(BaslangicNoktasi.Y, BitisNoktasi.Y);

            Rectangle sinirlar = new Rectangle(solUstX, solUstY, cap, cap);

            if (DolguRengi != Color.Transparent)
            {
                using (SolidBrush firca = new SolidBrush(DolguRengi))
                {
                    cizimAraci.FillEllipse(firca, sinirlar);
                }
            }

            using (Pen kalem = new Pen(KenarlikRengi, CizgiKalinligi))
            {
                cizimAraci.DrawEllipse(kalem, sinirlar);
            }
        }

        public override bool NoktaIceriyormu(Point testNoktasi)
        {
            int genislik = Math.Abs(BitisNoktasi.X - BaslangicNoktasi.X);
            int yukseklik = Math.Abs(BitisNoktasi.Y - BaslangicNoktasi.Y);
            int cap = Math.Max(genislik, yukseklik);

            int solUstX = Math.Min(BaslangicNoktasi.X, BitisNoktasi.X);
            int solUstY = Math.Min(BaslangicNoktasi.Y, BitisNoktasi.Y);

            Rectangle sinirlar = new Rectangle(solUstX, solUstY, cap, cap);
            return sinirlar.Contains(testNoktasi);
        }
    }
}