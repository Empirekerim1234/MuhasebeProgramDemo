using System;
using System.Collections.Generic;
using System.Text;

namespace DemoMuhasebeProgram.Classes
{
    public class Kasa
    {
        public int id = -1;
        public string name = "";
        public giderListesi giderListesi = new giderListesi();
        public GelirListesi GelirListesi = new GelirListesi();
        public PersonelGiderListesi personelgiderlistesi = new PersonelGiderListesi();
        public SatisListe satisListe = new SatisListe();
    }
    public class Kasalar
    {
        public List<Kasa> liste = new List<Kasa>();
        public void Ekle(Kasa kasa)
        {
            kasa.id = liste.Count;
            liste.Add(kasa);
        }
    }
}
