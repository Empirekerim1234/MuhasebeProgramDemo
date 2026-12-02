namespace DemoMuhasebeProgram.UserControls
{
    partial class KasaIslemleri
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel3 = new Panel();
            panel7 = new Panel();
            panel5 = new Panel();
            label1 = new Label();
            comboBox1 = new ComboBox();
            panel4 = new Panel();
            btnEdit = new Button();
            btnKasaEkle = new Button();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            KasaAdi = new DataGridViewTextBoxColumn();
            Gelir = new DataGridViewTextBoxColumn();
            Gider = new DataGridViewTextBoxColumn();
            KasaDurumu = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1255, 578);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(panel7);
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(panel4);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(1005, 78);
            panel3.Name = "panel3";
            panel3.Size = new Size(250, 500);
            panel3.TabIndex = 1;
            // 
            // panel7
            // 
            panel7.Dock = DockStyle.Bottom;
            panel7.Location = new Point(0, 375);
            panel7.Name = "panel7";
            panel7.Size = new Size(250, 125);
            panel7.TabIndex = 3;
            // 
            // panel5
            // 
            panel5.AutoSize = true;
            panel5.Controls.Add(label1);
            panel5.Controls.Add(comboBox1);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(0, 58);
            panel5.Name = "panel5";
            panel5.Size = new Size(250, 37);
            panel5.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 9);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 1;
            label1.Text = "Seçili Kasa";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(96, 6);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.AutoSize = true;
            panel4.Controls.Add(btnEdit);
            panel4.Controls.Add(btnKasaEkle);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(250, 58);
            panel4.TabIndex = 0;
            // 
            // btnEdit
            // 
            btnEdit.Dock = DockStyle.Top;
            btnEdit.Location = new Point(0, 29);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(250, 29);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Kasa Düzenle";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnKasaEkle
            // 
            btnKasaEkle.Dock = DockStyle.Top;
            btnKasaEkle.Location = new Point(0, 0);
            btnKasaEkle.Name = "btnKasaEkle";
            btnKasaEkle.Size = new Size(250, 29);
            btnKasaEkle.TabIndex = 0;
            btnKasaEkle.Text = "Kasa Ekle";
            btnKasaEkle.UseVisualStyleBackColor = true;
            btnKasaEkle.Click += btnKasaEkle_Click;
            // 
            // panel2
            // 
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1255, 78);
            panel2.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Id, KasaAdi, Gelir, Gider, KasaDurumu });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 78);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1005, 500);
            dataGridView1.TabIndex = 2;
            // 
            // Id
            // 
            Id.HeaderText = "No";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.Width = 125;
            // 
            // KasaAdi
            // 
            KasaAdi.HeaderText = "KasaAdı";
            KasaAdi.MinimumWidth = 6;
            KasaAdi.Name = "KasaAdi";
            KasaAdi.Width = 125;
            // 
            // Gelir
            // 
            Gelir.HeaderText = "Gelir";
            Gelir.MinimumWidth = 6;
            Gelir.Name = "Gelir";
            Gelir.Width = 125;
            // 
            // Gider
            // 
            Gider.HeaderText = "Gider";
            Gider.MinimumWidth = 6;
            Gider.Name = "Gider";
            Gider.Width = 125;
            // 
            // KasaDurumu
            // 
            KasaDurumu.HeaderText = "Kasa Durumu";
            KasaDurumu.MinimumWidth = 6;
            KasaDurumu.Name = "KasaDurumu";
            KasaDurumu.Width = 125;
            // 
            // KasaIslemleri
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "KasaIslemleri";
            Size = new Size(1255, 578);
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel3;
        private Panel panel4;
        private Button btnKasaEkle;
        private Panel panel2;
        private Button btnEdit;
        private Panel panel5;
        private Panel panel7;
        private Label label1;
        private ComboBox comboBox1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn KasaAdi;
        private DataGridViewTextBoxColumn Gelir;
        private DataGridViewTextBoxColumn Gider;
        private DataGridViewTextBoxColumn KasaDurumu;
    }
}
