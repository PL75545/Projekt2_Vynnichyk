namespace ProjektNr2_Vynnichyk_75545
{
    partial class koktpit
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
            this.btnlab = new System.Windows.Forms.Button();
            this.btnindyw = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnlab
            // 
            this.btnlab.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnlab.Location = new System.Drawing.Point(78, 168);
            this.btnlab.Name = "btnlab";
            this.btnlab.Size = new System.Drawing.Size(266, 110);
            this.btnlab.TabIndex = 0;
            this.btnlab.Text = "Laboratorium Nr 2 - Prezentacja figur";
            this.btnlab.UseVisualStyleBackColor = true;
            this.btnlab.Click += new System.EventHandler(this.btnlab_Click);
            // 
            // btnindyw
            // 
            this.btnindyw.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnindyw.Location = new System.Drawing.Point(576, 168);
            this.btnindyw.Name = "btnindyw";
            this.btnindyw.Size = new System.Drawing.Size(242, 110);
            this.btnindyw.TabIndex = 1;
            this.btnindyw.Text = "Projekt Indywidualny Nr 2 - Kreślenie myszą";
            this.btnindyw.UseVisualStyleBackColor = true;
            this.btnindyw.Click += new System.EventHandler(this.btnindyw_Click);
            // 
            // koktpit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 480);
            this.Controls.Add(this.btnindyw);
            this.Controls.Add(this.btnlab);
            this.Name = "koktpit";
            this.Text = "Kokpit Projektu Nr 2";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.koktpit_FormClosing);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button btnlab;
        private System.Windows.Forms.Button btnindyw;
    }
}