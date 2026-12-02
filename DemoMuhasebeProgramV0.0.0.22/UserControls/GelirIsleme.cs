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
        ExcellOlusturucu excell = new ExcellOlusturucu();
        GelirListesi gelirListesi;
        GelirKartleriLiset gelirKartleriLiset;
        tarihBazlıGelir tariGelirListe;
        GelirKartiKatagoriListesi gelirKartiKatagoriListesi;
        Kasalar kasaListesi;
        Kasa kasa;
        enum Mod
        {
            bos, yeni, secimYok, secimVar, kasaSecimiYok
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
                    btnOk.Enabled = false;
                    btnOk.Text = "";
                    btnNew.Enabled = false;
                    btnEdit.Enabled = false;
                    button1.Enabled = false;
                    button2.Enabled = false;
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
                    btnOk.Enabled = false;
                    btnOk.Text = "";
                    btnNew.Enabled = true;
                    btnEdit.Enabled = true;
                    button1.Enabled = true;
                    button2.Enabled = true;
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
                    btnOk.Enabled = true;
                    btnOk.Text = "Ekle";
                    btnNew.Enabled = true;
                    btnEdit.Enabled = true;
                    button1.Enabled = true;
                    button2.Enabled = true;
                    dtpTarih.Enabled = true;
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
                    btnNew.Enabled = true;
                    btnEdit.Enabled = true;
                    button1.Enabled = true;
                    button2.Enabled = true;
                    dtpTarih.Enabled = true;
                    break;
                case Mod.secimVar:
                    panel4.Visible = true;
                    cmbSelected.Enabled = false;
                    cmbKatagori.Enabled = true;
                    cmbTur.Enabled = true;
                    btnOk.Enabled = true;
                    var satiri = tariGelirListe.liste.Find(kart => kart.id.ToString() == cmbSelected.Text);
                    if (satiri != null)
                    {
                        cmbKatagori.Text = satiri.katagori;
                        cmbTur.Text = satiri.tur;
                        txtTutar.Text = satiri.tutar.ToString();
                        btnOk.Text = "Güncelle";
                    }
                    btnNew.Enabled = true;
                    btnEdit.Enabled = true;
                    button1.Enabled = true;
                    button2.Enabled = true;
                    dtpTarih.Enabled = true;
                    break;
            }
        }
        private void dtvDoldur()
        {
            if (cmbSelectKasa.SelectedIndex != -1)
            {
                dataGridView1.Rows.Clear();
                cmbSelected.Items.Clear();
                foreach (var kart in tariGelirListe.liste)
                {
                    dataGridView1.Rows.Add(kart.id, kart.katagori, kart.tur, kart.tutar);
                    cmbSelected.Items.Add(kart.id);
                }

            }
        }
        public GelirIsleme(GelirKartleriLiset gkl, GelirKartiKatagoriListesi gkkl, Kasalar lKasa)
        {
            InitializeComponent();
            ModAyar(Mod.kasaSecimiYok);
            gelirKartleriLiset = gkl;
            gelirKartiKatagoriListesi = gkkl;
            kasaListesi = lKasa;
            foreach (var kasa in kasaListesi.liste)
                cmbSelectKasa.Items.Add(kasa.name);
            foreach (var kart in gelirKartiKatagoriListesi.liste)
                cmbKatagori.Items.Add(kart.name);
            dtvDoldur();
        }
        private void SatirKaydet(string katagori, string tur, string tutar)
        {
            GelirSatiri ySatir = new GelirSatiri();
            if (decimal.TryParse(tutar, out decimal t))
                ySatir.tutar = t;
            ySatir.katagori = katagori;
            ySatir.tur = tur;
            tariGelirListe.Ekle(ySatir);
            dataGridView1.Rows.Add(ySatir.id, ySatir.katagori, ySatir.tur, ySatir.tutar);
            cmbSelected.Items.Add(ySatir.id);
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
                string tutar = txtTutar.Text;
                string katagori = cmbKatagori.Text;
                string tur = cmbTur.Text;
                SatirKaydet(katagori, tur, tutar);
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

        private void button2_Click(object sender, EventArgs e)
        {
            List<List<string>> okunanVeriler = excell.TabloOkuyucu(dataGridView1, 1);
            for (int i = 0; i < okunanVeriler.Count; i++)
            {
                List<string> okunanSatir = okunanVeriler[i];
                SatirKaydet(okunanSatir[1], okunanSatir[2], okunanSatir[3]);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (excell.TabloAktar("Gelir", dataGridView1, dtpTarih.Value.Date, kasa.name, 1))
            {
                var kart = gelirListesi.liste.Find(x => x.tarih.Date == dtpTarih.Value.Date);
                if (kart == null)
                    gelirListesi.Ekle(tariGelirListe);
            }
        }
        private void cmbSelectKasa_SelectedIndexChanged(object sender, EventArgs e)
        {
            var kart = kasaListesi.liste.Find(kart => kart.name == cmbSelectKasa.Text);
            if (kart != null)
            {
                kasa = kart;
                gelirListesi = kart.GelirListesi;
                ModAyar(Mod.bos);
                dtpTarih_ValueChanged(sender, e);
            }
            else
                ModAyar(Mod.kasaSecimiYok);
        }

        private void cmbSelected_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelected.SelectedIndex != -1)
                ModAyar(Mod.secimVar);
        }
    }
}
