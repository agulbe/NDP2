namespace Ders14a
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtAd = new TextBox();
            label2 = new Label();
            nudFiyat = new NumericUpDown();
            label3 = new Label();
            nudMiktar = new NumericUpDown();
            btnEkle = new Button();
            ntfUrun = new NotifyIcon(components);
            ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 28);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "&Adı: ";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(112, 25);
            txtAd.MaxLength = 255;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(120, 23);
            txtAd.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 79);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 2;
            label2.Text = "&Birim fiyatı: ";
            // 
            // nudFiyat
            // 
            nudFiyat.DecimalPlaces = 2;
            nudFiyat.Location = new Point(112, 77);
            nudFiyat.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudFiyat.Name = "nudFiyat";
            nudFiyat.Size = new Size(120, 23);
            nudFiyat.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 134);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 4;
            label3.Text = "&Stok miktarı: ";
            // 
            // nudMiktar
            // 
            nudMiktar.DecimalPlaces = 3;
            nudMiktar.Location = new Point(112, 132);
            nudMiktar.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudMiktar.Name = "nudMiktar";
            nudMiktar.Size = new Size(120, 23);
            nudMiktar.TabIndex = 5;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(112, 184);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(120, 23);
            btnEkle.TabIndex = 6;
            btnEkle.Text = "&Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // ntfUrun
            // 
            ntfUrun.BalloonTipIcon = ToolTipIcon.Info;
            ntfUrun.Text = "Yeni ürün eklendi.";
            ntfUrun.Visible = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(422, 242);
            Controls.Add(btnEkle);
            Controls.Add(nudMiktar);
            Controls.Add(label3);
            Controls.Add(nudFiyat);
            Controls.Add(label2);
            Controls.Add(txtAd);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Ürün";
            ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAd;
        private Label label2;
        private NumericUpDown nudFiyat;
        private Label label3;
        private NumericUpDown nudMiktar;
        private Button btnEkle;
        private NotifyIcon ntfUrun;
    }
}
