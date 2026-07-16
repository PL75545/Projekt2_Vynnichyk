namespace ProjektNr2_Vynnichyk_75545
{
    partial class indywidualny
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
            this.pbRysownica = new System.Windows.Forms.PictureBox();
            this.grbWyborFigury = new System.Windows.Forms.GroupBox();
            this.rdbKrzywaKardynalna = new System.Windows.Forms.RadioButton();
            this.rdbWycinekElipsy = new System.Windows.Forms.RadioButton();
            this.rdbLukElipsy = new System.Windows.Forms.RadioButton();
            this.rdbKrzywaBeziera = new System.Windows.Forms.RadioButton();
            this.rdbLinia = new System.Windows.Forms.RadioButton();
            this.grbAtrybuty = new System.Windows.Forms.GroupBox();
            this.btnKolorLinii = new System.Windows.Forms.Button();
            this.cmbStylLinii = new System.Windows.Forms.ComboBox();
            this.numGruboscLinii = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grbSlajder = new System.Windows.Forms.GroupBox();
            this.btnWylaczSlajder = new System.Windows.Forms.Button();
            this.rdbPrzyciskowy = new System.Windows.Forms.RadioButton();
            this.rdbZegarowy = new System.Windows.Forms.RadioButton();
            this.btnNastepny = new System.Windows.Forms.Button();
            this.btnPoprzedni = new System.Windows.Forms.Button();
            this.txtIndeksLFG = new System.Windows.Forms.TextBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnUsunWszystkie = new System.Windows.Forms.Button();
            this.grbRuch = new System.Windows.Forms.GroupBox();
            this.tbY = new System.Windows.Forms.TrackBar();
            this.tbX = new System.Windows.Forms.TrackBar();
            this.lblWspolrzedne = new System.Windows.Forms.Label();
            this.lblX = new System.Windows.Forms.Label();
            this.lblY = new System.Windows.Forms.Label();
            this.timerSlajder = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.plikToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.restartProgramuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitZFormularzaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pbRysownica)).BeginInit();
            this.grbWyborFigury.SuspendLayout();
            this.grbAtrybuty.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGruboscLinii)).BeginInit();
            this.grbSlajder.SuspendLayout();
            this.grbRuch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbX)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pbRysownica
            // 
            this.pbRysownica.BackColor = System.Drawing.Color.White;
            this.pbRysownica.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pbRysownica.Location = new System.Drawing.Point(12, 61);
            this.pbRysownica.Name = "pbRysownica";
            this.pbRysownica.Size = new System.Drawing.Size(650, 500);
            this.pbRysownica.TabIndex = 0;
            this.pbRysownica.TabStop = false;
            this.pbRysownica.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbRysownica_MouseDown);
            this.pbRysownica.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbRysownica_MouseMove);
            this.pbRysownica.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbRysownica_MouseUp);
            // 
            // grbWyborFigury
            // 
            this.grbWyborFigury.Controls.Add(this.rdbKrzywaKardynalna);
            this.grbWyborFigury.Controls.Add(this.rdbWycinekElipsy);
            this.grbWyborFigury.Controls.Add(this.rdbLukElipsy);
            this.grbWyborFigury.Controls.Add(this.rdbKrzywaBeziera);
            this.grbWyborFigury.Controls.Add(this.rdbLinia);
            this.grbWyborFigury.Location = new System.Drawing.Point(680, 61);
            this.grbWyborFigury.Name = "grbWyborFigury";
            this.grbWyborFigury.Size = new System.Drawing.Size(200, 170);
            this.grbWyborFigury.TabIndex = 1;
            this.grbWyborFigury.TabStop = false;
            this.grbWyborFigury.Text = "Wybierz figurę / linię";
            // 
            // rdbKrzywaKardynalna
            // 
            this.rdbKrzywaKardynalna.AutoSize = true;
            this.rdbKrzywaKardynalna.Location = new System.Drawing.Point(10, 135);
            this.rdbKrzywaKardynalna.Name = "rdbKrzywaKardynalna";
            this.rdbKrzywaKardynalna.Size = new System.Drawing.Size(112, 17);
            this.rdbKrzywaKardynalna.TabIndex = 4;
            this.rdbKrzywaKardynalna.Text = "Krzywa kardynalna";
            this.rdbKrzywaKardynalna.UseVisualStyleBackColor = true;
            // 
            // rdbWycinekElipsy
            // 
            this.rdbWycinekElipsy.AutoSize = true;
            this.rdbWycinekElipsy.Location = new System.Drawing.Point(10, 110);
            this.rdbWycinekElipsy.Name = "rdbWycinekElipsy";
            this.rdbWycinekElipsy.Size = new System.Drawing.Size(89, 17);
            this.rdbWycinekElipsy.TabIndex = 3;
            this.rdbWycinekElipsy.Text = "Wycinek elipsy";
            this.rdbWycinekElipsy.UseVisualStyleBackColor = true;
            // 
            // rdbLukElipsy
            // 
            this.rdbLukElipsy.AutoSize = true;
            this.rdbLukElipsy.Location = new System.Drawing.Point(10, 85);
            this.rdbLukElipsy.Name = "rdbLukElipsy";
            this.rdbLukElipsy.Size = new System.Drawing.Size(72, 17);
            this.rdbLukElipsy.TabIndex = 2;
            this.rdbLukElipsy.Text = "Łuk elipsy";
            this.rdbLukElipsy.UseVisualStyleBackColor = true;
            // 
            // rdbKrzywaBeziera
            // 
            this.rdbKrzywaBeziera.AutoSize = true;
            this.rdbKrzywaBeziera.Location = new System.Drawing.Point(10, 60);
            this.rdbKrzywaBeziera.Name = "rdbKrzywaBeziera";
            this.rdbKrzywaBeziera.Size = new System.Drawing.Size(92, 17);
            this.rdbKrzywaBeziera.TabIndex = 1;
            this.rdbKrzywaBeziera.Text = "Krzywa Beziera";
            this.rdbKrzywaBeziera.UseVisualStyleBackColor = true;
            // 
            // rdbLinia
            // 
            this.rdbLinia.AutoSize = true;
            this.rdbLinia.Checked = true;
            this.rdbLinia.Location = new System.Drawing.Point(10, 35);
            this.rdbLinia.Name = "rdbLinia";
            this.rdbLinia.Size = new System.Drawing.Size(47, 17);
            this.rdbLinia.TabIndex = 0;
            this.rdbLinia.TabStop = true;
            this.rdbLinia.Text = "Linia";
            this.rdbLinia.UseVisualStyleBackColor = true;
            // 
            // grbAtrybuty
            // 
            this.grbAtrybuty.Controls.Add(this.btnKolorLinii);
            this.grbAtrybuty.Controls.Add(this.cmbStylLinii);
            this.grbAtrybuty.Controls.Add(this.numGruboscLinii);
            this.grbAtrybuty.Controls.Add(this.label3);
            this.grbAtrybuty.Controls.Add(this.label2);
            this.grbAtrybuty.Controls.Add(this.label1);
            this.grbAtrybuty.Location = new System.Drawing.Point(680, 240);
            this.grbAtrybuty.Name = "grbAtrybuty";
            this.grbAtrybuty.Size = new System.Drawing.Size(200, 140);
            this.grbAtrybuty.TabIndex = 2;
            this.grbAtrybuty.TabStop = false;
            this.grbAtrybuty.Text = "Atrybuty graficzne";
            // 
            // btnKolorLinii
            // 
            this.btnKolorLinii.Location = new System.Drawing.Point(80, 20);
            this.btnKolorLinii.Name = "btnKolorLinii";
            this.btnKolorLinii.Size = new System.Drawing.Size(100, 25);
            this.btnKolorLinii.TabIndex = 5;
            this.btnKolorLinii.Text = "Wybierz kolor";
            this.btnKolorLinii.UseVisualStyleBackColor = true;
            this.btnKolorLinii.Click += new System.EventHandler(this.btnKolorLinii_Click);
            // 
            // cmbStylLinii
            // 
            this.cmbStylLinii.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStylLinii.FormattingEnabled = true;
            this.cmbStylLinii.Items.AddRange(new object[] {
            "Solid",
            "Dash",
            "Dot",
            "DashDot",
            "DashDotDot"});
            this.cmbStylLinii.Location = new System.Drawing.Point(80, 55);
            this.cmbStylLinii.Name = "cmbStylLinii";
            this.cmbStylLinii.Size = new System.Drawing.Size(100, 21);
            this.cmbStylLinii.TabIndex = 4;
            this.cmbStylLinii.SelectedIndexChanged += new System.EventHandler(this.cmbStylLinii_SelectedIndexChanged);
            // 
            // numGruboscLinii
            // 
            this.numGruboscLinii.Location = new System.Drawing.Point(80, 90);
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
            this.numGruboscLinii.Size = new System.Drawing.Size(100, 20);
            this.numGruboscLinii.TabIndex = 3;
            this.numGruboscLinii.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numGruboscLinii.ValueChanged += new System.EventHandler(this.numGruboscLinii_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Grubość";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Stylin";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kolor";
            // 
            // grbSlajder
            // 
            this.grbSlajder.Controls.Add(this.btnWylaczSlajder);
            this.grbSlajder.Controls.Add(this.rdbPrzyciskowy);
            this.grbSlajder.Controls.Add(this.rdbZegarowy);
            this.grbSlajder.Location = new System.Drawing.Point(680, 390);
            this.grbSlajder.Name = "grbSlajder";
            this.grbSlajder.Size = new System.Drawing.Size(200, 100);
            this.grbSlajder.TabIndex = 3;
            this.grbSlajder.TabStop = false;
            this.grbSlajder.Text = "Tryb pokazu (slajder)";
            // 
            // btnWylaczSlajder
            // 
            this.btnWylaczSlajder.Location = new System.Drawing.Point(10, 65);
            this.btnWylaczSlajder.Name = "btnWylaczSlajder";
            this.btnWylaczSlajder.Size = new System.Drawing.Size(170, 25);
            this.btnWylaczSlajder.TabIndex = 2;
            this.btnWylaczSlajder.Text = "Wyłącz slajder";
            this.btnWylaczSlajder.UseVisualStyleBackColor = true;
            this.btnWylaczSlajder.Click += new System.EventHandler(this.btnWylaczSlajder_Click);
            // 
            // rdbPrzyciskowy
            // 
            this.rdbPrzyciskowy.AutoSize = true;
            this.rdbPrzyciskowy.Checked = true;
            this.rdbPrzyciskowy.Location = new System.Drawing.Point(90, 20);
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
            this.rdbZegarowy.Location = new System.Drawing.Point(10, 20);
            this.rdbZegarowy.Name = "rdbZegarowy";
            this.rdbZegarowy.Size = new System.Drawing.Size(70, 17);
            this.rdbZegarowy.TabIndex = 0;
            this.rdbZegarowy.Text = "zegarowy";
            this.rdbZegarowy.UseVisualStyleBackColor = true;
            this.rdbZegarowy.CheckedChanged += new System.EventHandler(this.rdbZegarowy_CheckedChanged);
            // 
            // btnNastepny
            // 
            this.btnNastepny.Location = new System.Drawing.Point(680, 500);
            this.btnNastepny.Name = "btnNastepny";
            this.btnNastepny.Size = new System.Drawing.Size(95, 30);
            this.btnNastepny.TabIndex = 4;
            this.btnNastepny.Text = "Następny >>";
            this.btnNastepny.UseVisualStyleBackColor = true;
            this.btnNastepny.Click += new System.EventHandler(this.btnNastepny_Click);
            // 
            // btnPoprzedni
            // 
            this.btnPoprzedni.Location = new System.Drawing.Point(785, 500);
            this.btnPoprzedni.Name = "btnPoprzedni";
            this.btnPoprzedni.Size = new System.Drawing.Size(95, 30);
            this.btnPoprzedni.TabIndex = 5;
            this.btnPoprzedni.Text = "<< Poprzedni";
            this.btnPoprzedni.UseVisualStyleBackColor = true;
            this.btnPoprzedni.Click += new System.EventHandler(this.btnPoprzedni_Click);
            // 
            // txtIndeksLFG
            // 
            this.txtIndeksLFG.Location = new System.Drawing.Point(680, 540);
            this.txtIndeksLFG.Name = "txtIndeksLFG";
            this.txtIndeksLFG.ReadOnly = true;
            this.txtIndeksLFG.Size = new System.Drawing.Size(50, 20);
            this.txtIndeksLFG.TabIndex = 6;
            this.txtIndeksLFG.Text = "0";
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(736, 543);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 13);
            this.lblCount.TabIndex = 7;
            // 
            // btnUsunWszystkie
            // 
            this.btnUsunWszystkie.Location = new System.Drawing.Point(680, 570);
            this.btnUsunWszystkie.Name = "btnUsunWszystkie";
            this.btnUsunWszystkie.Size = new System.Drawing.Size(200, 30);
            this.btnUsunWszystkie.TabIndex = 8;
            this.btnUsunWszystkie.Text = "Usuń wszystkie figury";
            this.btnUsunWszystkie.UseVisualStyleBackColor = true;
            this.btnUsunWszystkie.Click += new System.EventHandler(this.btnUsunWszystkie_Click);
            // 
            // grbRuch
            // 
            this.grbRuch.Controls.Add(this.tbY);
            this.grbRuch.Controls.Add(this.tbX);
            this.grbRuch.Location = new System.Drawing.Point(12, 570);
            this.grbRuch.Name = "grbRuch";
            this.grbRuch.Size = new System.Drawing.Size(500, 60);
            this.grbRuch.TabIndex = 9;
            this.grbRuch.TabStop = false;
            this.grbRuch.Text = "Ręczne przesuwanie (TrackBar)";
            // 
            // tbY
            // 
            this.tbY.Location = new System.Drawing.Point(250, 20);
            this.tbY.Maximum = 500;
            this.tbY.Minimum = 1;
            this.tbY.Name = "tbY";
            this.tbY.Size = new System.Drawing.Size(200, 45);
            this.tbY.TabIndex = 1;
            this.tbY.Value = 1;
            this.tbY.Scroll += new System.EventHandler(this.tbY_Scroll);
            // 
            // tbX
            // 
            this.tbX.Location = new System.Drawing.Point(20, 20);
            this.tbX.Maximum = 650;
            this.tbX.Minimum = 1;
            this.tbX.Name = "tbX";
            this.tbX.Size = new System.Drawing.Size(200, 45);
            this.tbX.TabIndex = 0;
            this.tbX.Value = 1;
            this.tbX.Scroll += new System.EventHandler(this.tbX_Scroll);
            // 
            // lblWspolrzedne
            // 
            this.lblWspolrzedne.AutoSize = true;
            this.lblWspolrzedne.Location = new System.Drawing.Point(12, 45);
            this.lblWspolrzedne.Name = "lblWspolrzedne";
            this.lblWspolrzedne.Size = new System.Drawing.Size(180, 13);
            this.lblWspolrzedne.TabIndex = 10;
            this.lblWspolrzedne.Text = "Współrzędne kursora myszy (X, Y):";
            // 
            // lblX
            // 
            this.lblX.AutoSize = true;
            this.lblX.Location = new System.Drawing.Point(195, 45);
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(0, 13);
            this.lblX.TabIndex = 11;
            // 
            // lblY
            // 
            this.lblY.AutoSize = true;
            this.lblY.Location = new System.Drawing.Point(230, 45);
            this.lblY.Name = "lblY";
            this.lblY.Size = new System.Drawing.Size(0, 13);
            this.lblY.TabIndex = 12;
            // 
            // timerSlajder
            // 
            this.timerSlajder.Interval = 2000;
            this.timerSlajder.Tick += new System.EventHandler(this.timerSlajder_Tick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.plikToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(920, 24);
            this.menuStrip1.TabIndex = 13;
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
            this.restartProgramuToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.restartProgramuToolStripMenuItem.Text = "Restart programu";
            this.restartProgramuToolStripMenuItem.Click += new System.EventHandler(this.restartProgramuToolStripMenuItem_Click);

            // exitZFormularzaToolStripMenuItem
            //
            this.exitZFormularzaToolStripMenuItem.Name = "exitZFormularzaToolStripMenuItem";
            this.exitZFormularzaToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.exitZFormularzaToolStripMenuItem.Text = "Exit z formularza";
            this.exitZFormularzaToolStripMenuItem.Click += new System.EventHandler(this.exitZFormularzaToolStripMenuItem_Click);
            // 
            // indywidualny
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 650);
            this.Controls.Add(this.lblY);
            this.Controls.Add(this.lblX);
            this.Controls.Add(this.lblWspolrzedne);
            this.Controls.Add(this.grbRuch);
            this.Controls.Add(this.btnUsunWszystkie);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.txtIndeksLFG);
            this.Controls.Add(this.btnPoprzedni);
            this.Controls.Add(this.btnNastepny);
            this.Controls.Add(this.grbSlajder);
            this.Controls.Add(this.grbAtrybuty);
            this.Controls.Add(this.grbWyborFigury);
            this.Controls.Add(this.pbRysownica);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "indywidualny";
            this.Text = "Projekt Indywidualny Nr 2 - Kreślenie linii i krzywych myszą";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.indywidualny_FormClosing);
            this.Load += new System.EventHandler(this.indywidualny_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbRysownica)).EndInit();
            this.grbWyborFigury.ResumeLayout(false);
            this.grbWyborFigury.PerformLayout();
            this.grbAtrybuty.ResumeLayout(false);
            this.grbAtrybuty.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGruboscLinii)).EndInit();
            this.grbSlajder.ResumeLayout(false);
            this.grbSlajder.PerformLayout();
            this.grbRuch.ResumeLayout(false);
            this.grbRuch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbX)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // Deklaracje kontrolek
        private System.Windows.Forms.PictureBox pbRysownica;
        private System.Windows.Forms.GroupBox grbWyborFigury;
        private System.Windows.Forms.RadioButton rdbKrzywaKardynalna;
        private System.Windows.Forms.RadioButton rdbWycinekElipsy;
        private System.Windows.Forms.RadioButton rdbLukElipsy;
        private System.Windows.Forms.RadioButton rdbKrzywaBeziera;
        private System.Windows.Forms.RadioButton rdbLinia;
        private System.Windows.Forms.GroupBox grbAtrybuty;
        private System.Windows.Forms.Button btnKolorLinii;
        private System.Windows.Forms.ComboBox cmbStylLinii;
        private System.Windows.Forms.NumericUpDown numGruboscLinii;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grbSlajder;
        private System.Windows.Forms.Button btnWylaczSlajder;
        private System.Windows.Forms.RadioButton rdbPrzyciskowy;
        private System.Windows.Forms.RadioButton rdbZegarowy;
        private System.Windows.Forms.Button btnNastepny;
        private System.Windows.Forms.Button btnPoprzedni;
        private System.Windows.Forms.TextBox txtIndeksLFG;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnUsunWszystkie;
        private System.Windows.Forms.GroupBox grbRuch;
        private System.Windows.Forms.TrackBar tbY;
        private System.Windows.Forms.TrackBar tbX;
        private System.Windows.Forms.Label lblWspolrzedne;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.Timer timerSlajder;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem plikToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem restartProgramuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitZFormularzaToolStripMenuItem;
    }
}