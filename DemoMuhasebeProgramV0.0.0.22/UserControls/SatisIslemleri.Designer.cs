namespace DemoMuhasebeProgram.UserControls
{
    partial class SatisIslemleri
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
            panel2 = new Panel();
            panel7 = new Panel();
            button2 = new Button();
            button1 = new Button();
            panel6 = new Panel();
            btnOk = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtAdet = new TextBox();
            cmbTur = new ComboBox();
            cmbKatagori = new ComboBox();
            dtpTarih = new DateTimePicker();
            panel4 = new Panel();
            label1 = new Label();
            cmbSelected = new ComboBox();
            panel3 = new Panel();
            btnNew = new Button();
            btnEdit = new Button();
            panel5 = new Panel();
            label5 = new Label();
            cmbKasaSelecked = new ComboBox();
            id = new DataGridViewTextBoxColumn();
            Katagori = new DataGridViewTextBoxColumn();
            Name = new DataGridViewTextBoxColumn();
            Adet = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1001, 603);
            panel1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, Katagori, Name, Adet });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(751, 603);
            dataGridView1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel7);
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(panel5);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(751, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(250, 603);
            panel2.TabIndex = 0;
            // 
            // panel7
            // 
            panel7.AutoSize = true;
            panel7.Controls.Add(button2);
            panel7.Controls.Add(button1);
            panel7.Dock = DockStyle.Bottom;
            panel7.Location = new Point(0, 545);
            panel7.Name = "panel7";
            panel7.Size = new Size(250, 58);
            panel7.TabIndex = 3;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Bottom;
            button2.Location = new Point(0, 0);
            button2.Name = "button2";
            button2.Size = new Size(250, 29);
            button2.TabIndex = 1;
            button2.Text = "kaydet";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Bottom;
            button1.Location = new Point(0, 29);
            button1.Name = "button1";
            button1.Size = new Size(250, 29);
            button1.TabIndex = 0;
            button1.Text = "Excellden Vari Al";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel6
            // 
            panel6.AutoSize = true;
            panel6.Controls.Add(btnOk);
            panel6.Controls.Add(label4);
            panel6.Controls.Add(label3);
            panel6.Controls.Add(label2);
            panel6.Controls.Add(txtAdet);
            panel6.Controls.Add(cmbTur);
            panel6.Controls.Add(cmbKatagori);
            panel6.Controls.Add(dtpTarih);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 137);
            panel6.Name = "panel6";
            panel6.Size = new Size(250, 172);
            panel6.TabIndex = 2;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(96, 140);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(151, 29);
            btnOk.TabIndex = 7;
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(49, 110);
            label4.Name = "label4";
            label4.Size = new Size(41, 20);
            label4.TabIndex = 6;
            label4.Text = "Adet";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 76);
            label3.Name = "label3";
            label3.Size = new Size(40, 20);
            label3.TabIndex = 5;
            label3.Text = "Ürün";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 42);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 4;
            label2.Text = "Katagori";
            // 
            // txtAdet
            // 
            txtAdet.Location = new Point(96, 107);
            txtAdet.Name = "txtAdet";
            txtAdet.Size = new Size(151, 27);
            txtAdet.TabIndex = 3;
            // 
            // cmbTur
            // 
            cmbTur.FormattingEnabled = true;
            cmbTur.Location = new Point(96, 73);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(151, 28);
            cmbTur.TabIndex = 2;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            // 
            // cmbKatagori
            // 
            cmbKatagori.FormattingEnabled = true;
            cmbKatagori.Location = new Point(96, 39);
            cmbKatagori.Name = "cmbKatagori";
            cmbKatagori.Size = new Size(151, 28);
            cmbKatagori.TabIndex = 1;
            cmbKatagori.SelectedIndexChanged += cmbKatagori_SelectedIndexChanged;
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(0, 6);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(250, 27);
            dtpTarih.TabIndex = 0;
            dtpTarih.ValueChanged += dtpTarih_ValueChanged;
            // 
            // panel4
            // 
            panel4.AutoSize = true;
            panel4.Controls.Add(label1);
            panel4.Controls.Add(cmbSelected);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 100);
            panel4.Name = "panel4";
            panel4.Size = new Size(250, 37);
            panel4.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 1;
            label1.Text = "Seçili Satır";
            // 
            // cmbSelected
            // 
            cmbSelected.FormattingEnabled = true;
            cmbSelected.Location = new Point(96, 6);
            cmbSelected.Name = "cmbSelected";
            cmbSelected.Size = new Size(151, 28);
            cmbSelected.TabIndex = 0;
            cmbSelected.SelectedIndexChanged += cmbSelected_SelectedIndexChanged;
            // 
            // panel3
            // 
            panel3.AutoSize = true;
            panel3.Controls.Add(btnNew);
            panel3.Controls.Add(btnEdit);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 42);
            panel3.Name = "panel3";
            panel3.Size = new Size(250, 58);
            panel3.TabIndex = 0;
            // 
            // btnNew
            // 
            btnNew.Dock = DockStyle.Top;
            btnNew.Location = new Point(0, 29);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(250, 29);
            btnNew.TabIndex = 1;
            btnNew.Text = "Yeni Satir";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.Dock = DockStyle.Top;
            btnEdit.Location = new Point(0, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(250, 29);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "Düzenle";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // panel5
            // 
            panel5.Controls.Add(label5);
            panel5.Controls.Add(cmbKasaSelecked);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(0, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(250, 42);
            panel5.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 9);
            label5.Name = "label5";
            label5.Size = new Size(79, 20);
            label5.TabIndex = 1;
            label5.Text = "Seçili Kasa";
            // 
            // cmbKasaSelecked
            // 
            cmbKasaSelecked.FormattingEnabled = true;
            cmbKasaSelecked.Location = new Point(96, 6);
            cmbKasaSelecked.Name = "cmbKasaSelecked";
            cmbKasaSelecked.Size = new Size(151, 28);
            cmbKasaSelecked.TabIndex = 0;
            cmbKasaSelecked.SelectedIndexChanged += cmbKasaSelecked_SelectedIndexChanged;
            // 
            // id
            // 
            id.HeaderText = "No";
            id.MinimumWidth = 6;
            id.Name = "id";
            id.Width = 125;
            // 
            // Katagori
            // 
            Katagori.HeaderText = "Kayagori";
            Katagori.MinimumWidth = 6;
            Katagori.Name = "Katagori";
            Katagori.Width = 125;
            // 
            // Name
            // 
            Name.HeaderText = "Ürün Adı";
            Name.MinimumWidth = 6;
            Name.Name = "Name";
            Name.Width = 125;
            // 
            // Adet
            // 
            Adet.HeaderText = "Adet";
            Adet.MinimumWidth = 6;
            Adet.Name = "Adet";
            Adet.Width = 125;
            // 
            // SatisIsleme
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Size = new Size(1001, 603);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel7.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Panel panel7;
        private Panel panel6;
        private TextBox txtAdet;
        private ComboBox cmbTur;
        private ComboBox cmbKatagori;
        private DateTimePicker dtpTarih;
        private Panel panel4;
        private Label label1;
        private ComboBox cmbSelected;
        private Panel panel3;
        private Button btnNew;
        private Button btnEdit;
        private Button btnOk;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button button2;
        private Button button1;
        private Panel panel5;
        private Label label5;
        private ComboBox cmbKasaSelecked;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn Katagori;
        private DataGridViewTextBoxColumn Name;
        private DataGridViewTextBoxColumn Adet;
    }
}
