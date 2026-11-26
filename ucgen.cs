using System;
using System.Drawing;

namespace Cizim_Programi
{
    [Serializable]
    public class Ucgen : CizimNesnesi
    {
        public override void Ciz(Graphics cizimAraci)
        {
            int solUstX = Math.Min(BaslangicNoktasi.X, BitisNoktasi.X);
            int solUstY = Math.Min(BaslangicNoktasi.Y, BitisNoktasi.Y);
            int sagAltX = Math.Max(BaslangicNoktasi.X, BitisNoktasi.X);
            int sagAltY = Math.Max(BaslangicNoktasi.Y, BitisNoktasi.Y);

            Point tepe = new Point((solUstX + sagAltX) / 2, solUstY);
            Point solAlt = new Point(solUstX, sagAltY);
            Point sagAlt = new Point(sagAltX, sagAltY);

            Point[] noktalar = { tepe, solAlt, sagAlt };

            if (DolguRengi != Color.Transparent)
            {
                using (SolidBrush firca = new SolidBrush(DolguRengi))
                {
                    cizimAraci.FillPolygon(firca, noktalar);
                }
            }

            using (Pen kalem = new Pen(KenarlikRengi, CizgiKalinligi))
            {
                cizimAraci.DrawPolygon(kalem, noktalar);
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