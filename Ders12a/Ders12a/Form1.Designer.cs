namespace Ders12a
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
            lstUrun = new ListBox();
            label1 = new Label();
            txtAd = new TextBox();
            label2 = new Label();
            nudFiyat = new NumericUpDown();
            label3 = new Label();
            nudMiktar = new NumericUpDown();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).BeginInit();
            SuspendLayout();
            // 
            // lstUrun
            // 
            lstUrun.FormattingEnabled = true;
            lstUrun.Location = new Point(12, 12);
            lstUrun.Name = "lstUrun";
            lstUrun.Size = new Size(178, 94);
            lstUrun.TabIndex = 0;
            lstUrun.SelectedIndexChanged += lstUrun_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 123);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 1;
            label1.Text = "Ürün &adı: ";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(90, 120);
            txtAd.Name = "txtAd";
            txtAd.ReadOnly = true;
            txtAd.Size = new Size(100, 23);
            txtAd.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 162);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 3;
            label2.Text = "&Birim Fiyatı: ";
            // 
            // nudFiyat
            // 
            nudFiyat.DecimalPlaces = 2;
            nudFiyat.Location = new Point(90, 160);
            nudFiyat.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudFiyat.Name = "nudFiyat";
            nudFiyat.Size = new Size(100, 23);
            nudFiyat.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 205);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 5;
            label3.Text = "&Miktar: ";
            // 
            // nudMiktar
            // 
            nudMiktar.Location = new Point(90, 203);
            nudMiktar.Name = "nudMiktar";
            nudMiktar.Size = new Size(100, 23);
            nudMiktar.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new Point(68, 249);
            button1.Name = "button1";
            button1.Size = new Size(50, 23);
            button1.TabIndex = 7;
            button1.Text = "A&l";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(140, 249);
            button2.Name = "button2";
            button2.Size = new Size(50, 23);
            button2.TabIndex = 8;
            button2.Text = "&Sat";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnSat_Click;
            // 
            // button3
            // 
            button3.Location = new Point(12, 249);
            button3.Name = "button3";
            button3.Size = new Size(50, 23);
            button3.TabIndex = 9;
            button3.Text = "Sa&yım";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(208, 284);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(nudMiktar);
            Controls.Add(label3);
            Controls.Add(nudFiyat);
            Controls.Add(label2);
            Controls.Add(txtAd);
            Controls.Add(label1);
            Controls.Add(lstUrun);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstUrun;
        private Label label1;
        private TextBox txtAd;
        private Label label2;
        private NumericUpDown nudFiyat;
        private Label label3;
        private NumericUpDown nudMiktar;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}
