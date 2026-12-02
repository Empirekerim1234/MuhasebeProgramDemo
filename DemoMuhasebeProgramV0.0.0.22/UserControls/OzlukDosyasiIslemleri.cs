using DemoMuhasebeProgram.Classes;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;

namespace DemoMuhasebeProgram.UserControls
{
    public partial class OzlukDosyasiIslemleri : UserControl
    {
        private PersonelListe personelListe;
        private string varYok(Belge belge)
        {
            if (belge.varMi)
                return "VAR";
            return "YOK";
        }
        public OzlukDosyasiIslemleri(PersonelListe lPersonel)
        {
            InitializeComponent();
            personelListe = lPersonel;
            foreach (var kart in personelListe.personels)
            {
                string durum = "Pasif";
                string adliSicil = varYok(kart.dosya.adliSicil);
                string nufusKayit = varYok(kart.dosya.nufusKayit);
                string kimlikFotokopisi = varYok(kart.dosya.kimlikFotokopisi);
                string ikametgah = varYok(kart.dosya.ikametgah);
                string askerlik = varYok(kart.dosya.askerlik);
                string sgk = varYok(kart.dosya.skg);
                comboBox1.Items.Add(kart.name + ' ' + kart.lastName);
                if (kart.durum == true)
                    durum = "Aktif";
                dataGridView1.Rows.Add(kart.kod, kart.name + ' ' + kart.lastName, durum, adliSicil, nufusKayit, kimlikFotokopisi, ikametgah, askerlik, sgk);
            }
            comboBox2.Items.Add("adli Sicil");
            comboBox2.Items.Add("nufus Kayit");
            comboBox2.Items.Add("kimlikFotokopisi");
            comboBox2.Items.Add("ikametgah");
            comboBox2.Items.Add("askerlik");
            comboBox2.Items.Add("skg");
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Personel Ve Belge Türü Seçiniz.");
                return;
            }
                OpenFileDialog dosyaKonum = new OpenFileDialog();
            dosyaKonum.Title = "Belge Seçin";
            dosyaKonum.Filter = "Tüm Dosyalar (*.*)|*.*|MetinDosyaları (*.txt)|*.txt";
            var personel = personelListe.personels.Find(personel => personel.name + ' ' + personel.lastName == comboBox1.Text);
            if (dosyaKonum.ShowDialog() == DialogResult.OK && personel != null)
            {
                Belge yeniBelge = new Belge();
                if (comboBox2.SelectedIndex == 0)
                    yeniBelge = personel.dosya.adliSicil;
                else if (comboBox2.SelectedIndex == 1)
                    yeniBelge = personel.dosya.nufusKayit;
                else if (comboBox2.SelectedIndex == 2)
                    yeniBelge = personel.dosya.kimlikFotokopisi;
                else if (comboBox2.SelectedIndex == 3)
                    yeniBelge = personel.dosya.ikametgah;
                else if (comboBox2.SelectedIndex == 4)
                    yeniBelge = personel.dosya.askerlik;
                else if (comboBox2.SelectedIndex == 5)
                    yeniBelge = personel.dosya.skg;
                yeniBelge.konum = dosyaKonum.FileName;
                yeniBelge.varMi = true;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (personel.kod.ToString() == dataGridView1.Rows[i].Cells[0].Value.ToString())
                    {
                        string durum = "Pasif";
                        string adliSicil = varYok(personel.dosya.adliSicil);
                        string nufusKayit = varYok(personel.dosya.nufusKayit);
                        string kimlikFotokopisi = varYok(personel.dosya.kimlikFotokopisi);
                        string ikametgah = varYok(personel.dosya.ikametgah);
                        string askerlik = varYok(personel.dosya.askerlik);
                        string sgk = varYok(personel.dosya.skg);
                        if (personel.durum == true)
                            durum = "Aktif";
                        dataGridView1.Rows[i].SetValues(personel.kod, personel.name + ' ' + personel.lastName, durum, adliSicil, nufusKayit, kimlikFotokopisi, ikametgah, askerlik, sgk);
                        break;
                    }
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var personel = personelListe.personels.Find(personel => personel.name + ' ' + personel.lastName == comboBox1.Text);
            if (personel != null && comboBox2.SelectedIndex != -1)
            {
                Belge yeniBelge = new Belge();
                if (comboBox2.SelectedIndex == 0)
                    yeniBelge = personel.dosya.adliSicil;
                else if (comboBox2.SelectedIndex == 1)
                    yeniBelge = personel.dosya.nufusKayit;
                else if (comboBox2.SelectedIndex == 2)
                    yeniBelge = personel.dosya.kimlikFotokopisi;
                else if (comboBox2.SelectedIndex == 3)
                    yeniBelge = personel.dosya.ikametgah;
                else if (comboBox2.SelectedIndex == 4)
                    yeniBelge = personel.dosya.askerlik;
                else if (comboBox2.SelectedIndex == 5)
                    yeniBelge = personel.dosya.skg;
                if (File.Exists(yeniBelge.konum))
                    MessageBox.Show("Dosya Var");
                else 
                    MessageBox.Show("Dosya yok");
            }
        }
    }
}
