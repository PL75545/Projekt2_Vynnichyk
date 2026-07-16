using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ProjektNr2_Vynnichyk_75545
{
    public partial class laboratorium : Form
    {
        const int Margines = 10;
        Graphics Rysownica;
        Punkt[] TFG;
        ushort IndexTFG;

        public laboratorium()
        {
            InitializeComponent();

            this.Location = new Point(Screen.PrimaryScreen.Bounds.X + Margines, Screen.PrimaryScreen.Bounds.Y + Margines);
            this.Width = (int)(Screen.PrimaryScreen.Bounds.Width * 0.85f);
            this.Height = (int)(Screen.PrimaryScreen.Bounds.Height * 0.8f);
            this.StartPosition = FormStartPosition.Manual;
            this.AutoScroll = true;

            pbRysownica.Location = new Point(this.Location.X + 20 * Margines, this.Location.Y + 5 * Margines);
            pbRysownica.Image = new Bitmap(pbRysownica.Width, pbRysownica.Height);
            Rysownica = Graphics.FromImage(pbRysownica.Image);
        }

        private void LaboratoriumNr2_Load(object sender, EventArgs e)
        {
            clbFiguryGeometryczne.Location = new Point(pbRysownica.Right + Margines, pbRysownica.Top);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            ushort LiczbaWybranychFG;
            errorProvider1.Dispose();

            if (!ushort.TryParse(txtN.Text, out LiczbaWybranychFG))
            {
                errorProvider1.SetError(txtN, "BŁĄD: W zapisie liczby figur wystąpił niedozwolony znak!");
                return;
            }

            if (clbFiguryGeometryczne.CheckedItems.Count > 0)
            {
                txtN.Enabled = false;
                btnStart.Enabled = false;
            }
            else
            {
                errorProvider1.SetError(clbFiguryGeometryczne, "BŁĄD: Musisz wybrać co najmniej jedną figurę geometryczną!");
                return;
            }

            TFG = new Punkt[LiczbaWybranychFG];
            IndexTFG = 0;

            int Xmax = pbRysownica.Width;
            int Ymax = pbRysownica.Height;
            int Xp, Yp;
            Color Kolor;
            float GrubośćLinii;
            DashStyle StylLinii;

            CheckedListBox.CheckedItemCollection WybraneFigury = clbFiguryGeometryczne.CheckedItems;
            Random rnd = new Random();

            for (int i = 0; i < LiczbaWybranychFG; i++)
            {
                Xp = rnd.Next(Margines, Xmax - Margines);
                Yp = rnd.Next(Margines, Ymax - Margines);
                Kolor = Color.FromArgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));
                GrubośćLinii = (float)(rnd.NextDouble() * (5.0 - 0.5) + 0.5);
                StylLinii = (DashStyle)rnd.Next(0, 5);

                int wylosowanyIndeks = rnd.Next(WybraneFigury.Count);
                string nazwaFigury = WybraneFigury[wylosowanyIndeks].ToString().Trim();

                if (nazwaFigury == "Punkt")
                {
                    TFG[i] = new Punkt(Xp, Yp, Kolor);
                }
                else if (nazwaFigury == "Linia")
                {
                    int Xk = rnd.Next(Margines, Xmax - Margines);
                    int Yk = rnd.Next(Margines, Ymax - Margines);
                    TFG[i] = new Linia(Xp, Yp, Xk, Yk, Kolor, StylLinii, GrubośćLinii);
                }
                else if (nazwaFigury == "Elipsa")
                {
                    int osDuza = rnd.Next(20, 100);
                    int osMala = rnd.Next(20, 100);
                    TFG[i] = new Elipsa(Xp, Yp, osDuza, osMala);
                }
                else if (nazwaFigury == "Okrąg")
                {
                    int promien = rnd.Next(10, 50);
                    TFG[i] = new Okrąg(Xp, Yp, promien);
                }
                else if (nazwaFigury == "Prostokąt")
                {
                    int szer = rnd.Next(20, 100);
                    int wys = rnd.Next(20, 100);
                    TFG[i] = new Prostokąt(Xp, Yp, szer, wys);
                }
                else if (nazwaFigury == "Kwadrat")
                {
                    int bok = rnd.Next(20, 80);
                    TFG[i] = new Kwadrat(Xp, Yp, bok);
                }
                else if (nazwaFigury == "Wielokąt")
                {
                    int promien = rnd.Next(20, 60);
                    int liczbaBokow = rnd.Next(3, 9);
                    TFG[i] = new Wielokąt(Xp, Yp, promien, liczbaBokow);
                }
                else
                {
                    TFG[i] = new Punkt(Xp, Yp, Kolor);
                }

                TFG[i].UstalAtrybutyGraficzne(Kolor, StylLinii, GrubośćLinii);
                TFG[i].Wykreś(Rysownica);
            }

            pbRysownica.Refresh();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (TFG == null || TFG.Length == 0) return;

            Rysownica.Clear(pbRysownica.BackColor);
            int Xmax = pbRysownica.Width;
            int Ymax = pbRysownica.Height;

            txtIndexTFG.Text = IndexTFG.ToString();
            TFG[IndexTFG].PrzesuńDoNowegoXY(pbRysownica, Rysownica, Xmax / 2, Ymax / 2);
            pbRysownica.Refresh();

            IndexTFG++;
            if (IndexTFG >= TFG.Length)
            {
                IndexTFG = 0;
            }
        }

        private void pbRysownica_MouseMove(object sender, MouseEventArgs e)
        {
            lblX.Text = e.X.ToString();
            lblY.Text = e.Y.ToString();
        }

        private void btnPrzeseń_Click(object sender, EventArgs e)
        {
            if (TFG == null) return;

            Rysownica.Clear(pbRysownica.BackColor);
            Random rnd = new Random();

            foreach (Punkt figura in TFG)
            {
                if (figura != null)
                {
                    int noweX = rnd.Next(Margines, pbRysownica.Width - Margines);
                    int noweY = rnd.Next(Margines, pbRysownica.Height - Margines);
                    figura.PrzesuńDoNowegoXY(pbRysownica, Rysownica, noweX, noweY);
                }
            }
            pbRysownica.Refresh();
        }

        private void btnZmianaAtrybutu_Click(object sender, EventArgs e)
        {
            if (TFG == null) return;

            Rysownica.Clear(pbRysownica.BackColor);
            Random rnd = new Random();

            foreach (Punkt figura in TFG)
            {
                if (figura != null)
                {
                    Color nowyKolor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
                    DashStyle nowyStyl = (DashStyle)rnd.Next(0, 5);
                    float nowaGrubosc = (float)(rnd.NextDouble() * 4 + 1);

                    figura.UstalAtrybutyGraficzne(nowyKolor, nowyStyl, nowaGrubosc);
                    figura.Wykreś(Rysownica);
                }
            }
            pbRysownica.Refresh();
        }

        private void rdbZegarowy_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbZegarowy.Checked)
            {
                timer1.Enabled = true;
                btnNastepny.Enabled = false;
                btnPoprzedni.Enabled = false;
            }
        }

        private void rdbPrzyciskowy_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPrzyciskowy.Checked)
            {
                timer1.Enabled = false;
                btnNastepny.Enabled = true;
                btnPoprzedni.Enabled = true;
            }
        }

        private void btnWylaczSlajder_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            Rysownica.Clear(pbRysownica.BackColor);
            pbRysownica.Refresh();

            rdbPrzyciskowy.Checked = true;
            txtN.Enabled = true;
            clbFiguryGeometryczne.Enabled = true;
            btnStart.Enabled = true;
        }

        private void btnNastepny_Click(object sender, EventArgs e)
        {
            if (TFG == null || TFG.Length == 0) return;

            Rysownica.Clear(pbRysownica.BackColor);

            IndexTFG++;
            if (IndexTFG >= TFG.Length) IndexTFG = 0;

            txtIndexTFG.Text = IndexTFG.ToString();
            TFG[IndexTFG].PrzesuńDoNowegoXY(pbRysownica, Rysownica, pbRysownica.Width / 2, pbRysownica.Height / 2);

            tbX.Maximum = pbRysownica.Width;
            tbY.Maximum = pbRysownica.Height;

            tbX.Value = TFG[IndexTFG].X;
            tbY.Value = TFG[IndexTFG].Y;

            if ((decimal)TFG[IndexTFG].GrubośćLinii <= numGruboscLinii.Maximum)
            {
                numGruboscLinii.Value = (decimal)TFG[IndexTFG].GrubośćLinii;
            }
            else
            {
                numGruboscLinii.Value = numGruboscLinii.Maximum;
            }

            pbRysownica.Refresh();
        }

        private void btnPoprzedni_Click(object sender, EventArgs e)
        {
            if (TFG == null || TFG.Length == 0) return;

            Rysownica.Clear(pbRysownica.BackColor);

            if (IndexTFG == 0) IndexTFG = (ushort)(TFG.Length - 1);
            else IndexTFG--;

            txtIndexTFG.Text = IndexTFG.ToString();
            TFG[IndexTFG].PrzesuńDoNowegoXY(pbRysownica, Rysownica, pbRysownica.Width / 2, pbRysownica.Height / 2);

            tbX.Maximum = pbRysownica.Width;
            tbY.Maximum = pbRysownica.Height;

            tbX.Value = TFG[IndexTFG].X;
            tbY.Value = TFG[IndexTFG].Y;

            if ((decimal)TFG[IndexTFG].GrubośćLinii <= numGruboscLinii.Maximum)
            {
                numGruboscLinii.Value = (decimal)TFG[IndexTFG].GrubośćLinii;
            }
            else
            {
                numGruboscLinii.Value = numGruboscLinii.Maximum;
            }

            pbRysownica.Refresh();
        }

        private void tbX_Scroll(object sender, EventArgs e)
        {
            if (TFG == null || IndexTFG >= TFG.Length || TFG[IndexTFG] == null) return;

            // Zapisanie aktualnej pozycji Y
            int aktualneY = TFG[IndexTFG].Y;

            // Przesunięcie tylko X
            TFG[IndexTFG].PrzesuńDoNowegoXY(pbRysownica, Rysownica, tbX.Value, aktualneY);
            pbRysownica.Refresh();
        }

        private void tbY_Scroll(object sender, EventArgs e)
        {
            if (TFG == null || IndexTFG >= TFG.Length || TFG[IndexTFG] == null) return;

            // Zapisanie aktualnej pozycji X
            int aktualneX = TFG[IndexTFG].X;

            // Przesunięcie tylko Y
            TFG[IndexTFG].PrzesuńDoNowegoXY(pbRysownica, Rysownica, aktualneX, tbY.Value);
            pbRysownica.Refresh();
        }

        // ==================== ZMIANA ATRYBUTÓW Z PRZERYSOWANIEM WSZYSTKICH FIGUR ====================

        private void btnKolorLinii_Click(object sender, EventArgs e)
        {
            if (TFG == null || IndexTFG >= TFG.Length || TFG[IndexTFG] == null) return;

            using (ColorDialog oknoKoloru = new ColorDialog())
            {
                if (oknoKoloru.ShowDialog() == DialogResult.OK)
                {
                    TFG[IndexTFG].UstalAtrybutyGraficzne(oknoKoloru.Color, TFG[IndexTFG].StylLinii, TFG[IndexTFG].GrubośćLinii);

                    // Przerysowanie WSZYSTKICH figur
                    Rysownica.Clear(pbRysownica.BackColor);
                    foreach (Punkt figura in TFG)
                    {
                        if (figura != null && figura.Widoczny)
                        {
                            figura.Wykreś(Rysownica);
                        }
                    }
                    pbRysownica.Refresh();
                }
            }
        }

        private void cmbStylLinii_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TFG == null || IndexTFG >= TFG.Length || TFG[IndexTFG] == null) return;

            DashStyle nowyStyl = DashStyle.Solid;
            switch (cmbStylLinii.SelectedIndex)
            {
                case 0: nowyStyl = DashStyle.Solid; break;
                case 1: nowyStyl = DashStyle.Dash; break;
                case 2: nowyStyl = DashStyle.Dot; break;
                case 3: nowyStyl = DashStyle.DashDot; break;
                case 4: nowyStyl = DashStyle.DashDotDot; break;
            }

            TFG[IndexTFG].UstalAtrybutyGraficzne(TFG[IndexTFG].Kolor, nowyStyl, TFG[IndexTFG].GrubośćLinii);

            // Przerysowanie WSZYSTKICH figur
            Rysownica.Clear(pbRysownica.BackColor);
            foreach (Punkt figura in TFG)
            {
                if (figura != null && figura.Widoczny)
                {
                    figura.Wykreś(Rysownica);
                }
            }
            pbRysownica.Refresh();
        }

        private void numGruboscLinii_ValueChanged(object sender, EventArgs e)
        {
            if (TFG == null || IndexTFG >= TFG.Length || TFG[IndexTFG] == null) return;

            float nowaGrubosc = (float)numGruboscLinii.Value;
            TFG[IndexTFG].UstalAtrybutyGraficzne(TFG[IndexTFG].Kolor, TFG[IndexTFG].StylLinii, nowaGrubosc);

            // Przerysowanie WSZYSTKICH figur
            Rysownica.Clear(pbRysownica.BackColor);
            foreach (Punkt figura in TFG)
            {
                if (figura != null && figura.Widoczny)
                {
                    figura.Wykreś(Rysownica);
                }
            }
            pbRysownica.Refresh();
        }

        // ==================== MENU ====================

        private void restartProgramuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void exitZFormularzaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void kolorTłaRysownicyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog oknoKoloruTla = new ColorDialog())
            {
                if (oknoKoloruTla.ShowDialog() == DialogResult.OK)
                {
                    pbRysownica.BackColor = oknoKoloruTla.Color;
                    Rysownica.Clear(pbRysownica.BackColor);

                    // Przerysowanie WSZYSTKICH figur
                    if (TFG != null)
                    {
                        foreach (Punkt figura in TFG)
                        {
                            if (figura != null && figura.Widoczny)
                            {
                                figura.Wykreś(Rysownica);
                            }
                        }
                    }
                    pbRysownica.Refresh();
                }
            }
        }

        private void stylLiniiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TFG == null || IndexTFG >= TFG.Length || TFG[IndexTFG] == null) return;

            int aktualnyIndeks = (int)TFG[IndexTFG].StylLinii;
            aktualnyIndeks = (aktualnyIndeks + 1) % 5;
            DashStyle nowyStyl = (DashStyle)aktualnyIndeks;

            TFG[IndexTFG].UstalAtrybutyGraficzne(TFG[IndexTFG].Kolor, nowyStyl, TFG[IndexTFG].GrubośćLinii);
            cmbStylLinii.SelectedIndex = aktualnyIndeks;

            // Przerysowanie WSZYSTKICH figur
            Rysownica.Clear(pbRysownica.BackColor);
            foreach (Punkt figura in TFG)
            {
                if (figura != null && figura.Widoczny)
                {
                    figura.Wykreś(Rysownica);
                }
            }
            pbRysownica.Refresh();
        }

        private void grubośćLiniiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TFG == null || IndexTFG >= TFG.Length || TFG[IndexTFG] == null) return;

            float nowaGrubosc = TFG[IndexTFG].GrubośćLinii + 1.0f;
            if (nowaGrubosc > 10.0f) nowaGrubosc = 1.0f;

            TFG[IndexTFG].UstalAtrybutyGraficzne(TFG[IndexTFG].Kolor, TFG[IndexTFG].StylLinii, nowaGrubosc);
            numGruboscLinii.Value = (decimal)nowaGrubosc;

            // Przerysowanie WSZYSTKICH figur
            Rysownica.Clear(pbRysownica.BackColor);
            foreach (Punkt figura in TFG)
            {
                if (figura != null && figura.Widoczny)
                {
                    figura.Wykreś(Rysownica);
                }
            }
            pbRysownica.Refresh();
        }

        // ==================== ZAMYKANIE FORMULARZA ====================

        private void LaboratoriumNr2_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult wynik = MessageBox.Show("Czy na pewno chcesz zamknąć ten formularz?",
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