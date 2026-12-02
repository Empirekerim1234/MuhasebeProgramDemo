using DemoMuhasebeProgram.Classes;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DemoMuhasebeProgram.UserControls
{
    public partial class CariOdemeIsleme : UserControl
    {
        private Kasalar kasaList;
        private CariList cariList;
        private CariHareket cariHareket;
        enum Mod
        {
            bos, yeni, secimYok, secimVar, kasaSecimiYok
        }
        void ModAyar(Mod mod)
        {
            switch (mod)
            {
                case Mod.kasaSecimiYok:
                    btnEdit.Enabled = false;
                    btnNew.Enabled = false;
                    dateTimePicker1.Enabled = false;
                    btnExcelledenVariAl.Enabled = false;
                    btnKaydet.Enabled = false;
                    panel7.Visible = false;
                    cmbSelect.Enabled = false;
                    cmbSelect.SelectedIndex = -1;
                    cmbSelect.Text = "";
                    comboBox1.Enabled = false;
                    comboBox1.SelectedIndex = -1;
                    comboBox1.Text = "";
                    textBox1.Enabled = false;
                    textBox1.Text = "";
                    btnOk.Enabled = false;
                    btnOk.Text = "";
                    break;
                case Mod.bos:
                    btnEdit.Enabled = true;
                    btnNew.Enabled = true;
                    dateTimePicker1.Enabled = true;
                    btnExcelledenVariAl.Enabled = true;
                    btnKaydet.Enabled = true;
                    panel7.Visible = false;
                    cmbSelect.Enabled = false;
                    cmbSelect.SelectedIndex = -1;
                    cmbSelect.Text = "";
                    comboBox1.Enabled = false;
                    comboBox1.SelectedIndex = -1;
                    comboBox1.Text = "";
                    textBox1.Enabled = false;
                    textBox1.Text = "";
                    btnOk.Enabled = false;
                    btnOk.Text = "";
                    break;
                case Mod.yeni:
                    btnEdit.Enabled = true;
                    btnNew.Enabled = true;
                    dateTimePicker1.Enabled = true;
                    btnExcelledenVariAl.Enabled = true;
                    btnKaydet.Enabled = true;
                    panel7.Visible = false;
                    cmbSelect.Enabled = false;
                    cmbSelect.SelectedIndex = -1;
                    cmbSelect.Text = "";
                    comboBox1.Enabled = true;
                    comboBox1.SelectedIndex = -1;
                    comboBox1.Text = "";
                    textBox1.Enabled = true;
                    textBox1.Text = "";
                    btnOk.Enabled = true;
                    btnOk.Text = "Ekle";
                    break;
                case Mod.secimYok:
                    btnEdit.Enabled = true;
                    btnNew.Enabled = true;
                    dateTimePicker1.Enabled = true;
                    btnExcelledenVariAl.Enabled = true;
                    btnKaydet.Enabled = true;
                    panel7.Visible = true;
                    cmbSelect.Enabled = true;
                    cmbSelect.SelectedIndex = -1;
                    cmbSelect.Text = "";
                    comboBox1.Enabled = false;
                    comboBox1.SelectedIndex = -1;
                    comboBox1.Text = "";
                    textBox1.Enabled = false;
                    textBox1.Text = "";
                    btnOk.Enabled = false;
                    btnOk.Text = "Güncelle";
                    break;
                case Mod.secimVar:
                    bool bulundi = false;
                    foreach (var cari in cariList.cariList)
                    {
                        if (cari != null)
                        {
                            var hareket = cari.CariHareketList.Find(hareket => cmbSelect.Text == hareket.cariHareketKod);
                            if (hareket != null)
                            {
                                cariHareket = hareket;
                                textBox1.Text = cariHareket.tutar.ToString();
                                comboBox1.Text = cari.GetName();
                                dateTimePicker1.Value = cariHareket.tarih;
                                bulundi = true;
                                break;
                            }
                        }
                    }
                    if (bulundi)
                    {
                        btnEdit.Enabled = true;
                        btnNew.Enabled = true;
                        dateTimePicker1.Enabled = true;
                        btnExcelledenVariAl.Enabled = true;
                        btnKaydet.Enabled = true;
                        panel7.Visible = true;
                        cmbSelect.Enabled = false;
                        comboBox1.Enabled = false;
                        textBox1.Enabled = true;
                        btnOk.Enabled = true;
                        btnOk.Text = "Güncelle";
                    }
                    else
                    {
                        ModAyar(Mod.secimYok);
                        MessageBox.Show("Bir Hata Oluştu!!!!");
                    }
                    break;
                default:
                    break;
            }
        }
        public CariOdemeIsleme(Kasalar lKasa, CariList lCari)
        {
            InitializeComponent();
            kasaList = lKasa;
            foreach (var kasa in kasaList.liste)
                cmbKasaSeleckt.Items.Add(kasa.name);
            cariList = lCari;
            foreach (var cari in cariList.cariList)
                comboBox1.Items.Add(cari.GetName());
            ModAyar(Mod.bos);
        }
        private void cmbKasaSeleckt_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            ModAyar(Mod.yeni);
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            ModAyar(Mod.secimYok);
        }
        private void cmbSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            ModAyar(Mod.secimVar);
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
        private void btnOk_Click(object sender, EventArgs e)
        {
            if (btnOk.Text == "Ekle")
            {
                string name = comboBox1.Text;
                string sTutar = textBox1.Text;
                var cari = cariList.cariList.Find(cari => cari.GetName() == name);
                if (cari != null && decimal.TryParse(sTutar, out decimal tutar))
                {
                    cariHareket = cari.CariHareketEkle(dateTimePicker1.Value.Date,tutar,cariHareketTur.ödeme);
                    dataGridView1.Rows.Add(cariHareket.cariHareketKod,dateTimePicker1.Value.Date,cari.GetName(),tutar);
                    cmbSelect.Items.Add(cariHareket.cariHareketKod);
                }
            }
            else if (btnOk.Text == "Güncelle")
            {
                string sTutar = textBox1.Text;
                if (decimal.TryParse(sTutar, out decimal tutar))
                {
                    var cari = cariList.cariList.Find(cari=>cari.GetName() ==comboBox1.Text);
                    if (cari != null)
                    {
                        cari.CariHareketTutarDuzeltme(cariHareket.tutar,tutar);
                        cariHareket.HareketValueSet(dateTimePicker1.Value.Date, tutar);
                        for(int i = 0; i< dataGridView1.Rows.Count;i++)
                        {
                            if (dataGridView1.Rows[i].Cells[0].Value.ToString() == cariHareket.cariHareketKod)
                            {
                                dataGridView1.Rows[i].SetValues(cariHareket.cariHareketKod,cariHareket.tarih,cari.GetName(),cariHareket.tutar);
                            }
                        }
                    }
                }
            }
        }
    }
}
