namespace taksithesaplayici_projesi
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
            groupBox1 = new GroupBox();
            txtTaksitSayisi = new TextBox();
            txtVadeKodu = new TextBox();
            txtAnapara = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            lstPlan = new ListBox();
            btnHesapla = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtTaksitSayisi);
            groupBox1.Controls.Add(txtVadeKodu);
            groupBox1.Controls.Add(txtAnapara);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(43, 29);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1045, 276);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kredi ve Taksit Giriş Bilgileri";
            // 
            // txtTaksitSayisi
            // 
            txtTaksitSayisi.Location = new Point(339, 213);
            txtTaksitSayisi.Name = "txtTaksitSayisi";
            txtTaksitSayisi.Size = new Size(452, 27);
            txtTaksitSayisi.TabIndex = 5;
            // 
            // txtVadeKodu
            // 
            txtVadeKodu.Location = new Point(339, 140);
            txtVadeKodu.Name = "txtVadeKodu";
            txtVadeKodu.Size = new Size(452, 27);
            txtVadeKodu.TabIndex = 4;
            // 
            // txtAnapara
            // 
            txtAnapara.Location = new Point(339, 57);
            txtAnapara.Name = "txtAnapara";
            txtAnapara.Size = new Size(452, 27);
            txtAnapara.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 220);
            label3.Name = "label3";
            label3.Size = new Size(158, 20);
            label3.TabIndex = 2;
            label3.Text = "Taksit Sayısı(1 - 24 Ay):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 143);
            label2.Name = "label2";
            label2.Size = new Size(245, 20);
            label2.TabIndex = 1;
            label2.Text = "Vade Kodu(1:%2.5 / 2:%3.0 / 3%3.5):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 64);
            label1.Name = "label1";
            label1.Size = new Size(93, 20);
            label1.TabIndex = 0;
            label1.Text = "Anapara(TL):";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstPlan);
            groupBox2.Location = new Point(43, 382);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1045, 221);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ödeme Planı(Ay/Ay Detaylar)";
            // 
            // lstPlan
            // 
            lstPlan.BackColor = SystemColors.Info;
            lstPlan.FormattingEnabled = true;
            lstPlan.Location = new Point(56, 45);
            lstPlan.Name = "lstPlan";
            lstPlan.Size = new Size(935, 164);
            lstPlan.TabIndex = 0;
            // 
            // btnHesapla
            // 
            btnHesapla.BackColor = Color.FromArgb(255, 224, 192);
            btnHesapla.Location = new Point(90, 318);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(983, 58);
            btnHesapla.TabIndex = 2;
            btnHesapla.Text = "Hesapla";
            btnHesapla.UseVisualStyleBackColor = false;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1267, 621);
            Controls.Add(btnHesapla);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Taksit ve Faiz Hesaplayıcı";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtTaksitSayisi;
        private TextBox txtVadeKodu;
        private TextBox txtAnapara;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private ListBox lstPlan;
        private Button btnHesapla;
    }
}
