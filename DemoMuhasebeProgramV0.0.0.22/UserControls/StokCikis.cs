using DemoMuhasebeProgram.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DemoMuhasebeProgram.UserControls
{
    public partial class StokCikis : UserControl
    {
        HammaddeList hammaddeList;
        public StokCikis(HammaddeList lHammadde)
        {
            InitializeComponent();
            hammaddeList = lHammadde;
            foreach (var hammadde in hammaddeList.hammaddeliste)
            {
                comboBox1.Items.Add(hammadde.name);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string name = comboBox1.Text;
            string sMiktar = textBox1.Text;
            if (decimal.TryParse(sMiktar, out decimal miktar))
            {
                var hammadde = hammaddeList.hammaddeliste.Find(hammadde => hammadde.name == name);
                if(hammadde != null)
                {
                    var hareket = hammadde.hareketListe.Find(hareket => hareket.tarih == dateTimePicker1.Value.Date && hareket.tur == stokHareketTur.cikis);
                    if(hareket == null)
                        hammadde.StokHareketEkle(stokHareketTur.cikis,dateTimePicker1.Value.Date,miktar);
                    else if(hareket != null)
                        hareket.miktar -= miktar;
                }
            }
        }
    }
}
