namespace DemoMuhasebeProgram.UserControls
{
    partial class CariOdemeIsleme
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
            panel2 = new Panel();
            panel6 = new Panel();
            btnKaydet = new Button();
            btnExcelledenVariAl = new Button();
            panel5 = new Panel();
            btnOk = new Button();
            label3 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            comboBox1 = new ComboBox();
            panel7 = new Panel();
            label4 = new Label();
            cmbSelect = new ComboBox();
            panel4 = new Panel();
            btnNew = new Button();
            btnEdit = new Button();
            panel3 = new Panel();
            label1 = new Label();
            cmbKasaSeleckt = new ComboBox();
            dataGridView1 = new DataGridView();
            No = new DataGridViewTextBoxColumn();
            Tarih = new DataGridViewTextBoxColumn();
            CariUnvan = new DataGridViewTextBoxColumn();
            Tutar = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel7.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1227, 615);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(panel7);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(928, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(299, 615);
            panel2.TabIndex = 0;
            // 
            // panel6
            // 
            panel6.AutoSize = true;
            panel6.Controls.Add(btnKaydet);
            panel6.Controls.Add(btnExcelledenVariAl);
            panel6.Dock = DockStyle.Bottom;
            panel6.Location = new Point(0, 557);
            panel6.Name = "panel6";
            panel6.Size = new Size(299, 58);
            panel6.TabIndex = 3;
            // 
            // btnKaydet
            // 
            btnKaydet.Dock = DockStyle.Bottom;
            btnKaydet.Location = new Point(0, 0);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(299, 29);
            btnKaydet.TabIndex = 1;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // btnExcelledenVariAl
            // 
            btnExcelledenVariAl.Dock = DockStyle.Bottom;
            btnExcelledenVariAl.Location = new Point(0, 29);
            btnExcelledenVariAl.Name = "btnExcelledenVariAl";
            btnExcelledenVariAl.Size = new Size(299, 29);
            btnExcelledenVariAl.TabIndex = 0;
            btnExcelledenVariAl.Text = "Excelleden Vari Al";
            btnExcelledenVariAl.UseVisualStyleBackColor = true;
            // 
            // panel5
            // 
            panel5.AutoSize = true;
            panel5.Controls.Add(btnOk);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(label2);
            panel5.Controls.Add(textBox1);
            panel5.Controls.Add(dateTimePicker1);
            panel5.Controls.Add(comboBox1);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(0, 133);
            panel5.Name = "panel5";
            panel5.Size = new Size(299, 138);
            panel5.TabIndex = 2;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(145, 106);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(151, 29);
            btnOk.TabIndex = 5;
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(96, 76);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 4;
            label3.Text = "Tutar";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 42);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 3;
            label2.Text = "Seçili Cari";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(145, 73);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(151, 27);
            textBox1.TabIndex = 2;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(46, 6);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 1;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(145, 39);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 0;
            // 
            // panel7
            // 
            panel7.AutoSize = true;
            panel7.Controls.Add(label4);
            panel7.Controls.Add(cmbSelect);
            panel7.Dock = DockStyle.Top;
            panel7.Location = new Point(0, 96);
            panel7.Name = "panel7";
            panel7.Size = new Size(299, 37);
            panel7.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 9);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 1;
            label4.Text = "Seçili Satır";
            // 
            // cmbSelect
            // 
            cmbSelect.FormattingEnabled = true;
            cmbSelect.Location = new Point(145, 6);
            cmbSelect.Name = "cmbSelect";
            cmbSelect.Size = new Size(151, 28);
            cmbSelect.TabIndex = 0;
            cmbSelect.SelectedIndexChanged += cmbSelect_SelectedIndexChanged;
            // 
            // panel4
            // 
            panel4.AutoSize = true;
            panel4.Controls.Add(btnNew);
            panel4.Controls.Add(btnEdit);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 38);
            panel4.Name = "panel4";
            panel4.Size = new Size(299, 58);
            panel4.TabIndex = 1;
            // 
            // btnNew
            // 
            btnNew.Dock = DockStyle.Top;
            btnNew.Location = new Point(0, 29);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(299, 29);
            btnNew.TabIndex = 1;
            btnNew.Text = "Yeni Kayıt";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.Dock = DockStyle.Top;
            btnEdit.Location = new Point(0, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(299, 29);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "Düzenle";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(label1);
            panel3.Controls.Add(cmbKasaSeleckt);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(299, 38);
            panel3.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 6);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 1;
            label1.Text = "Seçili Kasa";
            // 
            // cmbKasaSeleckt
            // 
            cmbKasaSeleckt.FormattingEnabled = true;
            cmbKasaSeleckt.Location = new Point(145, 3);
            cmbKasaSeleckt.Name = "cmbKasaSeleckt";
            cmbKasaSeleckt.Size = new Size(151, 28);
            cmbKasaSeleckt.TabIndex = 0;
            cmbKasaSeleckt.SelectedIndexChanged += cmbKasaSeleckt_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { No, Tarih, CariUnvan, Tutar });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(928, 615);
            dataGridView1.TabIndex = 1;
            // 
            // No
            // 
            No.HeaderText = "No";
            No.MinimumWidth = 6;
            No.Name = "No";
            No.Width = 125;
            // 
            // Tarih
            // 
            Tarih.HeaderText = "Tarih";
            Tarih.MinimumWidth = 6;
            Tarih.Name = "Tarih";
            Tarih.Width = 125;
            // 
            // CariUnvan
            // 
            CariUnvan.HeaderText = "Cari Unvan";
            CariUnvan.MinimumWidth = 6;
            CariUnvan.Name = "CariUnvan";
            CariUnvan.Width = 125;
            // 
            // Tutar
            // 
            Tutar.HeaderText = "Tutar";
            Tutar.MinimumWidth = 6;
            Tutar.Name = "Tutar";
            Tutar.Width = 125;
            // 
            // CariOdemeIsleme
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "CariOdemeIsleme";
            Size = new Size(1227, 615);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private Label label1;
        private ComboBox cmbKasaSeleckt;
        private Panel panel6;
        private Button btnNew;
        private Button btnEdit;
        private Button btnOk;
        private Label label3;
        private Label label2;
        private TextBox textBox1;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox1;
        private Panel panel7;
        private Label label4;
        private ComboBox cmbSelect;
        private Button btnKaydet;
        private Button btnExcelledenVariAl;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn No;
        private DataGridViewTextBoxColumn Tarih;
        private DataGridViewTextBoxColumn CariUnvan;
        private DataGridViewTextBoxColumn Tutar;
    }
}
