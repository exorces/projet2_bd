namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitre = new System.Windows.Forms.Label();
            this.btnPrix = new System.Windows.Forms.Button();
            this.btnPartie = new System.Windows.Forms.Button();
            this.btnRapports = new System.Windows.Forms.Button();
            this.btnStatistiques = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.Location = new System.Drawing.Point(37, 43);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(631, 85);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Clubs de golf";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPrix
            // 
            this.btnPrix.Location = new System.Drawing.Point(111, 171);
            this.btnPrix.Name = "btnPrix";
            this.btnPrix.Size = new System.Drawing.Size(483, 85);
            this.btnPrix.TabIndex = 1;
            this.btnPrix.Text = "Modifier les prix et dépenses";
            this.btnPrix.UseVisualStyleBackColor = true;
            this.btnPrix.Click += new System.EventHandler(this.btnPrix_Click);
            // 
            // btnPartie
            // 
            this.btnPartie.Location = new System.Drawing.Point(111, 277);
            this.btnPartie.Name = "btnPartie";
            this.btnPartie.Size = new System.Drawing.Size(483, 85);
            this.btnPartie.TabIndex = 2;
            this.btnPartie.Text = "Inscrire une partie jouée";
            this.btnPartie.UseVisualStyleBackColor = true;
            this.btnPartie.Click += new System.EventHandler(this.btnPartie_Click);
            // 
            // btnRapports
            // 
            this.btnRapports.Location = new System.Drawing.Point(111, 384);
            this.btnRapports.Name = "btnRapports";
            this.btnRapports.Size = new System.Drawing.Size(483, 85);
            this.btnRapports.TabIndex = 3;
            this.btnRapports.Text = "Rapports";
            this.btnRapports.UseVisualStyleBackColor = true;
            this.btnRapports.Click += new System.EventHandler(this.btnRapports_Click);
            // 
            // btnStatistiques
            // 
            this.btnStatistiques.Location = new System.Drawing.Point(111, 491);
            this.btnStatistiques.Name = "btnStatistiques";
            this.btnStatistiques.Size = new System.Drawing.Size(483, 85);
            this.btnStatistiques.TabIndex = 4;
            this.btnStatistiques.Text = "Statistiques";
            this.btnStatistiques.UseVisualStyleBackColor = true;
            this.btnStatistiques.Click += new System.EventHandler(this.btnStatistiques_Click);
            // 
            // btnQuitter
            // 
            this.btnQuitter.Location = new System.Drawing.Point(111, 629);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(483, 77);
            this.btnQuitter.TabIndex = 5;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(706, 757);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.btnPrix);
            this.Controls.Add(this.btnPartie);
            this.Controls.Add(this.btnRapports);
            this.Controls.Add(this.btnStatistiques);
            this.Controls.Add(this.btnQuitter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Button btnPrix;
        private System.Windows.Forms.Button btnPartie;
        private System.Windows.Forms.Button btnRapports;
        private System.Windows.Forms.Button btnStatistiques;
        private System.Windows.Forms.Button btnQuitter;
    }
}
