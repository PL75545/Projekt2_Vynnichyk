using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ProjektNr2_Vynnichyk_75545
{
    public partial class indywidualny : Form
    {
        // Inicjały autora: mv (Mykola Vynnichyk)
        private const int mvMargines = 10;
        private Graphics mvRysownica;
        private List<Punkt> mvLFG;           // Lista Figur Geometrycznych
        private Point mvPunktStartowy;       // Punkt początkowy (MouseDown)
        private int mvIndeksAktualny = 0;    // Aktualny indeks dla slajdera
        private Random mvLosuj = new Random();
        private Color mvKolorAktualny = Color.Black;
        private DashStyle mvStylAktualny = DashStyle.Solid;
        private float mvGruboscAktualna = 2.0f;

        public indywidualny()
        {
            InitializeComponent();
            mvLFG = new List<Punkt>();

            // Ustawienia formularza
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Projekt Indywidualny Nr 2 - Kreślenie linii i krzywych myszą";

            // Inicjalizacja rysownicy
            if (pbRysownica != null)
            {
                pbRysownica.Image = new Bitmap(pbRysownica.Width, pbRysownica.Height);
                mvRysownica = Graphics.FromImage(pbRysownica.Image);
                mvRysownica.Clear(pbRysownica.BackColor);
            }

            // Domyślne wartości kontrolek
            if (cmbStylLinii != null) cmbStylLinii.SelectedIndex = 0;
            if (numGruboscLinii != null) numGruboscLinii.Value = 2;
            if (rdbLinia != null) rdbLinia.Checked = true;

            mvKolorAktualny = Color.Black;
            mvStylAktualny = DashStyle.Solid;
            mvGruboscAktualna = 2.0f;
        }

        private void indywidualny_Load(object sender, EventArgs e)
        {
            if (tbX != null && pbRysownica != null)
            {
                tbX.Maximum = pbRysownica.Width;
                tbY.Maximum = pbRysownica.Height;
            }
            mvOdswiezInformacje();
        }

        // ==================== OBSŁUGA MYSZY ====================

        private void pbRysownica_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mvPunktStartowy = e.Location;
                mvAktualizujWspolrzedne(e.Location.X, e.Location.Y);
            }
        }

        private void pbRysownica_MouseMove(object sender, MouseEventArgs e)
        {
            mvAktualizujWspolrzedne(e.Location.X, e.Location.Y);
        }

        private void pbRysownica_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            int x1 = mvPunktStartowy.X;
            int y1 = mvPunktStartowy.Y;
            int x2 = e.Location.X;
            int y2 = e.Location.Y;

            int lewyGornyX = Math.Min(x1, x2);
            int lewyGornyY = Math.Min(y1, y2);
            int szerokosc = Math.Abs(x1 - x2);
            int wysokosc = Math.Abs(y1 - y2);

            // Losowanie koloru
            mvKolorAktualny = Color.FromArgb(mvLosuj.Next(256), mvLosuj.Next(256), mvLosuj.Next(256));

            Punkt nowaFigura = null;

            // Tworzenie odpowiedniej figury na podstawie wybranego RadioButton
            if (rdbLinia.Checked)
            {
                nowaFigura = new Linia(x1, y1, x2, y2, mvKolorAktualny, mvStylAktualny, mvGruboscAktualna);
            }
            else if (rdbKrzywaBeziera.Checked)
            {
                // Punkty kontrolne dla krzywej Beziera
                int xCtrl1 = (x1 + x2) / 2;
                int yCtrl1 = y1 - 50;
                int xCtrl2 = (x1 + x2) / 2;
                int yCtrl2 = y2 + 50;
                nowaFigura = new KrzywaBeziera(x1, y1, xCtrl1, yCtrl1, xCtrl2, yCtrl2, x2, y2,
                                               mvKolorAktualny, mvStylAktualny, mvGruboscAktualna);
            }
            else if (rdbLukElipsy.Checked)
            {
                float katPoczatkowy = 0;
                float katSrodkowy = 180;
                nowaFigura = new ŁukElipsy(lewyGornyX, lewyGornyY, szerokosc, wysokosc,
                                           katPoczatkowy, katSrodkowy, mvKolorAktualny, mvStylAktualny, mvGruboscAktualna);
            }
            else if (rdbWycinekElipsy.Checked)
            {
                float katPoczatkowy = 0;
                float katSrodkowy = 90;
                nowaFigura = new WycinekElipsy(lewyGornyX, lewyGornyY, szerokosc, wysokosc,
                                              katPoczatkowy, katSrodkowy, mvKolorAktualny, mvStylAktualny, mvGruboscAktualna);
            }
            else if (rdbKrzywaKardynalna.Checked)
            {
                // Dla krzywej kardynalnej potrzebujemy co najmniej 3 punkty
                Point[] punkty = new Point[] {
                    new Point(x1, y1),
                    new Point((x1 + x2) / 2, (y1 + y2) / 2 - 30),
                    new Point(x2, y2)
                };
                nowaFigura = new KrzywaKardynalna(lewyGornyX, lewyGornyY, punkty,
                                                  mvKolorAktualny, mvStylAktualny, mvGruboscAktualna);
            }

            if (nowaFigura != null)
            {
                mvLFG.Add(nowaFigura);
                nowaFigura.Wykreś(mvRysownica);
                pbRysownica.Refresh();
                mvOdswiezInformacje();
            }
        }

        // ==================== SŁAJDER ====================

        private void btnNastepny_Click(object sender, EventArgs e)
        {
            if (mvLFG.Count == 0) return;

            mvWyczyscRysownice();

            mvIndeksAktualny++;
            if (mvIndeksAktualny >= mvLFG.Count) mvIndeksAktualny = 0;

            mvWyswietlAktualnaFigure();
        }

        private void btnPoprzedni_Click(object sender, EventArgs e)
        {
            if (mvLFG.Count == 0) return;

            mvWyczyscRysownice();

            mvIndeksAktualny--;
            if (mvIndeksAktualny < 0) mvIndeksAktualny = mvLFG.Count - 1;

            mvWyswietlAktualnaFigure();
        }

        private void mvWyswietlAktualnaFigure()
        {
            if (mvLFG.Count == 0 || mvIndeksAktualny >= mvLFG.Count) return;

            Punkt figura = mvLFG[mvIndeksAktualny];

            // Przesunięcie figury na środek Rysownicy
            int srodekX = pbRysownica.Width / 2;
            int srodekY = pbRysownica.Height / 2;

            figura.PrzesuńDoNowegoXY(pbRysownica, mvRysownica, srodekX, srodekY);

            // Aktualizacja kontrolek
            txtIndeksLFG.Text = mvIndeksAktualny.ToString();
            lblCount.Text = $" / {mvLFG.Count}";

            // Aktualizacja TrackBarów
            if (tbX != null)
            {
                tbX.Value = Math.Min(Math.Max(figura.X, tbX.Minimum), tbX.Maximum);
                tbY.Value = Math.Min(Math.Max(figura.Y, tbY.Minimum), tbY.Maximum);
            }

            // Aktualizacja atrybutów w kontrolkach
            numGruboscLinii.Value = (decimal)figura.GrubośćLinii;
            mvKolorAktualny = figura.Kolor;
            mvStylAktualny = figura.StylLinii;
            mvGruboscAktualna = figura.GrubośćLinii;

            // Aktualizacja ComboBox (styl linii)
            switch (figura.StylLinii)
            {
                case DashStyle.Solid: cmbStylLinii.SelectedIndex = 0; break;
                case DashStyle.Dash: cmbStylLinii.SelectedIndex = 1; break;
                case DashStyle.Dot: cmbStylLinii.SelectedIndex = 2; break;
                case DashStyle.DashDot: cmbStylLinii.SelectedIndex = 3; break;
                case DashStyle.DashDotDot: cmbStylLinii.SelectedIndex = 4; break;
            }

            pbRysownica.Refresh();
        }

        private void rdbZegarowy_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbZegarowy.Checked)
            {
                timerSlajder.Enabled = true;
                btnNastepny.Enabled = false;
                btnPoprzedni.Enabled = false;
            }
        }

        private void rdbPrzyciskowy_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPrzyciskowy.Checked)
            {
                timerSlajder.Enabled = false;
                btnNastepny.Enabled = true;
                btnPoprzedni.Enabled = true;
            }
        }

        private void timerSlajder_Tick(object sender, EventArgs e)
        {
            btnNastepny_Click(null, null);
        }

        private void btnWylaczSlajder_Click(object sender, EventArgs e)
        {
            timerSlajder.Enabled = false;
            rdbPrzyciskowy.Checked = true;
            mvWyczyscRysownice();
            pbRysownica.Refresh();
        }

        // ==================== ZMIANA ATRYBUTÓW ====================

        private void btnKolorLinii_Click(object sender, EventArgs e)
        {
            using (ColorDialog oknoKoloru = new ColorDialog())
            {
                if (oknoKoloru.ShowDialog() == DialogResult.OK)
                {
                    mvKolorAktualny = oknoKoloru.Color;

                    if (mvLFG.Count > 0 && mvIndeksAktualny < mvLFG.Count)
                    {
                        mvLFG[mvIndeksAktualny].UstalAtrybutyGraficzne(mvKolorAktualny, mvStylAktualny, mvGruboscAktualna);
                        mvWyczyscRysownice();
                        mvLFG[mvIndeksAktualny].Wykreś(mvRysownica);
                        pbRysownica.Refresh();
                    }
                }
            }
        }

        private void cmbStylLinii_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbStylLinii.SelectedIndex)
            {
                case 0: mvStylAktualny = DashStyle.Solid; break;
                case 1: mvStylAktualny = DashStyle.Dash; break;
                case 2: mvStylAktualny = DashStyle.Dot; break;
                case 3: mvStylAktualny = DashStyle.DashDot; break;
                case 4: mvStylAktualny = DashStyle.DashDotDot; break;
            }

            if (mvLFG.Count > 0 && mvIndeksAktualny < mvLFG.Count)
            {
                mvLFG[mvIndeksAktualny].UstalAtrybutyGraficzne(mvKolorAktualny, mvStylAktualny, mvGruboscAktualna);
                mvWyczyscRysownice();
                mvLFG[mvIndeksAktualny].Wykreś(mvRysownica);
                pbRysownica.Refresh();
            }
        }

        private void numGruboscLinii_ValueChanged(object sender, EventArgs e)
        {
            mvGruboscAktualna = (float)numGruboscLinii.Value;

            if (mvLFG.Count > 0 && mvIndeksAktualny < mvLFG.Count)
            {
                mvLFG[mvIndeksAktualny].UstalAtrybutyGraficzne(mvKolorAktualny, mvStylAktualny, mvGruboscAktualna);
                mvWyczyscRysownice();
                mvLFG[mvIndeksAktualny].Wykreś(mvRysownica);
                pbRysownica.Refresh();
            }
        }

        // ==================== PRZESUWANIE (TRACKBAR) ====================

        private void tbX_Scroll(object sender, EventArgs e)
        {
            if (mvLFG.Count == 0 || mvIndeksAktualny >= mvLFG.Count) return;

            Punkt figura = mvLFG[mvIndeksAktualny];
            figura.PrzesuńDoNowegoXY(pbRysownica, mvRysownica, tbX.Value, figura.Y);
            pbRysownica.Refresh();
        }

        private void tbY_Scroll(object sender, EventArgs e)
        {
            if (mvLFG.Count == 0 || mvIndeksAktualny >= mvLFG.Count) return;

            Punkt figura = mvLFG[mvIndeksAktualny];
            figura.PrzesuńDoNowegoXY(pbRysownica, mvRysownica, figura.X, tbY.Value);
            pbRysownica.Refresh();
        }

        // ==================== USUWANIE ====================

        private void btnUsunWszystkie_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Czy na pewno chcesz usunąć wszystkie figury?", "Potwierdzenie",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                mvLFG.Clear();
                mvWyczyscRysownice();
                mvIndeksAktualny = 0;
                mvOdswiezInformacje();
                pbRysownica.Refresh();
            }
        }

        // ==================== FUNKCJE POMOCNICZE ====================

        private void mvWyczyscRysownice()
        {
            if (mvRysownica != null)
                mvRysownica.Clear(pbRysownica.BackColor);
        }

        private void mvAktualizujWspolrzedne(int x, int y)
        {
            if (lblX != null) lblX.Text = x.ToString();
            if (lblY != null) lblY.Text = y.ToString();
        }

        private void mvOdswiezInformacje()
        {
            txtIndeksLFG.Text = mvIndeksAktualny.ToString();
            lblCount.Text = mvLFG.Count > 0 ? $" / {mvLFG.Count}" : " / 0";

            bool czyCosJest = mvLFG.Count > 0;

            if (tbX != null) tbX.Enabled = czyCosJest;
            if (tbY != null) tbY.Enabled = czyCosJest;
            if (btnNastepny != null) btnNastepny.Enabled = czyCosJest;
            if (btnPoprzedni != null) btnPoprzedni.Enabled = czyCosJest;
            if (btnWylaczSlajder != null) btnWylaczSlajder.Enabled = czyCosJest;
            if (btnKolorLinii != null) btnKolorLinii.Enabled = czyCosJest;
            if (cmbStylLinii != null) cmbStylLinii.Enabled = czyCosJest;
            if (numGruboscLinii != null) numGruboscLinii.Enabled = czyCosJest;
            if (btnUsunWszystkie != null) btnUsunWszystkie.Enabled = true;
        }

        // ==================== MENU (OBSŁUGA ZDARZEŃ) ====================

        private void restartProgramuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void exitZFormularzaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ==================== ZAMYKANIE FORMULARZA ====================

        private void indywidualny_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult wynik = MessageBox.Show("Czy na pewno chcesz zamknąć ten formularz i wrócić do formularza głównego?",
                this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (wynik == DialogResult.Yes)
            {
                foreach (Form formularz in Application.OpenForms)
                {
                    if (formularz is koktpit)
                    {
                        this.Hide();
                        formularz.Show();
                        return;
                    }
                }
            }
            else
            {
                e.Cancel = true;
            }
        }
    }
}