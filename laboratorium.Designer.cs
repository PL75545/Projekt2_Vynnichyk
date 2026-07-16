namespace ProjektNr2_Vynnichyk_75545
{
    partial class laboratorium
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.txtN = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnPrzeseń = new System.Windows.Forms.Button();
            this.btnZmianaAtrybutu = new System.Windows.Forms.Button();
            this.pbRysownica = new System.Windows.Forms.PictureBox();
            this.clbFiguryGeometryczne = new System.Windows.Forms.CheckedListBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.txtIndexTFG = new System.Windows.Forms.TextBox();
            this.lblWspolrzedne = new System.Windows.Forms.Label();
            this.lblX = new System.Windows.Forms.Label();
            this.lblY = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnWylaczSlajder = new System.Windows.Forms.Button();
            this.rdbPrzyciskowy = new System.Windows.Forms.RadioButton();
            this.rdbZegarowy = new System.Windows.Forms.RadioButton();
            this.btnNastepny = new System.Windows.Forms.Button();
            this.btnPoprzedni = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tbY = new System.Windows.Forms.TrackBar();
            this.tbX = new System.Windows.Forms.TrackBar();
            this.btnKolorLinii = new System.Windows.Forms.Button();
            this.cmbStylLinii = new System.Windows.Forms.ComboBox();
            this.numGruboscLinii = new System.Windows.Forms.NumericUpDown();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.plikToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.restartProgramuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitZFormularzaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.koloryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kolorTłaRysownicyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.atrybutyLiniiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stylLiniiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gruboscLiniiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pbRysownica)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGruboscLinii)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Podaj liczbę figur do prezentacji";
            // 
            // txtN
            // 
            this.txtN.Location = new System.Drawing.Point(30, 89);
            this.txtN.Name = "txtN";
            this.txtN.Size = new System.Drawing.Size(134, 20);
            this.txtN.TabIndex = 1;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(30, 116);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(134, 34);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnPrzeseń
            // 
            this.btnPrzeseń.Location = new System.Drawing.Point(30, 157);
            this.btnPrzeseń.Name = "btnPrzeseń";
            this.btnPrzeseń.Size = new System.Drawing.Size(134, 32);
            this.btnPrzeseń.TabIndex = 3;
            this.btnPrzeseń.Text = "Przesuń";
            this.btnPrzeseń.UseVisualStyleBackColor = true;
            this.btnPrzeseń.Click += new System.EventHandler(this.btnPrzeseń_Click);
            // 
            // btnZmianaAtrybutu
            // 
            this.btnZmianaAtrybutu.Location = new System.Drawing.Point(30, 196);
            this.btnZmianaAtrybutu.Name = "btnZmianaAtrybutu";
            this.btnZmianaAtrybutu.Size = new System.Drawing.Size(134, 27);
            this.btnZmianaAtrybutu.TabIndex = 4;
            this.btnZmianaAtrybutu.Text = "Zmień atrybuty";
            this.btnZmianaAtrybutu.UseVisualStyleBackColor = true;
            this.btnZmianaAtrybutu.Click += new System.EventHandler(this.btnZmianaAtrybutu_Click);
            // 
            // pbRysownica
            // 
            this.pbRysownica.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pbRysownica.Location = new System.Drawing.Point(200, 61);
            this.pbRysownica.Name = "pbRysownica";
            this.pbRysownica.Size = new System.Drawing.Size(566, 365);
            this.pbRysownica.TabIndex = 5;
            this.pbRysownica.TabStop = false;
            this.pbRysownica.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbRysownica_MouseMove);
            // 
            // clbFiguryGeometryczne
            // 
            this.clbFiguryGeometryczne.FormattingEnabled = true;
            this.clbFiguryGeometryczne.Items.AddRange(new object[] {
            "Punkt",
            "Linia",
            "Elipsa",
            "Okrąg",
            "Prostokąt",
            "Kwadrat",
            "Wielokąt"});
            this.clbFiguryGeometryczne.Location = new System.Drawing.Point(781, 61);
            this.clbFiguryGeometryczne.Name = "clbFiguryGeometryczne";
            this.clbFiguryGeometryczne.Size = new System.Drawing.Size(120, 184);
            this.clbFiguryGeometryczne.TabIndex = 6;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // txtIndexTFG
            // 
            this.txtIndexTFG.Location = new System.Drawing.Point(30, 63);
            this.txtIndexTFG.Name = "txtIndexTFG";
            this.txtIndexTFG.Size = new System.Drawing.Size(134, 20);
            this.txtIndexTFG.TabIndex = 7;
            // 
            // lblWspolrzedne
            // 
            this.lblWspolrzedne.AutoSize = true;
            this.lblWspolrzedne.Location = new System.Drawing.Point(197, 45);
            this.lblWspolrzedne.Name = "lblWspolrzedne";
            this.lblWspolrzedne.Size = new System.Drawing.Size(180, 13);
            this.lblWspolrzedne.TabIndex = 8;
            this.lblWspolrzedne.Text = "Współrzędne (x, y) położenia myszy:";
            // 
            // lblX
            // 
            this.lblX.AutoSize = true;
            this.lblX.Location = new System.Drawing.Point(380, 45);
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(0, 13);
            this.lblX.TabIndex = 18;
            // 
            // lblY
            // 
            this.lblY.AutoSize = true;
            this.lblY.Location = new System.Drawing.Point(420, 45);
            this.lblY.Name = "lblY";
            this.lblY.Size = new System.Drawing.Size(0, 13);
            this.lblY.TabIndex = 9;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnWylaczSlajder);
            this.groupBox1.Controls.Add(this.rdbPrzyciskowy);
            this.groupBox1.Controls.Add(this.rdbZegarowy);
            this.groupBox1.Location = new System.Drawing.Point(772, 251);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(129, 95);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tryb pokazu figur";
            // 
            // btnWylaczSlajder
            // 
            this.btnWylaczSlajder.Location = new System.Drawing.Point(6, 66);
            this.btnWylaczSlajder.Name = "btnWylaczSlajder";
            this.btnWylaczSlajder.Size = new System.Drawing.Size(117, 23);
            this.btnWylaczSlajder.TabIndex = 2;
            this.btnWylaczSlajder.Text = "Wyłączenie Slajdera";
            this.btnWylaczSlajder.UseVisualStyleBackColor = true;
            this.btnWylaczSlajder.Click += new System.EventHandler(this.btnWylaczSlajder_Click);
            // 
            // rdbPrzyciskowy
            // 
            this.rdbPrzyciskowy.AutoSize = true;
            this.rdbPrzyciskowy.Location = new System.Drawing.Point(18, 43);
            this.rdbPrzyciskowy.Name = "rdbPrzyciskowy";
            this.rdbPrzyciskowy.Size = new System.Drawing.Size(82, 17);
            this.rdbPrzyciskowy.TabIndex = 1;
            this.rdbPrzyciskowy.TabStop = true;
            this.rdbPrzyciskowy.Text = "przyciskowy";
            this.rdbPrzyciskowy.UseVisualStyleBackColor = true;
            this.rdbPrzyciskowy.CheckedChanged += new System.EventHandler(this.rdbPrzyciskowy_CheckedChanged);
            // 
            // rdbZegarowy
            // 
            this.rdbZegarowy.AutoSize = true;
            this.rdbZegarowy.Location = new System.Drawing.Point(18, 19);
            this.rdbZegarowy.Name = "rdbZegarowy";
            this.rdbZegarowy.Size = new System.Drawing.Size(70, 17);
            this.rdbZegarowy.TabIndex = 0;
            this.rdbZegarowy.TabStop = true;
            this.rdbZegarowy.Text = "zegarowy";
            this.rdbZegarowy.UseVisualStyleBackColor = true;
            this.rdbZegarowy.CheckedChanged += new System.EventHandler(this.rdbZegarowy_CheckedChanged);
            // 
            // btnNastepny
            // 
            this.btnNastepny.Location = new System.Drawing.Point(778, 353);
            this.btnNastepny.Name = "btnNastepny";
            this.btnNastepny.Size = new System.Drawing.Size(117, 23);
            this.btnNastepny.TabIndex = 11;
            this.btnNastepny.Text = "Następny";
            this.btnNastepny.UseVisualStyleBackColor = true;
            this.btnNastepny.Click += new System.EventHandler(this.btnNastepny_Click);
            // 
            // btnPoprzedni
            // 
            this.btnPoprzedni.Location = new System.Drawing.Point(778, 382);
            this.btnPoprzedni.Name = "btnPoprzedni";
            this.btnPoprzedni.Size = new System.Drawing.Size(117, 23);
            this.btnPoprzedni.TabIndex = 12;
            this.btnPoprzedni.Text = "Poprzedni";
            this.btnPoprzedni.UseVisualStyleBackColor = true;
            this.btnPoprzedni.Click += new System.EventHandler(this.btnPoprzedni_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tbY);
            this.groupBox2.Controls.Add(this.tbX);
            this.groupBox2.Location = new System.Drawing.Point(30, 240);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(153, 136);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Zmiana ustawień atrybutów";
            // 
            // tbY
            // 
            this.tbY.Location = new System.Drawing.Point(7, 72);
            this.tbY.Minimum = 1;
            this.tbY.Name = "tbY";
            this.tbY.Size = new System.Drawing.Size(140, 45);
            this.tbY.TabIndex = 1;
            this.tbY.Value = 1;
            this.tbY.Scroll += new System.EventHandler(this.tbY_Scroll);
            // 
            // tbX
            // 
            this.tbX.Location = new System.Drawing.Point(7, 20);
            this.tbX.Name = "tbX";
            this.tbX.Size = new System.Drawing.Size(140, 45);
            this.tbX.TabIndex = 0;
            this.tbX.Scroll += new System.EventHandler(this.tbX_Scroll);
            // 
            // btnKolorLinii
            // 
            this.btnKolorLinii.Location = new System.Drawing.Point(37, 383);
            this.btnKolorLinii.Name = "btnKolorLinii";
            this.btnKolorLinii.Size = new System.Drawing.Size(127, 23);
            this.btnKolorLinii.TabIndex = 14;
            this.btnKolorLinii.Text = "Kolor linii";
            this.btnKolorLinii.UseVisualStyleBackColor = true;
            this.btnKolorLinii.Click += new System.EventHandler(this.btnKolorLinii_Click);
            // 
            // cmbStylLinii
            // 
            this.cmbStylLinii.FormattingEnabled = true;
            this.cmbStylLinii.Items.AddRange(new object[] {
            "Solid",
            "Dash",
            "Dot",
            "DashDot",
            "DashDotDot"});
            this.cmbStylLinii.Location = new System.Drawing.Point(37, 412);
            this.cmbStylLinii.Name = "cmbStylLinii";
            this.cmbStylLinii.Size = new System.Drawing.Size(127, 21);
            this.cmbStylLinii.TabIndex = 15;
            this.cmbStylLinii.SelectedIndexChanged += new System.EventHandler(this.cmbStylLinii_SelectedIndexChanged);
            // 
            // numGruboscLinii
            // 
            this.numGruboscLinii.Location = new System.Drawing.Point(200, 432);
            this.numGruboscLinii.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numGruboscLinii.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numGruboscLinii.Name = "numGruboscLinii";
            this.numGruboscLinii.Size = new System.Drawing.Size(127, 20);
            this.numGruboscLinii.TabIndex = 16;
            this.numGruboscLinii.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numGruboscLinii.ValueChanged += new System.EventHandler(this.numGruboscLinii_ValueChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.plikToolStripMenuItem,
            this.koloryToolStripMenuItem,
            this.atrybutyLiniiToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1081, 24);
            this.menuStrip1.TabIndex = 17;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // plikToolStripMenuItem
            // 
            this.plikToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.restartProgramuToolStripMenuItem,
            this.exitZFormularzaToolStripMenuItem});
            this.plikToolStripMenuItem.Name = "plikToolStripMenuItem";
            this.plikToolStripMenuItem.Size = new System.Drawing.Size(38, 20);
            this.plikToolStripMenuItem.Text = "Plik";
            // 
            // restartProgramuToolStripMenuItem
            // 
            this.restartProgramuToolStripMenuItem.Name = "restartProgramuToolStripMenuItem";
            this.restartProgramuToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.restartProgramuToolStripMenuItem.Text = "Restart programu";
            this.restartProgramuToolStripMenuItem.Click += new System.EventHandler(this.restartProgramuToolStripMenuItem_Click);
            // 
            // exitZFormularzaToolStripMenuItem
            // 
            this.exitZFormularzaToolStripMenuItem.Name = "exitZFormularzaToolStripMenuItem";
            this.exitZFormularzaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exitZFormularzaToolStripMenuItem.Text = "Exit z formularza";
            this.exitZFormularzaToolStripMenuItem.Click += new System.EventHandler(this.exitZFormularzaToolStripMenuItem_Click);
            // 
            // koloryToolStripMenuItem
            // 
            this.koloryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kolorTłaRysownicyToolStripMenuItem});
            this.koloryToolStripMenuItem.Name = "koloryToolStripMenuItem";
            this.koloryToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.koloryToolStripMenuItem.Text = "Kolory";
            // 
            // kolorTłaRysownicyToolStripMenuItem
            // 
            this.kolorTłaRysownicyToolStripMenuItem.Name = "kolorTłaRysownicyToolStripMenuItem";
            this.kolorTłaRysownicyToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.kolorTłaRysownicyToolStripMenuItem.Text = "Kolor tła Rysownicy";
            this.kolorTłaRysownicyToolStripMenuItem.Click += new System.EventHandler(this.kolorTłaRysownicyToolStripMenuItem_Click);
            // 
            // atrybutyLiniiToolStripMenuItem
            // 
            this.atrybutyLiniiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stylLiniiToolStripMenuItem,
            this.gruboscLiniiToolStripMenuItem});
            this.atrybutyLiniiToolStripMenuItem.Name = "atrybutyLiniiToolStripMenuItem";
            this.atrybutyLiniiToolStripMenuItem.Size = new System.Drawing.Size(87, 20);
            this.atrybutyLiniiToolStripMenuItem.Text = "Atrybuty linii";
            // 
            // stylLiniiToolStripMenuItem
            // 
            this.stylLiniiToolStripMenuItem.Name = "stylLiniiToolStripMenuItem";
            this.stylLiniiToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.stylLiniiToolStripMenuItem.Text = "Styl linii";
            this.stylLiniiToolStripMenuItem.Click += new System.EventHandler(this.stylLiniiToolStripMenuItem_Click);
            // 
            // gruboscLiniiToolStripMenuItem
            // 
            this.gruboscLiniiToolStripMenuItem.Name = "gruboscLiniiToolStripMenuItem";
            this.gruboscLiniiToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.gruboscLiniiToolStripMenuItem.Text = "Grubość linii";
            this.gruboscLiniiToolStripMenuItem.Click += new System.EventHandler(this.grubośćLiniiToolStripMenuItem_Click);
            // 
            // laboratorium
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1081, 560);
            this.Controls.Add(this.lblX);
            this.Controls.Add(this.numGruboscLinii);
            this.Controls.Add(this.cmbStylLinii);
            this.Controls.Add(this.btnKolorLinii);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnPoprzedni);
            this.Controls.Add(this.btnNastepny);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblY);
            this.Controls.Add(this.lblWspolrzedne);
            this.Controls.Add(this.txtIndexTFG);
            this.Controls.Add(this.clbFiguryGeometryczne);
            this.Controls.Add(this.pbRysownica);
            this.Controls.Add(this.btnZmianaAtrybutu);
            this.Controls.Add(this.btnPrzeseń);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.txtN);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "laboratorium";
            this.Text = "Laboratorium Nr 2 - Prezentacja figur geometrycznych";
            this.Load += new System.EventHandler(this.LaboratoriumNr2_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LaboratoriumNr2_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pbRysownica)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGruboscLinii)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }


        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtN;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnPrzeseń;
        private System.Windows.Forms.Button btnZmianaAtrybutu;
        private System.Windows.Forms.PictureBox pbRysownica;
        private System.Windows.Forms.CheckedListBox clbFiguryGeometryczne;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox txtIndexTFG;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.Label lblWspolrzedne;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnWylaczSlajder;
        private System.Windows.Forms.RadioButton rdbPrzyciskowy;
        private System.Windows.Forms.RadioButton rdbZegarowy;
        private System.Windows.Forms.Button btnPoprzedni;
        private System.Windows.Forms.Button btnNastepny;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TrackBar tbX;
        private System.Windows.Forms.Button btnKolorLinii;
        private System.Windows.Forms.TrackBar tbY;
        private System.Windows.Forms.NumericUpDown numGruboscLinii;
        private System.Windows.Forms.ComboBox cmbStylLinii;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem plikToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem restartProgramuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem koloryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem atrybutyLiniiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitZFormularzaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kolorTłaRysownicyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stylLiniiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gruboscLiniiToolStripMenuItem;
        private System.Windows.Forms.Label lblX;
    }
}