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
    public partial class GelirIsleme : UserControl
    {
        GelirListesi gelirListesi;
        GelirKartleriLiset gelirKartleriLiset;
        tarihBazlıGelir tariGelirListe;
        GelirKartiKatagoriListesi gelirKartiKatagoriListesi;
        enum Mod
        {
            bos, yeni, secimYok, secimVar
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
                    btnOk.Enabled = true;
                    btnOk.Text = "Ekle";
                    break;
                case Mod.secimYok:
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
                    btnOk.Enabled = false;
                    btnOk.Text = "Güncelle";
                    break;
                case Mod.secimVar:
                    panel4.Visible = true;
                    cmbSelected.Enabled = false;
                    cmbKatagori.Enabled = true;
                    cmbTur.Enabled = true;
                    btnOk.Enabled = true;
                    var satiri = tariGelirListe.liste.Find(kart => kart.id.ToString() == cmbSelected.Text);
                    cmbKatagori.Text = satiri.katagori;
                    cmbTur.Text = satiri.tur;
                    txtTutar.Text = satiri.tutar.ToString();
                    btnOk.Text = "Güncelle";
                    break;
            }
        }
        private void dtvDoldur()
        {
            dataGridView1.Rows.Clear();
            cmbSelected.Items.Clear();
            foreach (var kart in tariGelirListe.liste)
            {
                dataGridView1.Rows.Add(kart.id, kart.katagori, kart.tur, kart.tutar);
                cmbSelected.Items.Add(kart.id);
            }
        }
        public GelirIsleme(GelirKartleriLiset gkl, GelirKartiKatagoriListesi gkkl, GelirListesi gl)
        {
            InitializeComponent();
            ModAyar(Mod.bos);
            gelirKartleriLiset = gkl;
            gelirKartiKatagoriListesi = gkkl;
            gelirListesi = gl;
            foreach (var kart in gelirKartiKatagoriListesi.liste)
                cmbKatagori.Items.Add(kart.name);
            var liste = gelirListesi.liste.Find(liste => liste.tarih.Date == dtpTarih.Value.Date);
            if (liste != null)
                tariGelirListe = liste;
            else if (liste == null)
                tariGelirListe = new tarihBazlıGelir();
            dtvDoldur();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            ModAyar(Mod.secimYok);
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            ModAyar(Mod.yeni);
        }
        private void cmbKatagori_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbTur.Items.Clear();
            cmbTur.SelectedIndex = -1;
            if (cmbKatagori.SelectedIndex != -1)
            {
                foreach (var kart in gelirKartleriLiset.liste)
                {
                    if (kart.katagori == cmbKatagori.Text)
                        cmbTur.Items.Add(kart.name);
                }
            }
        }
        private void btnOk_Click(object sender, EventArgs e)
        {
            if (btnOk.Text == "Ekle")
            {
                GelirSatiri satir = new GelirSatiri();
                satir.katagori = cmbKatagori.Text;
                satir.tur = cmbTur.Text;
                if (decimal.TryParse(txtTutar.Text, out decimal t))
                    satir.tutar = t;
                tariGelirListe.Ekle(satir);
                dataGridView1.Rows.Add(satir.id, satir.katagori, satir.tur, satir.tutar);
                cmbSelected.Items.Add(satir.id);
            }
            else if (btnOk.Text == "Güncelle")
            {
                var satiri = tariGelirListe.liste.Find(satiri => satiri.id.ToString() == cmbSelected.Text);
                if (satiri != null)
                {
                    satiri.katagori = cmbKatagori.Text;
                    satiri.tur = cmbTur.Text;
                    if (decimal.TryParse(txtTutar.Text, out decimal t))
                        satiri.tutar = t;
                    dataGridView1.Rows[satiri.id].SetValues(satiri.id, satiri.katagori, satiri.tur, satiri.tutar);
                }
            }
        }
        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            var kart = gelirListesi.liste.Find(liste => liste.tarih.Date == dtpTarih.Value.Date);
            if (kart == null)
            {
                tariGelirListe = new tarihBazlıGelir();
                tariGelirListe.tarih = dtpTarih.Value.Date;
            }
            else if (kart != null)
            {
                tariGelirListe = kart;
            }
            dtvDoldur();
        }
        public bool ExvelleVeriAktar()
        {
            string stdBas = "GelirListesi";
            DateTime tarih = dtpTarih.Value.Date;
            tariGelirListe.tarih = tarih;
            string stringtarih = tarih.ToString("dd MMMM yyyy");
            string stdSon = ".xlsx";
            SaveFileDialog dosyaKaydet = new SaveFileDialog();
            string FileName = stdBas + "-" + stringtarih + stdSon;
            dosyaKaydet.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
            dosyaKaydet.FileName = FileName;
            if (dosyaKaydet.ShowDialog() != DialogResult.OK) return false;
            using (XLWorkbook excelDosyasi = new XLWorkbook())
            {
                int satır = 1;
                IXLWorksheet sayfa = excelDosyasi.Worksheets.Add("Gerli Listesi");
                sayfa.Cell(satır, 1).Value = "Tarih";
                sayfa.Cell(satır, 2).Value = tarih;
                satır++;
                for (int i = 0; i < dataGridView1.ColumnCount; i++) sayfa.Cell(satır, i + 1).Value = dataGridView1.Columns[i].HeaderText;
                satır++;
                foreach (var kart in tariGelirListe.liste)
                {
                    sayfa.Cell(satır, 1).Value = kart.id;
                    sayfa.Cell(satır, 2).Value = kart.katagori;
                    sayfa.Cell(satır, 3).Value = kart.tur;
                    sayfa.Cell(satır, 4).Value = kart.tutar;
                    satır++;
                }
                excelDosyasi.SaveAs(dosyaKaydet.FileName);
                var liste = gelirListesi.liste.Find(liste => liste.tarih.Date == tarih.Date);
                if (liste == null)
                    gelirListesi.Ekle(tariGelirListe);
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
                        GelirSatiri kart = new GelirSatiri();
                        kart.katagori = sayfa.Cell(i + satir, 2).GetString();
                        if (decimal.TryParse(sayfa.Cell(i + satir, 4).GetString(), out decimal mik))
                            kart.tutar = mik;
                        kart.tur = sayfa.Cell(i + satir, 3).GetString();
                        tariGelirListe.Ekle(kart);
                        dataGridView1.Rows.Add(kart.id, kart.katagori, kart.tur, kart.tutar);
                        cmbSelected.Items.Add(kart.id);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ExvelleVeriAktar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ExcelldenVeriAlmaFunctions();
        }
    }
}
