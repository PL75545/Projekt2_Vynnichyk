using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ProjektNr2_Vynnichyk_75545
{
    // Typ wyliczeniowy dla wszystkich figur (rozszerzony)
    public enum FiguraGeometryczna : byte
    {
        TF_Punktu,           // 0
        TF_Linia,            // 1
        TF_Elipsa,           // 2
        TF_Okrąg,            // 3
        TF_Prostokąt,        // 4
        TF_Kwadrat,          // 5
        TF_Wielokąt,         // 6
        // Dodane dla Projektu Indywidualnego Nr 2
        TF_KrzywaBeziera,    // 7
        TF_LukElipsy,        // 8
        TF_WycinekElipsy,    // 9
        TF_KrzywaKardynalna  // 10
    }

    // ==================== KLASA BAZOWA ====================
    public class Punkt
    {
        protected const int PromieńPunktu = 5;
        public FiguraGeometryczna Figura { get; protected set; }
        public bool Widoczny { get; protected set; }
        public int ŚrednicaPunktu { get; protected set; }
        public int X { get; protected set; }
        public int Y { get; protected set; }
        public Color Kolor { get; protected set; }
        public float GrubośćLinii { get; protected set; }
        public DashStyle StylLinii { get; protected set; }
        protected int Szerokość, Wysokość; // dla prostokątów i elips
        protected int Xk, Yk;              // dla linii

        public Punkt(int x, int y)
        {
            X = x; Y = y;
            Figura = FiguraGeometryczna.TF_Punktu;
            Widoczny = false;
            ŚrednicaPunktu = 2 * PromieńPunktu;
            Kolor = Color.Black;
            GrubośćLinii = 1.0F;
            StylLinii = DashStyle.Solid;
        }

        public Punkt(int x, int y, Color kolor) : this(x, y)
        {
            this.Kolor = kolor;
        }

        public virtual void Wykreś(Graphics Rysownica)
        {
            using (SolidBrush Pędzel = new SolidBrush(Kolor))
            {
                Rysownica.FillEllipse(Pędzel, X - ŚrednicaPunktu / 2, Y - ŚrednicaPunktu / 2, ŚrednicaPunktu, ŚrednicaPunktu);
                Widoczny = true;
            }
        }

        public virtual void Wymaż(Control Kontrolka, Graphics Rysownica)
        {
            if (Widoczny)
            {
                using (SolidBrush Pędzel = new SolidBrush(Kontrolka.BackColor))
                {
                    Rysownica.FillEllipse(Pędzel, X - ŚrednicaPunktu / 2, Y - ŚrednicaPunktu / 2, ŚrednicaPunktu, ŚrednicaPunktu);
                    Widoczny = false;
                }
            }
        }

        public virtual void PrzesuńDoNowegoXY(Control Kontrolka, Graphics Rysownica, int x, int y)
        {
            Wymaż(Kontrolka, Rysownica);
            X = x; Y = y;
            Wykreś(Rysownica);
        }

        public void UstalAtrybutyGraficzne(Color kolor, DashStyle styllinii, float grubośćLinii)
        {
            Kolor = kolor;
            StylLinii = styllinii;
            GrubośćLinii = grubośćLinii;
        }
    }

    // ==================== KLASA LINIA ====================
    public class Linia : Punkt
    {
        public Linia(int Xp, int Yp, int Xk, int Yk) : base(Xp, Yp)
        {
            Figura = FiguraGeometryczna.TF_Linia;
            this.Xk = Xk; this.Yk = Yk;
        }

        public Linia(int Xp, int Yp, int Xk, int Yk, Color kolor, DashStyle stylLinii, float grubośćLinii) : this(Xp, Yp, Xk, Yk)
        {
            UstalAtrybutyGraficzne(kolor, stylLinii, grubośćLinii);
        }

        public override void Wykreś(Graphics Rysownica)
        {
            using (Pen Pióro = new Pen(Kolor, GrubośćLinii))
            {
                Pióro.DashStyle = StylLinii;
                Rysownica.DrawLine(Pióro, X, Y, Xk, Yk);
                Widoczny = true;
            }
        }

        public override void Wymaż(Control Kontrolka, Graphics Rysownica)
        {
            if (Widoczny)
            {
                using (Pen Pióro = new Pen(Kontrolka.BackColor, GrubośćLinii))
                {
                    Pióro.DashStyle = StylLinii;
                    Rysownica.DrawLine(Pióro, X, Y, Xk, Yk);
                    Widoczny = false;
                }
            }
        }

        public override void PrzesuńDoNowegoXY(Control Kontrolka, Graphics Rysownica, int x, int y)
        {
            if (Widoczny) Wymaż(Kontrolka, Rysownica);
            int przyrostX = x - X;
            int przyrostY = y - Y;
            X = x;
            Y = y;
            Xk += przyrostX;
            Yk += przyrostY;
            Wykreś(Rysownica);
        }
    }

    // ==================== KLASA ELIPSA ====================
    public class Elipsa : Punkt
    {
        protected int OsDuza, OsMala;

        public Elipsa(int x, int y, int osDuza, int osMala) : base(x, y)
        {
            Figura = FiguraGeometryczna.TF_Elipsa;
            OsDuza = osDuza;
            OsMala = osMala;
            Szerokość = osDuza;
            Wysokość = osMala;
        }

        public override void Wykreś(Graphics Rysownica)
        {
            using (Pen Pióro = new Pen(Kolor, GrubośćLinii))
            {
                Pióro.DashStyle = StylLinii;
                Rysownica.DrawEllipse(Pióro, X - OsDuza / 2, Y - OsMala / 2, OsDuza, OsMala);
                Widoczny = true;
            }
        }

        public override void Wymaż(Control Kontrolka, Graphics Rysownica)
        {
            if (Widoczny)
            {
                using (Pen Pióro = new Pen(Kontrolka.BackColor, GrubośćLinii))
                {
                    Pióro.DashStyle = StylLinii;
                    Rysownica.DrawEllipse(Pióro, X - OsDuza / 2, Y - OsMala / 2, OsDuza, OsMala);
                    Widoczny = false;
                }
            }
        }
    }

    // ==================== KLASA OKRĄG ====================
    public class Okrąg : Elipsa
    {
        public Okrąg(int x, int y, int promien) : base(x, y, promien * 2, promien * 2)
        {
            Figura = FiguraGeometryczna.TF_Okrąg;
        }
    }

    // ==================== KLASA PROSTOKĄT ====================
    public class Prostokąt : Punkt
    {
        public Prostokąt(int x, int y, int szer, int wys) : base(x, y)
        {
            Figura = FiguraGeometryczna.TF_Prostokąt;
            Szerokość = szer;
            Wysokość = wys;
        }

        public override void Wykreś(Graphics Rysownica)
        {
            using (Pen Pióro = new Pen(Kolor, GrubośćLinii))
            {
                Pióro.DashStyle = StylLinii;
                Rysownica.DrawRectangle(Pióro, X - Szerokość / 2, Y - Wysokość / 2, Szerokość, Wysokość);
                Widoczny = true;
            }
        }

        public override void Wymaż(Control Kontrolka, Graphics Rysownica)
        {
            if (Widoczny)
            {
                using (Pen Pióro = new Pen(Kontrolka.BackColor, GrubośćLinii))
                {
                    Pióro.DashStyle = StylLinii;
                    Rysownica.DrawRectangle(Pióro, X - Szerokość / 2, Y - Wysokość / 2, Szerokość, Wysokość);
                    Widoczny = false;
                }
            }
        }
    }

    // ==================== KLASA KWADRAT ====================
    public class Kwadrat : Prostokąt
    {
        public Kwadrat(int x, int y, int bok) : base(x, y, bok, bok)
        {
            Figura = FiguraGeometryczna.TF_Kwadrat;
        }
    }

    // ==================== KLASA WIELOKĄT ====================
    public class Wielokąt : Punkt
    {
        protected int PromienWielokata;
        protected int LiczbaWierzcholkow;
        protected Point[] Wierzcholki;

        public Wielokąt(int x, int y, int promien, int liczbaWierzcholkow) : base(x, y)
        {
            Figura = FiguraGeometryczna.TF_Wielokąt;
            PromienWielokata = promien;
            LiczbaWierzcholkow = liczbaWierzcholkow;
            Wierzcholki = new Point[LiczbaWierzcholkow];
            ObliczWierzcholki();
        }

        protected void ObliczWierzcholki()
        {
            double katKrok = 2 * Math.PI / LiczbaWierzcholkow;
            for (int i = 0; i < LiczbaWierzcholkow; i++)
            {
                Wierzcholki[i] = new Point(
                    (int)(X + PromienWielokata * Math.Cos(i * katKrok)),
                    (int)(Y + PromienWielokata * Math.Sin(i * katKrok))
                );
            }
        }

        public override void Wykreś(Graphics Rysownica)
        {
            using (Pen Pióro = new Pen(Kolor, GrubośćLinii))
            {
                Pióro.DashStyle = StylLinii;
                Rysownica.DrawPolygon(Pióro, Wierzcholki);
                Widoczny = true;
            }
        }

        public override void Wymaż(Control Kontrolka, Graphics Rysownica)
        {
            if (Widoczny)
            {
                using (Pen Pióro = new Pen(Kontrolka.BackColor, GrubośćLinii))
                {
                    Pióro.DashStyle = StylLinii;
                    Rysownica.DrawPolygon(Pióro, Wierzcholki);
                    Widoczny = false;
                }
            }
        }

        public override void PrzesuńDoNowegoXY(Control Kontrolka, Graphics Rysownica, int x, int y)
        {
            if (Widoczny) Wymaż(Kontrolka, Rysownica);
            X = x;
            Y = y;
            ObliczWierzcholki();
            Wykreś(Rysownica);
        }
    }

    // ==================== DLA PROJEKTU INDYWIDUALNEGO NR 2 ====================

    // Krzywa Beziera (cztery punkty)
    public class KrzywaBeziera : Punkt
    {
        protected int X1, Y1, X2, Y2, X3, Y3;

        public KrzywaBeziera(int x0, int y0, int x1, int y1, int x2, int y2, int x3, int y3)
            : base(x0, y0)
        {
            Figura = FiguraGeometryczna.TF_KrzywaBeziera;
            X1 = x1; Y1 = y1;
            X2 = x2; Y2 = y2;
            X3 = x3; Y3 = y3;
        }

        public KrzywaBeziera(int x0, int y0, int x1, int y1, int x2, int y2, int x3, int y3,
                             Color kolor, DashStyle stylLinii, float grubośćLinii)
            : this(x0, y0, x1, y1, x2, y2, x3, y3)
        {
            UstalAtrybutyGraficzne(kolor, stylLinii, grubośćLinii);
        }

        public override void Wykreś(Graphics Rysownica)
        {
            using (Pen Pióro = new Pen(Kolor, GrubośćLinii))
            {
                Pióro.DashStyle = StylLinii;
                Rysownica.DrawBezier(Pióro, X, Y, X1, Y1, X2, Y2, X3, Y3);
                Widoczny = true;
            }
        }

        public override void Wymaż(Control Kontrolka, Graphics Rysownica)
        {
            if (Widoczny)
            {
                using (Pen Pióro = new Pen(Kontrolka.BackColor, GrubośćLinii))
                {
                    Pióro.DashStyle = StylLinii;
                    Rysownica.DrawBezier(Pióro, X, Y, X1, Y1, X2, Y2, X3, Y3);
                    Widoczny = false;
                }
            }
        }
    }

    // Łuk elipsy (DrawArc)
    public class ŁukElipsy : Elipsa
    {
        protected float KątPoczątkowy;
        protected float KątŚrodkowy;

        public ŁukElipsy(int x, int y, int ośDuża, int ośMała, float kątPoczątkowy, float kątŚrodkowy)
            : base(x, y, ośDuża, ośMała)
        {
            Figura = FiguraGeometryczna.TF_LukElipsy;
            KątPoczątkowy = kątPoczątkowy;
            KątŚrodkowy = kątŚrodkowy;
        }

        public ŁukElipsy(int x, int y, int ośDuża, int ośMała, float kątPoczątkowy, float kątŚrodkowy,
                         Color kolor, DashStyle stylLinii, float grubośćLinii)
            : this(x, y, ośDuża, ośMała, kątPoczątkowy, kątŚrodkowy)
        {
            UstalAtrybutyGraficzne(kolor, stylLinii, grubośćLinii);
        }

        public override void Wykreś(Graphics Rysownica)
        {
            using (Pen Pióro = new Pen(Kolor, GrubośćLinii))
            {
                Pióro.DashStyle = StylLinii;
                Rysownica.DrawArc(Pióro, X - OsDuza / 2, Y - OsMala / 2, OsDuza, OsMala, KątPoczątkowy, KątŚrodkowy);
                Widoczny = true;
            }
        }

        public override void Wymaż(Control Kontrolka, Graphics Rysownica)
        {
            if (Widoczny)
            {
                using (Pen Pióro = new Pen(Kontrolka.BackColor, GrubośćLinii))
                {
                    Pióro.DashStyle = StylLinii;
                    Rysownica.DrawArc(Pióro, X - OsDuza / 2, Y - OsMala / 2, OsDuza, OsMala, KątPoczątkowy, KątŚrodkowy);
                    Widoczny = false;
                }
            }
        }
    }

    // Wycinek elipsy (DrawPie)
    public class WycinekElipsy : Elipsa
    {
        protected float KątPoczątkowy;
        protected float KątŚrodkowy;

        public WycinekElipsy(int x, int y, int ośDuża, int ośMała, float kątPoczątkowy, float kątŚrodkowy)
            : base(x, y, ośDuża, ośMała)
        {
            Figura = FiguraGeometryczna.TF_WycinekElipsy;
            KątPoczątkowy = kątPoczątkowy;
            KątŚrodkowy = kątŚrodkowy;
        }

        public WycinekElipsy(int x, int y, int ośDuża, int ośMała, float kątPoczątkowy, float kątŚrodkowy,
                             Color kolor, DashStyle stylLinii, float grubośćLinii)
            : this(x, y, ośDuża, ośMała, kątPoczątkowy, kątŚrodkowy)
        {
            UstalAtrybutyGraficzne(kolor, stylLinii, grubośćLinii);
        }

        public override void Wykreś(Graphics Rysownica)
        {
            using (Pen Pióro = new Pen(Kolor, GrubośćLinii))
            {
                Pióro.DashStyle = StylLinii;
                Rysownica.DrawPie(Pióro, X - OsDuza / 2, Y - OsMala / 2, OsDuza, OsMala, KątPoczątkowy, KątŚrodkowy);
                Widoczny = true;
            }
        }

        public override void Wymaż(Control Kontrolka, Graphics Rysownica)
        {
            if (Widoczny)
            {
                using (Pen Pióro = new Pen(Kontrolka.BackColor, GrubośćLinii))
                {
                    Pióro.DashStyle = StylLinii;
                    Rysownica.DrawPie(Pióro, X - OsDuza / 2, Y - OsMala / 2, OsDuza, OsMala, KątPoczątkowy, KątŚrodkowy);
                    Widoczny = false;
                }
            }
        }
    }

    // Krzywa kardynalna (DrawCurve)
    public class KrzywaKardynalna : Punkt
    {
        protected Point[] PunktyKrzywej;
        protected int LiczbaPunktow;

        public KrzywaKardynalna(int x, int y, Point[] punkty) : base(x, y)
        {
            Figura = FiguraGeometryczna.TF_KrzywaKardynalna;
            PunktyKrzywej = punkty;
            LiczbaPunktow = punkty.Length;
        }

        public KrzywaKardynalna(int x, int y, Point[] punkty, Color kolor, DashStyle stylLinii, float grubośćLinii)
            : this(x, y, punkty)
        {
            UstalAtrybutyGraficzne(kolor, stylLinii, grubośćLinii);
        }

        public override void Wykreś(Graphics Rysownica)
        {
            using (Pen Pióro = new Pen(Kolor, GrubośćLinii))
            {
                Pióro.DashStyle = StylLinii;
                if (LiczbaPunktow >= 3)
                    Rysownica.DrawCurve(Pióro, PunktyKrzywej);
                Widoczny = true;
            }
        }

        public override void Wymaż(Control Kontrolka, Graphics Rysownica)
        {
            if (Widoczny)
            {
                using (Pen Pióro = new Pen(Kontrolka.BackColor, GrubośćLinii))
                {
                    Pióro.DashStyle = StylLinii;
                    if (LiczbaPunktow >= 3)
                        Rysownica.DrawCurve(Pióro, PunktyKrzywej);
                    Widoczny = false;
                }
            }
        }
    }
}