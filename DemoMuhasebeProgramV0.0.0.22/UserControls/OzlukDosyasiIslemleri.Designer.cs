namespace DemoMuhasebeProgram.UserControls
{
    partial class OzlukDosyasiIslemleri
    {
        /// <summary> 
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            adSoyad = new DataGridViewTextBoxColumn();
            durum = new DataGridViewTextBoxColumn();
            adliSicil = new DataGridViewTextBoxColumn();
            nufusKayit = new DataGridViewTextBoxColumn();
            kimlikFotokopisi = new DataGridViewTextBoxColumn();
            ikametgah = new DataGridViewTextBoxColumn();
            askerlik = new DataGridViewTextBoxColumn();
            sgk = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            button1 = new Button();
            label2 = new Label();
            label1 = new Label();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            button2 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1055, 626);
            panel1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, adSoyad, durum, adliSicil, nufusKayit, kimlikFotokopisi, ikametgah, askerlik, sgk });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(805, 626);
            dataGridView1.TabIndex = 1;
            // 
            // id
            // 
            id.HeaderText = "No";
            id.MinimumWidth = 6;
            id.Name = "id";
            id.Width = 125;
            // 
            // adSoyad
            // 
            adSoyad.HeaderText = "Ad Soyad";
            adSoyad.MinimumWidth = 6;
            adSoyad.Name = "adSoyad";
            adSoyad.Width = 125;
            // 
            // durum
            // 
            durum.HeaderText = "Durum";
            durum.MinimumWidth = 6;
            durum.Name = "durum";
            durum.Width = 125;
            // 
            // adliSicil
            // 
            adliSicil.HeaderText = "Adli Sicil";
            adliSicil.MinimumWidth = 6;
            adliSicil.Name = "adliSicil";
            adliSicil.Width = 125;
            // 
            // nufusKayit
            // 
            nufusKayit.HeaderText = "Nufus Kayıt";
            nufusKayit.MinimumWidth = 6;
            nufusKayit.Name = "nufusKayit";
            nufusKayit.Width = 125;
            // 
            // kimlikFotokopisi
            // 
            kimlikFotokopisi.HeaderText = "Kimlik Fotokopisi";
            kimlikFotokopisi.MinimumWidth = 6;
            kimlikFotokopisi.Name = "kimlikFotokopisi";
            kimlikFotokopisi.Width = 125;
            // 
            // ikametgah
            // 
            ikametgah.HeaderText = "İkametgah";
            ikametgah.MinimumWidth = 6;
            ikametgah.Name = "ikametgah";
            ikametgah.Width = 125;
            // 
            // askerlik
            // 
            askerlik.HeaderText = "Askerlik";
            askerlik.MinimumWidth = 6;
            askerlik.Name = "askerlik";
            askerlik.Width = 125;
            // 
            // sgk
            // 
            sgk.HeaderText = "SGK";
            sgk.MinimumWidth = 6;
            sgk.Name = "sgk";
            sgk.Width = 125;
            // 
            // panel2
            // 
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(comboBox2);
            panel2.Controls.Add(comboBox1);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(805, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(250, 626);
            panel2.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(96, 71);
            button1.Name = "button1";
            button1.Size = new Size(151, 29);
            button1.TabIndex = 4;
            button1.Text = "Belge Tanımla";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 40);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 3;
            label2.Text = "Dosya Türü";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 6);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 2;
            label1.Text = "Personel";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(96, 37);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 1;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(96, 3);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 0;
            // 
            // button2
            // 
            button2.Location = new Point(96, 106);
            button2.Name = "button2";
            button2.Size = new Size(151, 29);
            button2.TabIndex = 5;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // OzlukDosyasiIslemleri
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "OzlukDosyasiIslemleri";
            Size = new Size(1055, 626);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Button button1;
        private Label label2;
        private Label label1;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn adSoyad;
        private DataGridViewTextBoxColumn durum;
        private DataGridViewTextBoxColumn adliSicil;
        private DataGridViewTextBoxColumn nufusKayit;
        private DataGridViewTextBoxColumn kimlikFotokopisi;
        private DataGridViewTextBoxColumn ikametgah;
        private DataGridViewTextBoxColumn askerlik;
        private DataGridViewTextBoxColumn sgk;
        private Button button2;
    }
}
