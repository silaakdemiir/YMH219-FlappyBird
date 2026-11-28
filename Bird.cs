namespace YMH219_FlappyBird
{
    public class Bird
    {
        public const int Boyut = 34;

        public float X;
        public float Y;
        public float Hiz;

        public Bird(float x, float y)
        {
            X = x;
            Y = y;
        }

        // yer çekimi hızı artırır, hız da kuşu aşağı çeker
        public void Hareket(float yerCekimi)
        {
            Hiz = Hiz + yerCekimi;
            Y = Y + Hiz;
        }

        // eksi hız = yukarı
        public void Zipla(float guc)
        {
            Hiz = -guc;
        }

        public void Sifirla(float y)
        {
            Y = y;
            Hiz = 0;
        }

        public void Ciz(Graphics g)
        {
            g.FillEllipse(Brushes.Gold, X, Y, Boyut, Boyut);
            g.DrawEllipse(Pens.DarkOrange, X, Y, Boyut, Boyut);
        }
    }
}