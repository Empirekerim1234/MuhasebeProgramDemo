using ClosedXML.Excel;
using DemoMuhasebeProgram.Classes;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DemoMuhasebeProgram.UserControls
{
    public partial class PersonelGiderIsleme : UserControl
    {
        ExcellOlusturucu excell;
        PersonelListe personelListe;
        PersonelGiderSatirii PGsatiri;
        TarihBazlıPersonelGider TarihBPG;
        PersonelGiderListesi pgList;
        Kasalar kasaListesi;
        Kasa kasa = new Kasa();
        enum Mod
        {
            bos, yeni, secimYok, secimVar, seçiliKasaYok
        }
        private void ModAyar(Mod mod)
        {
            switch (mod)
            {
                case Mod.seçiliKasaYok:
                    cmbName.Enabled = false;
                    cmbName.SelectedIndex = -1;
                    cmbName.Text = "";
                    cmbSelected.Enabled = false;
                    cmbSelected.SelectedIndex = -1;
                    cmbSelected.Text = "";
                    cmbTur.Enabled = false;
                    cmbTur.SelectedIndex = -1;
                    cmbTur.Text = "";
                    btnOk.Enabled = false;
                    btnOk.Text = "";
                    panel4.Visible = false;
                    btnEdit.Enabled = false;
                    btnNew.Enabled = false;
                    btnExceldenVeriAl.Enabled = false;
                    btnKaydet.Enabled = false;
                    dtpTarih.Enabled = false;
                    break;
                case Mod.bos:
                    cmbName.Enabled = false;
                    cmbName.SelectedIndex = -1;
                    cmbName.Text = "";
                    cmbSelected.Enabled = false;
                    cmbSelected.SelectedIndex = -1;
                    cmbSelected.Text = "";
                    cmbTur.Enabled = false;
                    cmbTur.SelectedIndex = -1;
                    cmbTur.Text = "";
                    btnOk.Enabled = false;
                    btnOk.Text = "";
                    panel4.Visible = false;
                    btnEdit.Enabled = true;
                    btnNew.Enabled = true;
                    btnExceldenVeriAl.Enabled = true;
                    btnKaydet.Enabled = true;
                    dtpTarih.Enabled = true;
                    break;
                case Mod.yeni:
                    cmbName.Enabled = true;
                    cmbName.SelectedIndex = -1;
                    cmbName.Text = "";
                    cmbSelected.Enabled = false;
                    cmbSelected.SelectedIndex = -1;
                    cmbSelected.Text = "";
                    cmbTur.Enabled = true;
                    cmbTur.SelectedIndex = -1;
                    cmbTur.Text = "";
                    btnOk.Enabled = true;
                    btnOk.Text = "Ekle";
                    panel4.Visible = true;
                    btnEdit.Enabled = true;
                    btnNew.Enabled = true;
                    btnExceldenVeriAl.Enabled = true;
                    btnKaydet.Enabled = true;
                    dtpTarih.Enabled = true;
                    break;
                case Mod.secimYok:
                    cmbName.Enabled = false;
                    cmbName.SelectedIndex = -1;
                    cmbName.Text = "";
                    cmbSelected.Enabled = true;
                    cmbSelected.SelectedIndex = -1;
                    cmbSelected.Text = "";
                    cmbTur.Enabled = false;
                    cmbTur.SelectedIndex = -1;
                    cmbTur.Text = "";
                    btnOk.Enabled = false;
                    btnOk.Text = "Güncelle";
                    panel4.Visible = true;
                    btnEdit.Enabled = true;
                    btnNew.Enabled = true;
                    btnExceldenVeriAl.Enabled = true;
                    btnKaydet.Enabled = true;
                    dtpTarih.Enabled = true;
                    break;
                case Mod.secimVar:
                    var satiri = TarihBPG.satirs.Find(kart => kart.id.ToString() == cmbSelected.Text);
                    if (satiri != null)
                    {
                        PGsatiri = satiri;
                        cmbName.Enabled = true;
                        cmbSelected.Enabled = true;
                        cmbTur.Enabled = true;
                        btnOk.Enabled = true;
                        btnOk.Text = "Güncelle";
                        panel4.Visible = true;
                        cmbName.Text = PGsatiri.PersonelName;
                        cmbTur.Text = PGsatiri.Tur;
                        txtTutar.Text = PGsatiri.fiyat.ToString();
                    }
                    else
                    { MessageBox.Show("Bir Hata Oluştu"); }
                    break;
                default:
                    break;
            }
        }
        private void Doldur()
        {
            dataGridView1.Rows.Clear();
            cmbSelected.Items.Clear();
            if (cmbKasaSelect.SelectedIndex != -1)
            {
                foreach (var kart in TarihBPG.satirs)
                {
                    dataGridView1.Rows.Add(kart.id, kart.PersonelName, kart.Tur, kart.fiyat);
                    cmbSelected.Items.Add(kart.id);
                }
            }
        }
        private void YeniPersonelGiderEkle(string name, string tur, string fiyat)
        {
            PersonelGiderSatirii ySatir = new PersonelGiderSatirii();
            if (decimal.TryParse(fiyat, out decimal t))
                ySatir.fiyat = t;
            ySatir.PersonelName = name;
            ySatir.Tur = tur;
            TarihBPG.SatirEkle(ySatir);
            dataGridView1.Rows.Add(ySatir.id, ySatir.PersonelName, ySatir.Tur, ySatir.fiyat);
            cmbSelected.Items.Add(ySatir.id);
        }
        public PersonelGiderIsleme(PersonelListe lPersonel, Kasalar lKasa)
        {
            InitializeComponent();
            personelListe = lPersonel;
            kasaListesi = lKasa;
            excell = new ExcellOlusturucu();
            ModAyar(Mod.seçiliKasaYok);
            foreach (var kasa in kasaListesi.liste)
                cmbKasaSelect.Items.Add(kasa.name);
            foreach (var kart in personelListe.personels)
                cmbName.Items.Add(kart.name);
            Doldur();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ModAyar(Mod.yeni);
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            ModAyar(Mod.secimYok);
        }
        private void cmbSelected_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbSelected.SelectedIndex != -1)
                ModAyar(Mod.secimVar);
        }
        private void btnOk_Click(object sender, EventArgs e)
        {
            if (btnOk.Text == "Ekle")
            {
                string name = cmbName.Text;
                string tur = cmbTur.Text;
                string tutar = txtTutar.Text;
                YeniPersonelGiderEkle(name,tur,tutar);
            }
            else if (btnOk.Text == "Güncelle")
            {
                var editSatir = TarihBPG.satirs.Find(kart => cmbSelected.Text.ToString() == kart.id.ToString());
                if (editSatir != null)
                {
                    editSatir.PersonelName = cmbName.Text;
                    editSatir.Tur = cmbTur.Text;
                    if (decimal.TryParse(txtTutar.Text, out decimal t))
                        editSatir.fiyat = t;
                    dataGridView1.Rows[editSatir.id].SetValues(editSatir.id, editSatir.PersonelName, editSatir.Tur, editSatir.fiyat);
                }
            }
        }
        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            var tarihBazlıPersonel = pgList.liste.Find(kart => kart.tarih.Date == dtpTarih.Value.Date);
            if (tarihBazlıPersonel != null)
            {
                TarihBPG = tarihBazlıPersonel;
            }
            else
            {
                TarihBPG = new TarihBazlıPersonelGider();
            }
            Doldur();
        }
        private void cmbKasaSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbKasaSelect.SelectedIndex != -1)
            {
                kasa = kasaListesi.liste.Find(kasa => kasa.name == cmbKasaSelect.Text);
                if (kasa != null)
                {
                    pgList = kasa.personelgiderlistesi;
                    var tpGider = pgList.liste.Find(kart => kart.tarih.Date == dtpTarih.Value.Date);
                    if (tpGider != null)
                        TarihBPG = tpGider;
                    else
                        TarihBPG = new TarihBazlıPersonelGider();
                    ModAyar(Mod.bos);
                    Doldur();
                }
                else {
                    ModAyar(Mod.seçiliKasaYok);
                    Doldur();
                } 
            }
        }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (excell.TabloAktar("PersonelGider", dataGridView1,dtpTarih.Value.Date, kasa.name, 1))
            {
                var kart = pgList.liste.Find(x => x.tarih.Date == dtpTarih.Value.Date);
                if (kart == null)
                {
                    TarihBPG.tarih = dtpTarih.Value.Date;
                    pgList.PersonelGiderListesineEkle(TarihBPG);
                }
            }
        }
        private void btnExceldenVeriAl_Click(object sender, EventArgs e)
        {
            List<List<string>> okunanVeriler = excell.TabloOkuyucu(dataGridView1,1);
            foreach (var okunanSatir in okunanVeriler)
            {
                string name= okunanSatir[1];
                string tur = okunanSatir[2];
                string tutar = okunanSatir[3];
                YeniPersonelGiderEkle(name,tur,tutar);
            }
        }
    }
}
