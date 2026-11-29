namespace YMH219_FlappyBird
{
    public class Kus
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Hiz { get; set; }
        public int Genislik { get; } = 34;
        public int Yukseklik { get; } = 26;

        public Kus(float x, float y)
        {
            X = x;
            Y = y;
        }

        public void Ziplat(float guc)
        {
            Hiz = guc;
        }

        public void Guncelle(float yercekimi)
        {
            Hiz += yercekimi;
            if (Hiz > 12)
                Hiz = 12;
            Y += Hiz;
        }

        public Rectangle Sinir
        {
            get { return new Rectangle((int)X, (int)Y, Genislik, Yukseklik); }
        }
    }

    public class Engel
    {
        public float X { get; set; }
        public int BosluY { get; set; }
        public int BosluYuksekligi { get; set; }
        public int Genislik { get; } = 60;
        public bool Gecildi { get; set; }

        public Engel(float x, int bosluY, int bosluYuksekligi)
        {
            X = x;
            BosluY = bosluY;
            BosluYuksekligi = bosluYuksekligi;
        }

        public void Ilerle(float hiz)
        {
            X -= hiz;
        }

        public Rectangle UstBoru
        {
            get { return new Rectangle((int)X, 0, Genislik, BosluY); }
        }

        public Rectangle AltBoru(int zeminY)
        {
            int ust = BosluY + BosluYuksekligi;
            return new Rectangle((int)X, ust, Genislik, zeminY - ust);
        }
    }
}