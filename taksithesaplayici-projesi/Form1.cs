namespace taksithesaplayici_projesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            lstPlan.Items.Clear();

            // 1. Değişkenler ve if-else ile giriş kontrolleri
            if (!double.TryParse(txtAnapara.Text.Trim(), out double anapara) || anapara <= 0)
            {
                MessageBox.Show("Lütfen 0'dan büyük geçerli bir anapara girin.", "Hatalı Tutar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAnapara.Focus();
                return;
            }

            if (!int.TryParse(txtVadeKodu.Text.Trim(), out int vadeKodu))
            {
                MessageBox.Show("Lütfen vade kodu için 1, 2 veya 3 girin.", "Hatalı Vade Kodu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVadeKodu.Focus();
                return;
            }

            if (!int.TryParse(txtTaksitSayisi.Text.Trim(), out int taksitSayisi))
            {
                MessageBox.Show("Lütfen tam sayı olarak taksit sayısı girin.", "Hatalı Taksit Sayısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTaksitSayisi.Focus();
                return;
            }

            // 2. switch-case ile vade koduna göre aylık faiz oranı
            double aylikFaizOrani;
            switch (vadeKodu)
            {
                case 1:
                    aylikFaizOrani = 0.025; // %2.5
                    break;
                case 2:
                    aylikFaizOrani = 0.030; // %3.0
                    break;
                case 3:
                    aylikFaizOrani = 0.035; // %3.5
                    break;
                default:
                    MessageBox.Show("Geçersiz vade kodu! Lütfen 1, 2 veya 3 girin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtVadeKodu.Focus();
                    return;
            }

            // 3. while ile taksit sayısının 1-24 aralığında olduğunu kontrol etme
            bool aralikUygunMu = false;
            int kontrolSayaci = 0;

            while (!aralikUygunMu)
            {
                kontrolSayaci++;

                if (taksitSayisi >= 1 && taksitSayisi <= 24)
                {
                    aralikUygunMu = true;
                }
                else
                {
                    MessageBox.Show("Taksit sayısı 1 ile 24 arasında olmalıdır.", "Limit Uyarısı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTaksitSayisi.Focus();
                    return;
                }
            }

            // 4. Hesaplamalar
            double toplamFaiz = anapara * aylikFaizOrani * taksitSayisi;
            double toplamOdeme = anapara + toplamFaiz;
            double aylikTaksit = toplamOdeme / taksitSayisi;
            double kalanBorc = toplamOdeme;

            // 5. for döngüsü ile ListBox'a ay ay yazma
            for (int ay = 1; ay <= taksitSayisi; ay++)
            {
                kalanBorc -= aylikTaksit;
                if (kalanBorc < 0.01)
                {
                    kalanBorc = 0;
                }

                lstPlan.Items.Add($"{ay}. Ay | Taksit: {aylikTaksit:N2} TL | Kalan: {kalanBorc:N2} TL");
            }

            // 6. MessageBox ile özet gösterme
            MessageBox.Show(
                $"Toplam Geri Ödeme: {toplamOdeme:N2} TL\nAylık Taksit: {aylikTaksit:N2} TL",
                "Hesaplama Tamamlandı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
