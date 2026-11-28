namespace YMH219_FlappyBird
{
    public partial class GameForm : Form
    {
        const int zeminY = 560;
        const int boruMesafe = 220;

        System.Windows.Forms.Timer zamanlayici = new System.Windows.Forms.Timer();
        Bird kus = new Bird(100, 280);
        List<Pipe> borular = new List<Pipe>();
        Random rastgele = new Random();
        Font yaziFontu = new Font("Segoe UI", 16, FontStyle.Bold);
        SecilemezButon btnYeniOyun = new SecilemezButon();
        string skorDosyasi = Path.Combine(Application.StartupPath, "enyuksek.txt");

        bool oyunBitti = false;
        int skor = 0;
        int enYuksekSkor = 0;
        float hiz = 4;

        public GameForm()
        {
            InitializeComponent();

            Text = "YMH219 - Flappy Bird";
            ClientSize = new Size(480, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            KeyPreview = true;   // tuşları önce form yakalasın

            btnYeniOyun.Text = "Yeni Oyun";
            btnYeniOyun.Size = new Size(100, 30);
            btnYeniOyun.Location = new Point(370, 10);
            btnYeniOyun.Click += YeniOyunTiklandi;
            Controls.Add(btnYeniOyun);

            SkoruYukle();
            BorulariOlustur();

            this.KeyDown += TusBasildi;
            zamanlayici.Interval = 20;
            zamanlayici.Tick += ZamanlayiciTick;
            zamanlayici.Start();
        }

        private void ZamanlayiciTick(object? sender, EventArgs e)
        {
            if (oyunBitti == false)
            {
                kus.Hareket(0.55f);
                BorulariHareketEttir();

                // zemine, tavana veya boruya çarptı mı
                if (kus.Y < 0 || kus.Y + Bird.Boyut > zeminY || BoruCarpmasiVarMi())
                {
                    OyunuBitir();
                }
            }

            Invalidate();   // ekranı yeniden çiz
        }

        private void TusBasildi(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                if (oyunBitti == false)
                {
                    kus.Zipla(8f);
                }
            }
            else if (e.KeyCode == Keys.R)
            {
                YenidenBaslat();
            }
        }

        private void YeniOyunTiklandi(object? sender, EventArgs e)
        {
            YenidenBaslat();
        }

        private void YenidenBaslat()
        {
            kus.Sifirla(280);
            skor = 0;
            hiz = 4;
            BorulariOlustur();
            oyunBitti = false;
        }

        private void OyunuBitir()
        {
            oyunBitti = true;

            if (skor > enYuksekSkor)
            {
                enYuksekSkor = skor;
                SkoruKaydet();
            }
        }

        private void SkoruYukle()
        {
            try
            {
                if (File.Exists(skorDosyasi))
                {
                    enYuksekSkor = int.Parse(File.ReadAllText(skorDosyasi));
                }
            }
            catch
            {
                enYuksekSkor = 0;
            }
        }

        private void SkoruKaydet()
        {
            try
            {
                File.WriteAllText(skorDosyasi, enYuksekSkor.ToString());
            }
            catch
            {
                MessageBox.Show("En yüksek skor dosyaya yazılamadı.");
            }
        }

        private int RastgeleBosluk()
        {
            return rastgele.Next(60, zeminY - Pipe.Aralik - 60);
        }

        private void BorulariOlustur()
        {
            borular.Clear();
            for (int i = 0; i < 3; i++)
            {
                borular.Add(new Pipe(480 + i * boruMesafe, RastgeleBosluk()));
            }
        }

        private void BorulariHareketEttir()
        {
            foreach (Pipe boru in borular)
            {
                boru.X = boru.X - hiz;

                // kuş boruyu geçtiyse skor artsın
                if (boru.Gecildi == false && boru.X + Pipe.Genislik < kus.X)
                {
                    boru.Gecildi = true;
                    skor++;

                    if (skor % 5 == 0)
                    {
                        hiz = hiz + 0.5f;   // her 5 skorda hızlan
                    }
                }

                // ekrandan çıkan boruyu en sağa taşı
                if (boru.X + Pipe.Genislik < 0)
                {
                    float enSag = 0;
                    foreach (Pipe b in borular)
                    {
                        if (b.X > enSag)
                        {
                            enSag = b.X;
                        }
                    }

                    boru.X = enSag + boruMesafe;
                    boru.BoslukY = RastgeleBosluk();
                    boru.Gecildi = false;
                }
            }
        }

        private bool BoruCarpmasiVarMi()
        {
            RectangleF kusAlani = new RectangleF(kus.X, kus.Y, Bird.Boyut, Bird.Boyut);

            foreach (Pipe boru in borular)
            {
                if (kusAlani.IntersectsWith(boru.UstBoru()) || kusAlani.IntersectsWith(boru.AltBoru(zeminY)))
                {
                    return true;
                }
            }
            return false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.Clear(Color.DeepSkyBlue);

            foreach (Pipe boru in borular)
            {
                boru.Ciz(e.Graphics, zeminY);
            }

            e.Graphics.FillRectangle(Brushes.Peru, 0, zeminY, 480, 80);
            kus.Ciz(e.Graphics);
            e.Graphics.DrawString("Skor: " + skor, yaziFontu, Brushes.White, 10, 10);
            e.Graphics.DrawString("En yüksek: " + enYuksekSkor, yaziFontu, Brushes.White, 10, 40);

            if (oyunBitti == true)
            {
                e.Graphics.DrawString("GAME OVER", yaziFontu, Brushes.White, 170, 260);
                e.Graphics.DrawString("Yeniden başlamak için R", yaziFontu, Brushes.White, 100, 300);
            }
        }
    }
    public class SecilemezButon : Button
    {
        public SecilemezButon()
        {
            SetStyle(ControlStyles.Selectable, false);
        }
    }
}