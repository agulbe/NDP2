namespace Ders13a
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
            label1 = new Label();
            txtAd = new TextBox();
            label2 = new Label();
            txtBoyut = new TextBox();
            label3 = new Label();
            dtpErisim = new DateTimePicker();
            btnGonder = new Button();
            chkBildir = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "&Adı: ";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(81, 6);
            txtAd.MaxLength = 255;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(227, 23);
            txtAd.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 54);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 2;
            label2.Text = "&Boyutu: ";
            // 
            // txtBoyut
            // 
            txtBoyut.Location = new Point(81, 51);
            txtBoyut.MaxLength = 18;
            txtBoyut.Name = "txtBoyut";
            txtBoyut.Size = new Size(227, 23);
            txtBoyut.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 126);
            label3.Name = "label3";
            label3.Size = new Size(77, 15);
            label3.TabIndex = 4;
            label3.Text = "&Erişim Tarihi: ";
            // 
            // dtpErisim
            // 
            dtpErisim.Location = new Point(108, 120);
            dtpErisim.Name = "dtpErisim";
            dtpErisim.Size = new Size(200, 23);
            dtpErisim.TabIndex = 5;
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(233, 199);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(75, 51);
            btnGonder.TabIndex = 6;
            btnGonder.Text = "&Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // chkBildir
            // 
            chkBildir.AutoSize = true;
            chkBildir.Location = new Point(20, 169);
            chkBildir.Name = "chkBildir";
            chkBildir.Size = new Size(136, 19);
            chkBildir.TabIndex = 7;
            chkBildir.Text = "Bildirimleri sessize al.";
            chkBildir.UseVisualStyleBackColor = true;
            chkBildir.CheckedChanged += chkBildir_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(346, 278);
            Controls.Add(chkBildir);
            Controls.Add(btnGonder);
            Controls.Add(dtpErisim);
            Controls.Add(label3);
            Controls.Add(txtBoyut);
            Controls.Add(label2);
            Controls.Add(txtAd);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Dosya";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAd;
        private Label label2;
        private TextBox txtBoyut;
        private Label label3;
        private DateTimePicker dtpErisim;
        private Button btnGonder;
        private CheckBox chkBildir;
    }
}
