namespace WindowsFormsApp1
{
    partial class menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(menu));
            this.btnGestionEmployes = new System.Windows.Forms.Button();
            this.btnAbonnement = new System.Windows.Forms.Button();
            this.btnReabonnement = new System.Windows.Forms.Button();
            this.btnMiseAJourAbonnes = new System.Windows.Forms.Button();
            this.btnModifierPrix = new System.Windows.Forms.Button();
            this.btnInscriptionPartie = new System.Windows.Forms.Button();
            this.btnInscriptionDepense = new System.Windows.Forms.Button();
            this.btnRapports = new System.Windows.Forms.Button();
            this.btnStatistiques = new System.Windows.Forms.Button();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.btnSortie = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnGestionEmployes
            // 
            this.btnGestionEmployes.Location = new System.Drawing.Point(51, 30);
            this.btnGestionEmployes.Name = "btnGestionEmployes";
            this.btnGestionEmployes.Size = new System.Drawing.Size(197, 33);
            this.btnGestionEmployes.TabIndex = 0;
            this.btnGestionEmployes.Text = "Gestion des employés";
            this.btnGestionEmployes.UseVisualStyleBackColor = true;
            this.btnGestionEmployes.Click += new System.EventHandler(this.btnGestionEmployes_Click);
            // 
            // btnAbonnement
            // 
            this.btnAbonnement.Location = new System.Drawing.Point(51, 86);
            this.btnAbonnement.Name = "btnAbonnement";
            this.btnAbonnement.Size = new System.Drawing.Size(197, 32);
            this.btnAbonnement.TabIndex = 1;
            this.btnAbonnement.Text = "Nouvel abonnement";
            this.btnAbonnement.UseVisualStyleBackColor = true;
            this.btnAbonnement.Click += new System.EventHandler(this.btnAbonnement_Click);
            // 
            // btnReabonnement
            // 
            this.btnReabonnement.Location = new System.Drawing.Point(51, 138);
            this.btnReabonnement.Name = "btnReabonnement";
            this.btnReabonnement.Size = new System.Drawing.Size(197, 32);
            this.btnReabonnement.TabIndex = 2;
            this.btnReabonnement.Text = "Réabonnement";
            this.btnReabonnement.UseVisualStyleBackColor = true;
            this.btnReabonnement.Click += new System.EventHandler(this.btnReabonnement_Click);
            // 
            // btnMiseAJourAbonnes
            // 
            this.btnMiseAJourAbonnes.Location = new System.Drawing.Point(51, 190);
            this.btnMiseAJourAbonnes.Name = "btnMiseAJourAbonnes";
            this.btnMiseAJourAbonnes.Size = new System.Drawing.Size(197, 33);
            this.btnMiseAJourAbonnes.TabIndex = 3;
            this.btnMiseAJourAbonnes.Text = "Mise à jour des abonnés";
            this.btnMiseAJourAbonnes.UseVisualStyleBackColor = true;
            this.btnMiseAJourAbonnes.Click += new System.EventHandler(this.btnMiseAJourAbonnes_Click);
            // 
            // btnModifierPrix
            // 
            this.btnModifierPrix.Location = new System.Drawing.Point(51, 247);
            this.btnModifierPrix.Name = "btnModifierPrix";
            this.btnModifierPrix.Size = new System.Drawing.Size(197, 35);
            this.btnModifierPrix.TabIndex = 4;
            this.btnModifierPrix.Text = "Prix et dépenses obligatoires";
            this.btnModifierPrix.UseVisualStyleBackColor = true;
            this.btnModifierPrix.Click += new System.EventHandler(this.btnModifierPrix_Click);
            // 
            // btnInscriptionPartie
            // 
            this.btnInscriptionPartie.Location = new System.Drawing.Point(300, 30);
            this.btnInscriptionPartie.Name = "btnInscriptionPartie";
            this.btnInscriptionPartie.Size = new System.Drawing.Size(195, 33);
            this.btnInscriptionPartie.TabIndex = 5;
            this.btnInscriptionPartie.Text = "Inscription d\'une partie";
            this.btnInscriptionPartie.UseVisualStyleBackColor = true;
            this.btnInscriptionPartie.Click += new System.EventHandler(this.btnInscriptionPartie_Click);
            // 
            // btnInscriptionDepense
            // 
            this.btnInscriptionDepense.Location = new System.Drawing.Point(300, 86);
            this.btnInscriptionDepense.Name = "btnInscriptionDepense";
            this.btnInscriptionDepense.Size = new System.Drawing.Size(195, 32);
            this.btnInscriptionDepense.TabIndex = 6;
            this.btnInscriptionDepense.Text = "Inscription d\'une dépense";
            this.btnInscriptionDepense.UseVisualStyleBackColor = true;
            this.btnInscriptionDepense.Click += new System.EventHandler(this.btnInscriptionDepense_Click);
            // 
            // btnRapports
            // 
            this.btnRapports.Location = new System.Drawing.Point(300, 138);
            this.btnRapports.Name = "btnRapports";
            this.btnRapports.Size = new System.Drawing.Size(195, 32);
            this.btnRapports.TabIndex = 7;
            this.btnRapports.Text = "Visualisation des rapports";
            this.btnRapports.UseVisualStyleBackColor = true;
            this.btnRapports.Click += new System.EventHandler(this.btnRapports_Click);
            // 
            // btnStatistiques
            // 
            this.btnStatistiques.Location = new System.Drawing.Point(300, 190);
            this.btnStatistiques.Name = "btnStatistiques";
            this.btnStatistiques.Size = new System.Drawing.Size(230, 33);
            this.btnStatistiques.TabIndex = 8;
            this.btnStatistiques.Text = "Visualisation des statistiques";
            this.btnStatistiques.UseVisualStyleBackColor = true;
            this.btnStatistiques.Click += new System.EventHandler(this.btnStatistiques_Click);
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.Location = new System.Drawing.Point(300, 247);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(154, 35);
            this.btnDeconnexion.TabIndex = 9;
            this.btnDeconnexion.Text = "Déconnexion";
            this.btnDeconnexion.UseVisualStyleBackColor = true;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            // 
            // btnSortie
            // 
            this.btnSortie.Location = new System.Drawing.Point(205, 310);
            this.btnSortie.Name = "btnSortie";
            this.btnSortie.Size = new System.Drawing.Size(136, 36);
            this.btnSortie.TabIndex = 10;
            this.btnSortie.Text = "Quitter le système";
            this.btnSortie.UseVisualStyleBackColor = true;
            this.btnSortie.Click += new System.EventHandler(this.btnSortie_Click);
            // 
            // menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.btnSortie);
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.btnStatistiques);
            this.Controls.Add(this.btnRapports);
            this.Controls.Add(this.btnInscriptionDepense);
            this.Controls.Add(this.btnInscriptionPartie);
            this.Controls.Add(this.btnModifierPrix);
            this.Controls.Add(this.btnMiseAJourAbonnes);
            this.Controls.Add(this.btnReabonnement);
            this.Controls.Add(this.btnAbonnement);
            this.Controls.Add(this.btnGestionEmployes);
            this.Name = "menu";
            this.Text = "menu";
            this.Load += new System.EventHandler(this.menu_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnGestionEmployes;
        private System.Windows.Forms.Button btnAbonnement;
        private System.Windows.Forms.Button btnReabonnement;
        private System.Windows.Forms.Button btnMiseAJourAbonnes;
        private System.Windows.Forms.Button btnModifierPrix;
        private System.Windows.Forms.Button btnInscriptionPartie;
        private System.Windows.Forms.Button btnInscriptionDepense;
        private System.Windows.Forms.Button btnRapports;
        private System.Windows.Forms.Button btnStatistiques;
        private System.Windows.Forms.Button btnDeconnexion;
        private System.Windows.Forms.Button btnSortie;
    }
}