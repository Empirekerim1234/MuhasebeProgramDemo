using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace DemoMuhasebeProgram.Classes
{
    public class SatisSatiri
    {
        public int id = -1;
        public string katagori = "";
        public string name = "";
        public decimal adet = 0;
    }
    public class TarihselSatisListe
    {
        public int id = -1;
        public DateTime tarih;
        public List<SatisSatiri> liste = new List<SatisSatiri>();
        public void Ekle(SatisSatiri satir)
        {
            satir.id =  liste.Count;
            liste.Add(satir);
        }
    }
    public class SatisListe
    {
        public List<TarihselSatisListe> liste = new List<TarihselSatisListe>();
        public void Ekle(TarihselSatisListe tarihselSatis)
        {
            tarihselSatis.id = liste.Count;
            liste.Add(tarihselSatis);
        }
    }
}
