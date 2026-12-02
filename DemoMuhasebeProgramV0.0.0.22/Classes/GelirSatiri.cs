using System;
using System.Collections.Generic;
using System.Text;

namespace DemoMuhasebeProgram.Classes
{
    public class GelirSatiri
    {
        public int id = -1;
        public string katagori = "";
        public string tur = "";
        public decimal tutar = 0;
    }
    public class tarihBazlıGelir
    {
        public int id = -1;
        public DateTime tarih = DateTime.Today;
        public List<GelirSatiri> liste = new List<GelirSatiri>();
        public void Ekle(GelirSatiri satir)
        {
           satir.id = liste.Count;
            liste.Add(satir);
        }
    }
    public class GelirListesi
    {
        public List<tarihBazlıGelir> liste = new List<tarihBazlıGelir>();
        public void Ekle(tarihBazlıGelir kart)
        {
            kart.id = liste.Count;
            liste.Add(kart);
        }
    }
}
