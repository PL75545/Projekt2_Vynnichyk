using System;
using System.Windows.Forms;

namespace ProjektNr2_Vynnichyk_75545
{
    public partial class koktpit : Form
    {
        const int Margines = 20;

        public koktpit()
        {
            InitializeComponent();
            // sformatowanie formularza głównego
            this.Left = Screen.PrimaryScreen.Bounds.Left + Margines;
            this.Top = Screen.PrimaryScreen.Bounds.Top + Margines;
            this.Width = (int)(Screen.PrimaryScreen.Bounds.Width * 0.7F);
            this.Height = (int)(Screen.PrimaryScreen.Bounds.Height * 0.6F);
            this.StartPosition = FormStartPosition.Manual;
            this.AutoScroll = true;
            this.Text = "Kokpit Projektu Nr 2 - Vynnichyk 75545";
        }

        private void btnlab_Click(object sender, EventArgs e)
        {
            // szukanie formularza laboratorium w kolekcji OpenForms
            foreach (Form ZnalezionyFormularz in Application.OpenForms)
            {
                if (ZnalezionyFormularz is laboratorium)
                {
                    this.Hide();
                    ZnalezionyFormularz.Show();
                    return;
                }
            }

            // utworzenie nowego formularza laboratorium
            laboratorium NowyFormularz = new laboratorium();
            this.Hide();
            NowyFormularz.Show();
        }

        private void btnindyw_Click(object sender, EventArgs e)
        {
            // szukanie formularza indywidualny w kolekcji OpenForms
            foreach (Form ZnalezionyFormularz in Application.OpenForms)
            {
                if (ZnalezionyFormularz is indywidualny)
                {
                    this.Hide();
                    ZnalezionyFormularz.Show();
                    return;
                }
            }

            // utworzenie nowego formularza indywidualnego
            indywidualny NowyFormularz = new indywidualny();
            this.Hide();
            NowyFormularz.Show();
        }

        private void koktpit_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult wynik = MessageBox.Show("Czy na pewno chcesz zamknąć program?",
                this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (wynik == DialogResult.Yes)
            {
                Application.ExitThread();
            }
            else
            {
                e.Cancel = true;
            }
        }
    }
}








