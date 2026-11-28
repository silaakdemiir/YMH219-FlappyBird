namespace YMH219_FlappyBird
{
    public class Pipe
    {
        public const int Genislik = 70;
        public const int Aralik = 150;   // üst ve alt boru arasındaki boşluğun yüksekliği

        public float X;
        public int BoslukY;              // boşluğun başladığı yükseklik
        public bool Gecildi = false;

        public Pipe(float x, int boslukY)
        {
            X = x;
            BoslukY = boslukY;
        }

        public RectangleF UstBoru()
        {
            return new RectangleF(X, 0, Genislik, BoslukY);
        }

        public RectangleF AltBoru(int zeminY)
        {
            float ust = BoslukY + Aralik;
            return new RectangleF(X, ust, Genislik, zeminY - ust);
        }

        public void Ciz(Graphics g, int zeminY)
        {
            RectangleF ust = UstBoru();
            RectangleF alt = AltBoru(zeminY);

            g.FillRectangle(Brushes.ForestGreen, ust);
            g.DrawRectangle(Pens.DarkGreen, ust.X, ust.Y, ust.Width, ust.Height);
            g.FillRectangle(Brushes.ForestGreen, alt);
            g.DrawRectangle(Pens.DarkGreen, alt.X, alt.Y, alt.Width, alt.Height);
        }
    }
}