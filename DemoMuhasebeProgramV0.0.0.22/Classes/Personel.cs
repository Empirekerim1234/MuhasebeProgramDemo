using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Text;

namespace DemoMuhasebeProgram.Classes
{
    public class Belge
    {
        public string konum = "";
        public bool varMi = false;
    }
    public class OzlukDosyasi
    {
        public Belge adliSicil = new Belge();
        public Belge nufusKayit = new Belge();
        public Belge kimlikFotokopisi = new Belge();
        public Belge ikametgah = new Belge();
        public Belge askerlik = new Belge();
        public Belge skg = new Belge();
    }
    public class Personel
    {
        public int kod;
        public string name;
        public string lastName;
        public string tcNo;
        public string telNo;
        public bool durum;
        public OzlukDosyasi dosya = new OzlukDosyasi();
    }
    public class PersonelListe
    {
        public List<Personel> personels = new List<Personel>();
        public void personelKaydet(Personel personel, string name, string lastName, string tcNo, string telNo, bool personelDurum)
        {
            personel.kod = personels.Count;
            personel.name = name;
            personel.lastName = lastName;
            personel.tcNo = tcNo;
            personel.telNo = telNo;
            personel.durum = personelDurum;
            personels.Add(personel);
        }
    }
}