using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace DemoMuhasebeProgram.Classes
{
    public enum cariHareketTur
    { 
        ödeme,fatura,cariDüzeltme
    }
    public class CariHareket
    {
        public string cariHareketKod = "";
        public cariHareketTur cariHareketTur;
        public decimal tutar;
        public DateTime tarih;
        public void HareketValueSet(DateTime tarih,decimal tutar)
        {
            this.tarih = tarih;
            this.tutar = tutar;
        }
    }
    public class CariClass
    {
        int odemeSayisi = 0;
        int faturaSayisi = 0;
        int cariKod = 0;
        string name = "";
        string iletisimNo = "";
        string vergiNo = "";
        public List<CariHareket> CariHareketList = new List<CariHareket>();
        decimal topAlDeger = 0;
        decimal topOdenenDeger = 0;
        decimal topBorc = 0;
        public void SetCariKod(int kod)
        {
            cariKod = kod;
        }
        public void SetName(string name)
        {
            this.name = name;
        }
        public void SetVergiNo(string vergiNo)
        {
            this.vergiNo = vergiNo;
        }
        public void SetIletisimNo(string iletisimNo)
        {
            this.iletisimNo = iletisimNo;
        }
        public int GetCariKod()
        {
            return cariKod;
        }
        public string GetName()
        {
            return name;
        }
        public string GetVergiNo()
        {
            return vergiNo;
        }
        public string GetIletisimNo()
        {
            return iletisimNo;
        }
        public string GetTopAlinanMal()
        {
            return topAlDeger.ToString();
        }
        public string GetTopOdenenTutar()
        {
            return topOdenenDeger.ToString();
        }
        public string GetTopBorc()
        {
            return topBorc.ToString();
        }
        public void MalAlım(decimal miktar)
        { 
            topAlDeger += miktar;
        }
        public void CariHareketTutarDuzeltme(decimal eski,decimal yeni)
        {
            topBorc  += eski - yeni;
        }
        public CariHareket CariHareketEkle(DateTime tarih, decimal tutar,cariHareketTur tur)
        {
            CariHareket yeniHareket = new CariHareket();
            yeniHareket.cariHareketTur = tur;
            string cariOdemeKod = name;
            yeniHareket.HareketValueSet(tarih,tutar);
            if (tur == cariHareketTur.ödeme)
            {
                topBorc -= tutar;
                cariOdemeKod += "-Öd-";
                yeniHareket.cariHareketKod = cariOdemeKod + odemeSayisi;
                odemeSayisi++;
            }
            else if (tur == cariHareketTur.fatura)
            {
                topBorc += tutar;
                cariOdemeKod += "-Fa-";
                yeniHareket.cariHareketKod = cariOdemeKod + faturaSayisi;
                faturaSayisi++;
            }
            CariHareketList.Add(yeniHareket);
            return yeniHareket;
        }
    }
    public class CariList
    {
        public List<CariClass> cariList = new List<CariClass>();
        public void AddCariList(CariClass cariKart)
        {
            cariKart.SetCariKod(cariList.Count);
            cariList.Add(cariKart);
        }
        public int CariListCount()
        {
            return cariList.Count;
        }
    }
}
