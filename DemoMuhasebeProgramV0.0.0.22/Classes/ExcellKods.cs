using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;
using System;
using System.Collections.Generic;
using System.Text;

namespace DemoMuhasebeProgram.Classes
{
    public class Excell
    {

    }
    public class ExcellOlusturucu
    {
        public bool TabloAktar(string TabloName, DataGridView tablo, DateTime tarih, string kasaAdi,int taype)
        {
            string stdSon = ".xlsx";
            string FileName = "";
            SaveFileDialog dosyaKaydet = new SaveFileDialog();
            if (taype == 1)
            {
                FileName += kasaAdi + '-' + TabloName + '-' + tarih.ToString("dd MMMM yyyy");
            }
            FileName += stdSon;
            dosyaKaydet.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
            dosyaKaydet.FileName = FileName;
            if (dosyaKaydet.ShowDialog() != DialogResult.OK)
                return false;
            using (XLWorkbook excelDosyasi = new XLWorkbook())
            {
                IXLWorksheet sayfa = excelDosyasi.Worksheets.Add(TabloName);
                ExcellOlusturucu excell = new ExcellOlusturucu();
                int excellSatiri = 1;
                if (taype == 1)
                {
                    sayfa.Cell(excellSatiri, 1).Value = "Tarih:";
                    sayfa.Cell(excellSatiri, 2).Value = tarih;
                    sayfa.Cell(excellSatiri, 3).Value = "Kasa Adı:";
                    sayfa.Cell(excellSatiri, 4).Value = kasaAdi;
                    excellSatiri++;
                }
                for (int i = 0; i < tablo.ColumnCount; i++)
                    sayfa.Cell(excellSatiri, i + 1).Value = tablo.Columns[i].HeaderText;
                excellSatiri++;
                foreach (DataGridViewRow satir in tablo.Rows)
                {
                    if (satir.IsNewRow)
                        continue;
                    for (int sutun = 0; sutun < tablo.ColumnCount; sutun++)
                    {
                        var vari = satir.Cells[sutun].Value;
                        if (vari != null)
                            sayfa.Cell(excellSatiri, sutun + 1).Value = vari.ToString();
                    }
                    excellSatiri++;
                }
                excelDosyasi.SaveAs(dosyaKaydet.FileName);
                return true;
            }
        }
        public List<List<string>> TabloOkuyucu(DataGridView tablo,int type)
        {
            List<List<string>> list = new List<List<string>>();
            OpenFileDialog dosyaSec = new OpenFileDialog();
            dosyaSec.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
            if (dosyaSec.ShowDialog() == DialogResult.OK)
            {
                string dosyaYolu = dosyaSec.FileName;
                using (XLWorkbook excelDosyasi = new XLWorkbook(dosyaYolu))
                {
                    int newSatir = 0;
                    IXLWorksheet sayfa = excelDosyasi.Worksheet(1);
                    bool calis = true;
                    int satir = 2;
                    if (type == 1)
                        satir = 3;
                    while (calis)
                    {
                        List<string> result = new List<string>();
                        for (int i = 0; i < tablo.ColumnCount; i++)
                        {
                            string veri = sayfa.Cell(satir, i + 1).Value.ToString();
                            if (veri != "")
                                result.Add(veri);
                            else
                                calis = false;
                        }
                        if (calis)
                        {
                            list.Add(result);
                        }
                        satir++;
                    }
                }
            }
            return list;
        }
    }
    public class ReceteExcell
    {
        public bool ExvelleReceteVeriAktar(ComboBox cmbUrunName, DataGridView dataGridView1, Recete recete, ComboBox cmbSelected)
        {
            string stdBas = "Recete";
            string urunAdi = cmbUrunName.Text;
            string stdSon = ".xlsx";
            SaveFileDialog dosyaKaydet = new SaveFileDialog();
            string FileName = stdBas + "-" + urunAdi + stdSon;
            dosyaKaydet.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
            dosyaKaydet.FileName = FileName;
            if (dosyaKaydet.ShowDialog() != DialogResult.OK) return false;
            using (XLWorkbook excelDosyasi = new XLWorkbook())
            {
                int satır = 1;
                IXLWorksheet sayfa = excelDosyasi.Worksheets.Add("Recete");
                sayfa.Cell(satır, 1).Value = "Ürün Adı: ";
                sayfa.Cell(satır, 2).Value = urunAdi;
                satır++;
                for (int i = 0; i < dataGridView1.ColumnCount; i++) sayfa.Cell(satır, i + 1).Value = dataGridView1.Columns[i].HeaderText;
                satır++;
                for (int i = 0; i < recete.satirList.Count; i++)
                {
                    sayfa.Cell(satır + i, 1).Value = recete.satirList[i].satirId;
                    sayfa.Cell(satır + i, 2).Value = recete.satirList[i].hammaddeAd;
                    sayfa.Cell(satır + i, 3).Value = recete.satirList[i].miktar;
                    sayfa.Cell(satır + i, 4).Value = recete.satirList[i].birim;
                }
                excelDosyasi.SaveAs(dosyaKaydet.FileName);
                recete.SatisUrunNamse = urunAdi;
                cmbSelected.Items.Clear();
            }
            return true;
        }
        public void ExcelldenReceteVeriAlmaFunctions(ComboBox cmbUrunName, Recete recete, DataGridView dataGridView1, ComboBox cmbSelected)
        {
            OpenFileDialog dosyaSec = new OpenFileDialog();
            dosyaSec.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
            if (dosyaSec.ShowDialog() == DialogResult.OK)
            {
                string dosyaYolu = dosyaSec.FileName;
                using (XLWorkbook excelDosyasi = new XLWorkbook(dosyaYolu))
                {
                    int newReceteSayisi = 0;
                    IXLWorksheet sayfa = excelDosyasi.Worksheet(1);
                    bool calis = true;
                    int satir = 3;
                    cmbUrunName.Text = sayfa.Cell(1, 2).GetString();
                    while (calis)
                    {
                        string hucreVeri = sayfa.Cell(satir, 1).GetString();
                        if (hucreVeri != "") { newReceteSayisi++; satir++; }
                        else calis = false;
                    }
                    satir = 3;
                    for (int i = 0; i < newReceteSayisi; i++)
                    {
                        ReceteSatiri receteSatiri = new ReceteSatiri();
                        receteSatiri.hammaddeAd = sayfa.Cell(i + satir, 2).GetString();
                        if (decimal.TryParse(sayfa.Cell(i + satir, 3).GetString(), out decimal mik))
                            receteSatiri.miktar = mik;
                        receteSatiri.birim = sayfa.Cell(i + satir, 4).GetString();
                        receteSatiri.satirId = recete.satirList.Count;
                        recete.satirList.Add(receteSatiri);
                        dataGridView1.Rows.Add(receteSatiri.satirId, receteSatiri.hammaddeAd, receteSatiri.miktar, receteSatiri.birim);
                        cmbSelected.Items.Add(receteSatiri.satirId);
                    }
                    recete.SatisUrunNamse = cmbUrunName.Text;
                }
            }
        }
    }
}
