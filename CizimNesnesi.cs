/****************************************************************************
**					SAKARYA ÜNİVERSİTESİ
**				BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
**				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
**				   NESNEYE DAYALI PROGRAMLAMA DERSİ
**					2025-2026 BAHAR DÖNEMİ
**
**				ÖDEV NUMARASI..........: 1.ödev
**				ÖĞRENCİ ADI............: [MEHMET ÇAYAN ÇELEBİ]
**				ÖĞRENCİ NUMARASI.......: [B241210020]
**     DERSİN ALINDIĞI GRUP...: [1. Öğretim A Grubu]
****************************************************************************/

using System;
using System.Drawing;

namespace Cizim_Programi
{
    [Serializable]
    public abstract class CizimNesnesi
    {
        public Color KenarlikRengi { get; set; }
        public Color DolguRengi { get; set; }
        public int CizgiKalinligi { get; set; }

        public Point BaslangicNoktasi { get; set; }
        public Point BitisNoktasi { get; set; }

        public CizimNesnesi()
        {
            KenarlikRengi = Color.Black;
            DolguRengi = Color.Transparent;
            CizgiKalinligi = 2;
        }

        public abstract void Ciz(Graphics cizimAraci);
        public abstract bool NoktaIceriyormu(Point testNoktasi);
    }
}