using ClosedXML.Excel;
using DemoMuhasebeProgram.Classes;
using DocumentFormat.OpenXml.Drawing.Charts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DemoMuhasebeProgram.UserControls
{
    public partial class SatisIsleme : UserControl
    {
        private SatisListe satisListe;
        private SatisUrunListe satisKartlari;
        private TarihselSatisListe tarihselSatisListe = new TarihselSatisListe();
        enum Mod
        {
            bos, yeni, secimVar, SecimYok
        }
        private void ModAyar(Mod mod)
        {
            switch (mod)
            {
                case Mod.bos:
                    panel4.Visible = false;
                    cmbSelected.Enabled = false;
                    cmbSelected.SelectedIndex = -1;
                    cmbSelected.Text = "";
                    cmbKatagori.Enabled = false;
                    cmbKatagori.SelectedIndex = -1;
                    cmbKatagori.Text = "";
                    cmbTur.Enabled = false;
                    cmbTur.SelectedIndex = -1;
                    cmbTur.Text = "";
                    txtAdet.Enabled = false;
                    txtAdet.Text = "";
                    btnOk.Enabled = false;
                    btnOk.Text = "";
                    break;
                case Mod.yeni:
                    panel4.Visible = false;
                    cmbSelected.Enabled = false;
                    cmbSelected.SelectedIndex = -1;
                    cmbSelected.Text = "";
                    cmbKatagori.Enabled = true;
                    cmbKatagori.SelectedIndex = -1;
                    cmbKatagori.Text = "";
                    cmbTur.Enabled = true;
                    cmbTur.SelectedIndex = -1;
                    cmbTur.Text = "";
                    txtAdet.Enabled = true;
                    txtAdet.Text = "";
                    btnOk.Enabled = true;
                    btnOk.Text = "Ekle";
                    break;
                case Mod.SecimYok:
                    panel4.Visible = true;
                    cmbSelected.Enabled = true;
                    cmbSelected.SelectedIndex = -1;
                    cmbSelected.Text = "";
                    cmbKatagori.Enabled = false;
                    cmbKatagori.SelectedIndex = -1;
                    cmbKatagori.Text = "";
                    cmbTur.Enabled = false;
                    cmbTur.SelectedIndex = -1;
                    cmbTur.Text = "";
                    txtAdet.Enabled = false;
                    txtAdet.Text = "";
                    btnOk.Enabled = false;
                    btnOk.Text = "Güncelle";
                    break;
                case Mod.secimVar:
                    panel4.Visible = true;
                    cmbSelected.Enabled = false;
                    cmbKatagori.Enabled = true;
                    cmbTur.Enabled = true;
                    txtAdet.Enabled = true;
                    btnOk.Enabled = true;
                    btnOk.Text = "Güncelle";
                    var kart = tarihselSatisListe.liste.Find(kart => kart.id.ToString() == cmbSelected.Text);
                    if (kart != null)
                    {
                        cmbKatagori.Text = kart.katagori;
                        cmbTur.Text = kart.name;
                        txtAdet.Text = kart.adet.ToString();
                    }
                    break;
            }
        }
        void dvgDoldur()
        {
            dataGridView1.Rows.Clear();
            cmbSelected.Items.Clear();
            var kart = satisListe.liste.Find(kart => kart.tarih.Date == dtpTarih.Value.Date);
            if (kart == null)
            {
                tarihselSatisListe = new TarihselSatisListe();
                tarihselSatisListe.tarih = dtpTarih.Value.Date;
            }
            else if (kart != null)
            {
                tarihselSatisListe = kart;
                foreach (var satir in kart.liste)
                {
                    dataGridView1.Rows.Add(satir.id, satir.katagori, satir.name, satir.adet);
                    cmbSelected.Items.Add(satir.id);
                }
            }
        }
        public SatisIsleme(SatisListe lsatis, SatisUrunListe skart)
        {
            InitializeComponent();
            satisKartlari = skart;
            satisListe = lsatis;
            ModAyar(Mod.bos);
            HashSet<string> katagoriListe = new HashSet<string>();
            foreach (var kart in satisKartlari.satisUruns)
                katagoriListe.Add(kart.katagori);
            foreach (var kart in katagoriListe)
                cmbKatagori.Items.Add(kart);
            dvgDoldur();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            ModAyar(Mod.SecimYok);
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            ModAyar(Mod.yeni);
        }

        private void cmbSelected_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelected.SelectedIndex != -1)
                ModAyar(Mod.secimVar);
        }
        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            ModAyar(Mod.bos);
            dvgDoldur();
        }
        private void btnOk_Click(object sender, EventArgs e)
        {
            if (btnOk.Text == "Ekle")
            {
                SatisSatiri yeniSatir = new SatisSatiri();
                yeniSatir.name = cmbTur.Text;
                yeniSatir.katagori = cmbKatagori.Text;
                if (decimal.TryParse(txtAdet.Text, out decimal a))
                    yeniSatir.adet = a;
                tarihselSatisListe.Ekle(yeniSatir);
                dataGridView1.Rows.Add(yeniSatir.id, yeniSatir.katagori, yeniSatir.name, yeniSatir.adet);
                cmbSelected.Items.Add(yeniSatir.id);
            }
            else if (btnOk.Text == "Güncelle")
            {
                var kart = tarihselSatisListe.liste.Find(kart => kart.id.ToString() == cmbSelected.Text);
                if (kart != null)
                {
                    kart.katagori = cmbKatagori.Text;
                    kart.name = cmbTur.Text;
                    if (decimal.TryParse(txtAdet.Text, out decimal a))
                        kart.adet = a;
                    dataGridView1.Rows[kart.id].SetValues(kart.id, kart.katagori, kart.name, kart.adet);

                }
            }
        }
        public bool ExvelleReceteVeriAktar()
        {
            string stdBas = "Satis";
            DateTime tarih = dtpTarih.Value.Date;
            string stringTarih = tarih.ToString("dd MMMM yyyy");
            string stdSon = ".xlsx";
            SaveFileDialog dosyaKaydet = new SaveFileDialog();
            string FileName = stdBas + "-" + stringTarih + stdSon;
            dosyaKaydet.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
            dosyaKaydet.FileName = FileName;
            if (dosyaKaydet.ShowDialog() != DialogResult.OK) return false;
            using (XLWorkbook excelDosyasi = new XLWorkbook())
            {
                int satır = 1;
                IXLWorksheet sayfa = excelDosyasi.Worksheets.Add("Recete");
                sayfa.Cell(satır, 1).Value = "Tarih: ";
                sayfa.Cell(satır, 2).Value = tarih;
                satır++;
                for (int i = 0; i < dataGridView1.ColumnCount; i++) sayfa.Cell(satır, i + 1).Value = dataGridView1.Columns[i].HeaderText;
                satır++;
                foreach (var kart in tarihselSatisListe.liste)
                {
                    sayfa.Cell(satır, 1).Value = kart.id;
                    sayfa.Cell(satır, 2).Value = kart.katagori;
                    sayfa.Cell(satır, 3).Value = kart.name;
                    sayfa.Cell(satır, 4).Value = kart.adet;
                    satır++;
                }
                excelDosyasi.SaveAs(dosyaKaydet.FileName);
                var satis = satisListe.liste.Find(satis => satis.tarih.Date == dtpTarih.Value.Date);
                if (satis == null)
                {
                    satis = tarihselSatisListe;
                    satis.tarih = tarih;
                    satisListe.Ekle(satis);
                }
            }
            return true;
        }
        public void ExcelldenVeriAlmaFunctions()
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
                    while (calis)
                    {
                        string hucreVeri = sayfa.Cell(satir, 1).GetString();
                        if (hucreVeri != "") { newReceteSayisi++; satir++; }
                        else calis = false;
                    }
                    satir = 3;
                    for (int i = 0; i < newReceteSayisi; i++)
                    {
                        SatisSatiri SatisSatiri = new SatisSatiri();
                        SatisSatiri.katagori = sayfa.Cell(i + satir, 2).GetString();
                        if (decimal.TryParse(sayfa.Cell(i + satir, 4).GetString(), out decimal a))
                            SatisSatiri.adet = a;
                        SatisSatiri.name = sayfa.Cell(i + satir, 3).GetString();
                        tarihselSatisListe.Ekle(SatisSatiri);
                        dataGridView1.Rows.Add(SatisSatiri.id, SatisSatiri.katagori, SatisSatiri.name, SatisSatiri.adet);
                        cmbSelected.Items.Add(SatisSatiri.id);
                    }
                }
            }
        }
        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbKatagori_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbTur.Items.Clear();
            if (cmbKatagori.SelectedIndex != -1)
            {
                foreach (var kart in satisKartlari.satisUruns)
                {
                    if (kart.katagori == cmbKatagori.Text)
                        cmbTur.Items.Add(kart.ad);
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            ExvelleReceteVeriAktar();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ExcelldenVeriAlmaFunctions();
        }
    }
}
