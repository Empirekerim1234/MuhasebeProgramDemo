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
    public partial class SatisIslemleri : UserControl
    {
        private ExcellOlusturucu excell;
        private SatisListe satisListe;
        private SatisUrunListe satisKartlari;
        private Kasalar kasaListe;
        private Kasa kasa;
        private TarihselSatisListe tarihselSatisListe = new TarihselSatisListe();
        enum Mod
        {
            bos, yeni, secimVar, SecimYok,kasaSecimiYok
        }
        private void ModAyar(Mod mod)
        {
            switch (mod)
            {
                case Mod.kasaSecimiYok:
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
                    button1.Enabled = false;
                    button2.Enabled = false;
                    btnEdit.Enabled = false;
                    btnNew.Enabled = false;
                    dtpTarih.Enabled = false;
                    break;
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
                    button1.Enabled = true;
                    button2.Enabled = true;
                    btnEdit.Enabled = true;
                    btnNew.Enabled = true;
                    dtpTarih.Enabled = true;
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
                    button1.Enabled = true;
                    button2.Enabled = true;
                    btnEdit.Enabled = true;
                    btnNew.Enabled = true;
                    dtpTarih.Enabled = true;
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
                    button1.Enabled = true;
                    button2.Enabled = true;
                    btnEdit.Enabled = true;
                    btnNew.Enabled = true;
                    dtpTarih.Enabled = true;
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
                    button1.Enabled = true;
                    button2.Enabled = true;
                    btnEdit.Enabled = true;
                    btnNew.Enabled = true;
                    dtpTarih.Enabled = true;
                    break;
            }
        }
        void dvgDoldur()
        {
            dataGridView1.Rows.Clear();
            cmbSelected.Items.Clear();
            if (cmbKasaSelecked.SelectedIndex != -1)
            {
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
        }
        private void YeniKayitEklar(string katagori, string name, string adet)
        {
            SatisSatiri ySatir = new SatisSatiri();
            if (decimal.TryParse(adet, out decimal a))
                ySatir.adet = a;
            ySatir.katagori = katagori;
            ySatir.name = name;
            tarihselSatisListe.Ekle(ySatir);
            dataGridView1.Rows.Add(ySatir.id, ySatir.katagori, ySatir.name, ySatir.adet);
            cmbSelected.Items.Add(ySatir.id);
        }
        public SatisIslemleri(Kasalar lKasa, SatisUrunListe skart)
        {
            InitializeComponent();
            satisKartlari = skart;
            kasaListe = lKasa;
            excell = new ExcellOlusturucu();
            ModAyar(Mod.kasaSecimiYok);
            HashSet<string> katagoriListe = new HashSet<string>();
            foreach (var kart in kasaListe.liste)
                cmbKasaSelecked.Items.Add(kart.name);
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
                string name = cmbTur.Text;
                string katagori = cmbKatagori.Text;
                string adet = txtAdet.Text;
                YeniKayitEklar(katagori,name,adet);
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
            if (excell.TabloAktar("SatışListesi", dataGridView1, dtpTarih.Value.Date, kasa.name, 1))
            {
                var kart = satisListe.liste.Find(x => x.tarih.Date == dtpTarih.Value.Date);
                if (kart == null)
                    satisListe.Ekle(tarihselSatisListe);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            List<List<string>> okunanVeriler = excell.TabloOkuyucu(dataGridView1,1);
            foreach (var okunanSatir in okunanVeriler)
            {
                string katagori = okunanSatir[1];
                string name = okunanSatir[2];
                string adet = okunanSatir[3];
                YeniKayitEklar(katagori,name,adet);
            }
        }
        private void cmbKasaSelecked_SelectedIndexChanged(object sender, EventArgs e)
        {
            var kasa = kasaListe.liste.Find(kasa=>kasa.name == cmbKasaSelecked.Text);
            if (kasa != null)
            {
                this.kasa = kasa;
                satisListe = kasa.satisListe;
                ModAyar(Mod.bos);
                dtpTarih_ValueChanged(sender, e);
            }
            else
            {
                ModAyar(Mod.kasaSecimiYok);
                dvgDoldur();
            }
            
        }
    }
}
