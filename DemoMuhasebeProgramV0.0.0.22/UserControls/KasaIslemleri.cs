using DemoMuhasebeProgram.Classes;
using DemoMuhasebeProgram.YardımcıClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DemoMuhasebeProgram.UserControls
{
    public partial class KasaIslemleri : UserControl
    {
        FormOlusturucu formOlusturucu;
        Kasalar kasaListe;
        public KasaIslemleri(Kasalar Lkasa)
        {
            InitializeComponent();
            formOlusturucu = new FormOlusturucu();
            kasaListe = Lkasa;
        }

        private void btnKasaEkle_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            Form form = formOlusturucu.YeniFormAc("Kasa Kayıt", 300, 200, false, FormWindowState.Normal, FormStartPosition.CenterScreen);
            form.FormClosed += (e, s) => { this.Enabled = true; };
            Panel mainPanel = formOlusturucu.PanelOlustur(form, "mainPanel", DockStyle.Fill, false);
            TextBox txtKasaAd = formOlusturucu.txtOlustur(mainPanel, "txtKasaAd", 150, 30, DockStyle.None);
            Label lbKasaAd = formOlusturucu.LableOlusturucu("lbKasaAd", "Kasa Adı");
            mainPanel.Controls.Add(lbKasaAd);
            int startPsisionX = mainPanel.ClientSize.Width;
            startPsisionX -= txtKasaAd.Size.Width + lbKasaAd.Size.Width;
            startPsisionX = startPsisionX / 2;
            lbKasaAd.Location = new Point(startPsisionX, 7);
            startPsisionX += lbKasaAd.Size.Width;
            txtKasaAd.Location = new Point(lbKasaAd.Right - 25, 5);
            int startPosisionY = txtKasaAd.Location.Y + txtKasaAd.Size.Height;
            startPsisionX = mainPanel.ClientSize.Width;
            Button btnKaydet = formOlusturucu.ButtonOlustur(mainPanel, "btnKaydet", "Kaydet", mainPanel.Width / 3, 30, DockStyle.None);
            Button btnIptal = formOlusturucu.ButtonOlustur(mainPanel, "btnIptal", "İptal", mainPanel.Width / 3, 30, DockStyle.None);
            startPsisionX -= btnKaydet.Size.Width + btnIptal.Size.Width;
            startPsisionX = startPsisionX / 2;
            startPosisionY += 60;
            btnIptal.Location = new Point(startPsisionX, startPosisionY);
            startPsisionX += btnIptal.Size.Width + 5;
            btnKaydet.Location = new Point(startPsisionX, startPosisionY);
            btnIptal.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show("İptal Etmek İstediğinize Eminmisiniz?", "İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (sonuc == DialogResult.Yes)
                    form.Close();
            };
            btnKaydet.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show("Kaydetmek İstediğinize Eminmisiniz?", "Kaydıt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (sonuc == DialogResult.Yes)
                {
                    Kasa yeniKasa = new Kasa();
                    yeniKasa.name = txtKasaAd.Text;
                    kasaListe.Ekle(yeniKasa);
                    dataGridView1.Rows.Add(yeniKasa.id,yeniKasa.name,0,0,0);
                    comboBox1.Items.Add(yeniKasa.id);
                    form.Close();
                }
            };
            form.Show();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            Form form = formOlusturucu.YeniFormAc("Kasa Düzenle", 300, 200, false, FormWindowState.Normal, FormStartPosition.CenterScreen);
            form.FormClosed += (e, s) => { this.Enabled = true; };
            Panel mainPanel = formOlusturucu.PanelOlustur(form, "mainPanel", DockStyle.Fill, false);
            TextBox txtKasaAd = formOlusturucu.txtOlustur(mainPanel, "txtKasaAd", 150, 30, DockStyle.None);
            Label lbKasaAd = formOlusturucu.LableOlusturucu("lbKasaAd", "Kasa Adı");
            mainPanel.Controls.Add(lbKasaAd);
            int startPsisionX = mainPanel.ClientSize.Width;
            startPsisionX -= txtKasaAd.Size.Width + lbKasaAd.Size.Width;
            startPsisionX = startPsisionX / 2;
            lbKasaAd.Location = new Point(startPsisionX, 7);
            startPsisionX += lbKasaAd.Size.Width;
            txtKasaAd.Location = new Point(lbKasaAd.Right - 25, 5);
            int startPosisionY = txtKasaAd.Location.Y + txtKasaAd.Size.Height;
            startPsisionX = mainPanel.ClientSize.Width;
            Button btnKaydet = formOlusturucu.ButtonOlustur(mainPanel, "btnKaydet", "Kaydet", mainPanel.Width / 3, 30, DockStyle.None);
            Button btnIptal = formOlusturucu.ButtonOlustur(mainPanel, "btnIptal", "İptal", mainPanel.Width / 3, 30, DockStyle.None);
            startPsisionX -= btnKaydet.Size.Width + btnIptal.Size.Width;
            startPsisionX = startPsisionX / 2;
            startPosisionY += 60;
            btnIptal.Location = new Point(startPsisionX, startPosisionY);
            startPsisionX += btnIptal.Size.Width + 5;
            btnKaydet.Location = new Point(startPsisionX, startPosisionY);
            btnIptal.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show("İptal Etmek İstediğinize Eminmisiniz?", "İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (sonuc == DialogResult.Yes)
                    form.Close();
            };
            btnKaydet.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show("Kaydetmek İstediğinize Eminmisiniz?", "Kaydıt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (sonuc == DialogResult.Yes)
                {
                    var kart = kasaListe.liste.Find(kart => kart.id.ToString() == comboBox1.Text);
                    if (kart != null)
                    {
                        kart.name = txtKasaAd.Text;
                        dataGridView1.Rows[kart.id].SetValues(kart.id,kart.name);
                    }
                    form.Close();
                }
            };
            form.Show();
        }
    }
}
