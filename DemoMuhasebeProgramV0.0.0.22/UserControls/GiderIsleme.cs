using ClosedXML.Excel;
using DemoMuhasebeProgram.Classes;
using DemoMuhasebeProgram.YardımcıClass;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DemoMuhasebeProgram.UserControls
{
    public partial class GiderIsleme : UserControl
    {
        ExcellOlusturucu excell = new ExcellOlusturucu();
        FormOlusturucu formOlusturucu;
        GiderKarlariListe giderKarlari;
        TarihselGiderListesi tarihselGiderListe = new TarihselGiderListesi();
        giderListesi giderListesi;
        Kasalar KasaListe;
        enum Mod
        {
            kasaSecimiYapilmadi,bos, yeni, secimYok, secimVar
        }
        void ModAyar(Mod mod)
        {
            switch (mod)
            {
                case Mod.kasaSecimiYapilmadi:
                    cmbName.Enabled = false;
                    textBox1.Enabled = false;
                    textBox2.Enabled = false;
                    cmbName.SelectedIndex = -1;
                    textBox1.Text = "";
                    textBox2.Text = "";
                    cmbName.Text = "";
                    btnOk.Enabled = false;
                    btnOk.Text = "";
                    panel5.Visible = false;
                    btnDuzenle.Enabled = false;
                    btnNewGiris.Enabled = false;
                    dtpTarih.Enabled = false;
                    button1.Enabled = false;
                    button2.Enabled = false;
                    break;
                case Mod.bos:
                    cmbName.Enabled = false;
                    textBox1.Enabled = false;
                    textBox2.Enabled = false;
                    cmbName.SelectedIndex = -1;
                    textBox1.Text = "";
                    textBox2.Text = "";
                    cmbName.Text = "";
                    btnOk.Enabled = false;
                    btnOk.Text = "";
                    panel5.Visible = false;
                    btnDuzenle.Enabled = true;
                    btnNewGiris.Enabled = true;
                    dtpTarih.Enabled = true;
                    button1.Enabled = true;
                    button2.Enabled = true;
                    break;
                case Mod.yeni:
                    cmbName.Enabled = true;
                    textBox1.Enabled = true;
                    textBox2.Enabled = true;
                    textBox1.Text = "";
                    textBox2.Text = "";
                    cmbName.Text = "";
                    btnOk.Enabled = true;
                    btnOk.Text = "Ekle";
                    panel5.Visible = false;
                    btnDuzenle.Enabled = true;
                    btnNewGiris.Enabled = true;
                    dtpTarih.Enabled = true;
                    button1.Enabled = true;
                    button2.Enabled = true;
                    break;
                case Mod.secimYok:
                    cmbName.Enabled = true;
                    textBox1.Enabled = true;
                    textBox2.Enabled = true;
                    textBox1.Text = "";
                    textBox2.Text = "";
                    cmbName.Text = "";
                    btnOk.Enabled = true;
                    btnOk.Text = "Güncelle";
                    panel5.Visible = true;
                    btnDuzenle.Enabled = true;
                    btnNewGiris.Enabled = true;
                    dtpTarih.Enabled = true;
                    button1.Enabled = true;
                    button2.Enabled = true;
                    break;
                case Mod.secimVar:
                    cmbName.Enabled = true;
                    textBox1.Enabled = true;
                    textBox2.Enabled = true;
                    btnOk.Enabled = true;
                    btnOk.Text = "Güncelle";
                    panel5.Visible = true;
                    btnDuzenle.Enabled = true;
                    btnNewGiris.Enabled = true;
                    dtpTarih.Enabled = true;
                    button1.Enabled = true;
                    button2.Enabled = true;
                    break;
            }
        }
        private void KasaSecimiYap()
        {
            var kasa = KasaListe.liste.Find(kasa => kasa.name == cmbKasaSecim.Text);
            if (kasa != null)
            {
                giderListesi = kasa.giderListesi;
                ModAyar(Mod.bos);
                dgvAbdCmbDoldur();
            }
            else
                ModAyar(Mod.kasaSecimiYapilmadi);
        }
        void dgvAbdCmbDoldur()
        {
            dataGridView1.Rows.Clear();
            cmbSelect.Items.Clear();
            var kasa = (KasaListe.liste.Find(kasa => kasa.name == cmbKasaSecim.Text));
            if (kasa == null)
                return;
            int index = giderListesi.liste.FindIndex(liste => liste.tarih.Date == dtpTarih.Value.Date);
            if (index == -1)
            {
                TarihselGiderListesi tarihselGiderListesi = new TarihselGiderListesi();
                tarihselGiderListe = tarihselGiderListesi;
            }
            else
            {
                tarihselGiderListe = giderListesi.liste[index];
                foreach (var kart in tarihselGiderListe.satirs)
                {
                    dataGridView1.Rows.Add(kart.id, kart.name, kart.katagori, kart.tutar, kart.aciklama);
                    cmbSelect.Items.Add(kart.id);
                }
            }
        }
        public GiderIsleme(GiderKarlariListe gListe, Kasalar lKasa)
        {
            InitializeComponent();
            FormOlusturucu fOlustur = new FormOlusturucu();
            formOlusturucu = fOlustur;
            giderKarlari = gListe;
            KasaListe = lKasa;
            foreach(var kart in KasaListe.liste) cmbKasaSecim.Items.Add(kart.name);
            foreach (var kart in giderKarlari.liste) cmbName.Items.Add(kart.Name);
            KasaSecimiYap();
        }
        private void btnNewGiris_Click(object sender, EventArgs e) { ModAyar(Mod.yeni); }
        private void btnDuzenle_Click(object sender, EventArgs e) { ModAyar(Mod.secimYok);}
        private void btnOk_Click(object sender, EventArgs e)
        {
            if (btnOk.Text == "Ekle")
            {
                bool eklemeBasarili = true;
                string name = cmbName.Text;
                string katagori = "";
                var giderKarti = giderKarlari.liste.Find(kart => kart.Name == name);
                if (giderKarti != null)
                    katagori = giderKarti.Katagori;
                string tutar = textBox1.Text;
                string aciklama = textBox2.Text;
                
                if (katagori == "" || name == "")
                    eklemeBasarili = false;
                if (eklemeBasarili)
                    YeniSatirKayit(name,katagori,tutar,aciklama);
                else
                    MessageBox.Show("ad veya id veya katagori boş olamaz");
            }
            else if (btnOk.Text == "Güncelle")
            {
                GiderSatiri satir = new GiderSatiri();
                int satirIndex = tarihselGiderListe.satirs.FindIndex(giderSatiri => giderSatiri.id.ToString() == cmbSelect.Text.ToString());
                if (satirIndex == -1)
                    return;
                satir.name = cmbName.Text;
                var giderKarti = giderKarlari.liste.Find(kart => kart.Name == satir.name);
                if (giderKarti != null)
                    satir.katagori = giderKarti.Katagori;
                if (decimal.TryParse(textBox1.Text, out decimal t))
                    satir.tutar = t;
                satir.aciklama = textBox2.Text;
                satir.id = tarihselGiderListe.satirs[satirIndex].id;
                if (satir.name != "" && satir.katagori != "" && satir.tutar != -1 && satir.id != -1)
                {
                    tarihselGiderListe.satirs[satirIndex] = satir;
                    dataGridView1.Rows[satirIndex].SetValues(satir.id,satir.name,satir.katagori,satir.tutar,satir.aciklama);
                }
            }
        }
        private void cmbSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelect.SelectedIndex != -1)
            {
                ModAyar(Mod.secimVar);
                var satir = tarihselGiderListe.satirs.Find(satir => satir.id.ToString() == cmbSelect.Text);
                if (satir != null)
                {
                    cmbSelect.Enabled = false;
                    cmbName.Text = satir.name;
                    textBox1.Text = satir.tutar.ToString();
                    textBox2.Text = satir.aciklama;
                }
            }
        }
        void YeniSatirKayit(string name,string katagori,string tutar,string aciklama)
        {
            GiderSatiri yeniSatir = new GiderSatiri();
            yeniSatir.name = name;
            yeniSatir.katagori = katagori;
            if (decimal.TryParse(tutar, out decimal t))
                yeniSatir.tutar = t;
            yeniSatir.aciklama = aciklama;
            tarihselGiderListe.tarihselGiderListesineEkele(yeniSatir);
            dataGridView1.Rows.Add(yeniSatir.id, yeniSatir.name, yeniSatir.katagori, yeniSatir.tutar, yeniSatir.aciklama);
            cmbSelect.Items.Add(yeniSatir.id);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            List<List<string>> eklenecekVeriListe = excell.TabloOkuyucu(dataGridView1,1);
            for (int i = 0; i < eklenecekVeriListe.Count; i++)
            {
                List<string> veri = eklenecekVeriListe[i];
                YeniSatirKayit(veri[1], veri[2], veri[3], veri[4]);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            DateTime tarih = dtpTarih.Value;
            string kasaAdı = cmbKasaSecim.Text;
            
            if (excell.TabloAktar("Gider",dataGridView1,tarih,kasaAdı,1))
            {
                tarihselGiderListe.tarih = dtpTarih.Value;
                int index = giderListesi.liste.FindIndex(gider => gider.tarih.Date == tarih.Date);
                if (index == -1)
                    giderListesi.GiderListesineEkle(tarihselGiderListe);
                else
                    giderListesi.liste[index] = tarihselGiderListe;
            }
        }
        private void dtpTarih_ValueChanged(object sender, EventArgs e) {dgvAbdCmbDoldur();}
        private void cmbKasaSecim_SelectedIndexChanged(object sender, EventArgs e) { KasaSecimiYap();}
    }
}
