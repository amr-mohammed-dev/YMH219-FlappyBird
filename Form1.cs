using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird
{
    public partial class Form1 : Form
    {
        const int OyunGenislik = 480;
        const int OyunYukseklik = 640;
        const int ZeminYuksekligi = 60;
        const int EngelAraligi = 240;
        const int BosluYuksekligi = 160;

        System.Windows.Forms.Timer zamanlayici = new System.Windows.Forms.Timer();
        Random rastgele = new Random();
        Kus kus = new Kus(100, 280);
        List<Engel> engeller = new List<Engel>();
        Button btnYeniOyun = new Button();

        int skor = 0;
        int enYuksekSkor = 0;
        float engelHizi = 3f;
        bool oyunBasladi = false;
        bool oyunBitti = false;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Flappy Bird";
            this.ClientSize = new Size(OyunGenislik, OyunYukseklik);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            btnYeniOyun.Text = "Yeniden Başlat";
            btnYeniOyun.Size = new Size(120, 32);
            btnYeniOyun.Location = new Point(OyunGenislik - 130, 10);
            btnYeniOyun.TabStop = false;
            btnYeniOyun.Click += BtnYeniOyun_Click;
            this.Controls.Add(btnYeniOyun);

            zamanlayici.Interval = 20;
            zamanlayici.Tick += Zamanlayici_Tick;

            this.KeyDown += Form1_KeyDown;
            this.Paint += Form1_Paint;

            YeniOyun();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private int RastgeleBosluY()
        {
            int enUst = 60;
            int enAlt = OyunYukseklik - ZeminYuksekligi - BosluYuksekligi - 60;
            return rastgele.Next(enUst, enAlt);
        }

        private void YeniOyun()
        {
            zamanlayici.Stop();

            kus = new Kus(100, 280);
            engeller.Clear();
            for (int i = 0; i < 3; i++)
            {
                engeller.Add(new Engel(OyunGenislik + 200 + i * EngelAraligi, RastgeleBosluY(), BosluYuksekligi));
            }

            skor = 0;
            engelHizi = 3f;
            oyunBasladi = false;
            oyunBitti = false;

            Invalidate();
        }

        private void BtnYeniOyun_Click(object? sender, EventArgs e)
        {
            YeniOyun();
            this.ActiveControl = null;
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                if (oyunBitti)
                    return;

                if (!oyunBasladi)
                {
                    oyunBasladi = true;
                    zamanlayici.Start();
                }

                kus.Ziplat(-9f);
            }
            else if (e.KeyCode == Keys.R)
            {
                YeniOyun();
            }
        }

        private void Zamanlayici_Tick(object? sender, EventArgs e)
        {
            kus.Guncelle(0.6f);

            foreach (Engel engel in engeller)
            {
                engel.Ilerle(engelHizi);

                if (!engel.Gecildi && engel.X + engel.Genislik < kus.X)
                {
                    engel.Gecildi = true;
                    skor++;

                    if (skor % 5 == 0)
                        engelHizi += 0.5f;
                }
            }

            float enSagX = 0;
            foreach (Engel engel in engeller)
            {
                if (engel.X > enSagX)
                    enSagX = engel.X;
            }

            foreach (Engel engel in engeller)
            {
                if (engel.X + engel.Genislik < 0)
                {
                    engel.X = enSagX + EngelAraligi;
                    engel.BosluY = RastgeleBosluY();
                    engel.Gecildi = false;
                    enSagX = engel.X;
                }
            }

            if (CarpismaVarMi())
                OyunuBitir();

            Invalidate();
        }

        private bool CarpismaVarMi()
        {
            int zeminY = OyunYukseklik - ZeminYuksekligi;
            Rectangle kusAlani = Rectangle.Inflate(kus.Sinir, -3, -3);

            if (kusAlani.Top < 0 || kusAlani.Bottom >= zeminY)
                return true;

            foreach (Engel engel in engeller)
            {
                if (kusAlani.IntersectsWith(engel.UstBoru) || kusAlani.IntersectsWith(engel.AltBoru(zeminY)))
                    return true;
            }

            return false;
        }

        private void OyunuBitir()
        {
            oyunBitti = true;
            zamanlayici.Stop();

            if (skor > enYuksekSkor)
                enYuksekSkor = skor;

            Invalidate();
        }

        private void KusCiz(Graphics g)
        {
            Rectangle k = kus.Sinir;
            float merkezX = k.X + k.Width / 2f;
            float merkezY = k.Y + k.Height / 2f;
            float aci = Math.Max(-25f, Math.Min(70f, kus.Hiz * 4f));

            GraphicsState durum = g.Save();
            g.TranslateTransform(merkezX, merkezY);
            g.RotateTransform(aci);
            g.TranslateTransform(-merkezX, -merkezY);

            g.FillEllipse(Brushes.Gold, k);
            g.DrawEllipse(Pens.DarkOrange, k);

            int kanatY = kus.Hiz < 0 ? k.Y + 3 : k.Y + 12;
            Rectangle kanat = new Rectangle(k.X + 3, kanatY, 16, 10);
            g.FillEllipse(Brushes.Orange, kanat);
            g.DrawEllipse(Pens.DarkOrange, kanat);

            g.FillEllipse(Brushes.White, k.X + 20, k.Y + 3, 10, 10);
            g.FillEllipse(Brushes.Black, k.X + 25, k.Y + 6, 4, 4);

            Point[] gaga =
            {
                new Point(k.Right - 3, k.Y + 12),
                new Point(k.Right + 9, k.Y + 15),
                new Point(k.Right - 3, k.Y + 19)
            };
            g.FillPolygon(Brushes.OrangeRed, gaga);

            g.Restore(durum);
        }

        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int zeminY = OyunYukseklik - ZeminYuksekligi;

            g.Clear(Color.SkyBlue);

            foreach (Engel engel in engeller)
            {
                g.FillRectangle(Brushes.ForestGreen, engel.UstBoru);
                g.FillRectangle(Brushes.ForestGreen, engel.AltBoru(zeminY));
                g.DrawRectangle(Pens.DarkGreen, engel.UstBoru);
                g.DrawRectangle(Pens.DarkGreen, engel.AltBoru(zeminY));
            }

            g.FillRectangle(Brushes.SandyBrown, 0, zeminY, OyunGenislik, ZeminYuksekligi);

            KusCiz(g);

            using (Font buyukYazi = new Font("Segoe UI", 22, FontStyle.Bold))
            using (Font kucukYazi = new Font("Segoe UI", 12, FontStyle.Bold))
            using (StringFormat ortala = new StringFormat())
            {
                ortala.Alignment = StringAlignment.Center;
                ortala.LineAlignment = StringAlignment.Center;

                g.DrawString("Skor: " + skor, buyukYazi, Brushes.White, 10, 6);
                g.DrawString("En Yüksek: " + enYuksekSkor, kucukYazi, Brushes.White, 12, 48);

                RectangleF mesajAlani = new RectangleF(0, 220, OyunGenislik, 140);

                if (oyunBitti)
                {
                    g.DrawString("GAME OVER\nSkor: " + skor + "\nR ile yeniden başla", buyukYazi, Brushes.DarkRed, mesajAlani, ortala);
                }
                else if (!oyunBasladi)
                {
                    g.DrawString("Başlamak için SPACE'e basın", kucukYazi, Brushes.White, mesajAlani, ortala);
                }
            }
        }
    }
}