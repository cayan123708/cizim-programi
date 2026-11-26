using System;
using System.Drawing;

namespace Cizim_Programi
{
    [Serializable]
    public class ParalelKenar : CizimNesnesi
    {
        public override void Ciz(Graphics cizimAraci)
        {
            int solUstX = Math.Min(BaslangicNoktasi.X, BitisNoktasi.X);
            int solUstY = Math.Min(BaslangicNoktasi.Y, BitisNoktasi.Y);
            int sagAltX = Math.Max(BaslangicNoktasi.X, BitisNoktasi.X);
            int sagAltY = Math.Max(BaslangicNoktasi.Y, BitisNoktasi.Y);

            int genislik = sagAltX - solUstX;
            int kayma = genislik / 5;

            Point p1 = new Point(solUstX + kayma, solUstY);
            Point p2 = new Point(sagAltX, solUstY);
            Point p3 = new Point(sagAltX - kayma, sagAltY);
            Point p4 = new Point(solUstX, sagAltY);

            Point[] koseler = { p1, p2, p3, p4 };

            if (DolguRengi != Color.Transparent)
            {
                using (SolidBrush firca = new SolidBrush(DolguRengi))
                {
                    cizimAraci.FillPolygon(firca, koseler);
                }
            }

            using (Pen kalem = new Pen(KenarlikRengi, CizgiKalinligi))
            {
                cizimAraci.DrawPolygon(kalem, koseler);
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