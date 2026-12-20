namespace WindowsFormsApp1
{
    partial class frmPrix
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.dgvPrix = new System.Windows.Forms.DataGridView();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrix)).BeginInit();
            this.menuTests = new System.Windows.Forms.MenuStrip();
            this.mnuTests = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDebloquer = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRestaurer = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTests.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuTests
            // 
            this.menuTests.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuTests.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTests});
            this.menuTests.Location = new System.Drawing.Point(0, 0);
            this.menuTests.Name = "menuTests";
            this.menuTests.Size = new System.Drawing.Size(1634, 42);
            this.menuTests.TabIndex = 6;
            this.menuTests.Text = "menuTests";
            // 
            // mnuTests
            // 
            this.mnuTests.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDebloquer,
            this.mnuRestaurer});
            this.mnuTests.Name = "mnuTests";
            this.mnuTests.Size = new System.Drawing.Size(90, 38);
            this.mnuTests.Text = "Tests";
            // 
            // mnuDebloquer
            // 
            this.mnuDebloquer.Name = "mnuDebloquer";
            this.mnuDebloquer.Size = new System.Drawing.Size(600, 44);
            this.mnuDebloquer.Text = "Débloquer (supprimer les prix de l'année)";
            this.mnuDebloquer.Click += new System.EventHandler(this.mnuDebloquer_Click);
            // 
            // mnuRestaurer
            // 
            this.mnuRestaurer.Name = "mnuRestaurer";
            this.mnuRestaurer.Size = new System.Drawing.Size(600, 44);
            this.mnuRestaurer.Text = "Restaurer les prix d'origine";
            this.mnuRestaurer.Click += new System.EventHandler(this.mnuRestaurer_Click);
            //
            // lblTitre
            //
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.Location = new System.Drawing.Point(37, 80);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(669, 64);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Prix et dépenses obligatoires";
            //
            // lblInfo
            //
            this.lblInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfo.Location = new System.Drawing.Point(41, 165);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(1553, 85);
            this.lblInfo.TabIndex = 1;
            //
            // dgvPrix
            //
            this.dgvPrix.AllowUserToAddRows = false;
            this.dgvPrix.AllowUserToDeleteRows = false;
            this.dgvPrix.AllowUserToResizeRows = false;
            this.dgvPrix.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPrix.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvPrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrix.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvPrix.Location = new System.Drawing.Point(41, 261);
            this.dgvPrix.MultiSelect = false;
            this.dgvPrix.Name = "dgvPrix";
            this.dgvPrix.RowHeadersWidth = 56;
            this.dgvPrix.Size = new System.Drawing.Size(1553, 512);
            this.dgvPrix.TabIndex = 2;
            this.dgvPrix.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvPrix_CellValidating);
            this.dgvPrix.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvPrix_DataError);
            //
            // btnEnregistrer
            //
            this.btnEnregistrer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnregistrer.Location = new System.Drawing.Point(999, 805);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(223, 68);
            this.btnEnregistrer.TabIndex = 3;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            //
            // btnAnnuler
            //
            this.btnAnnuler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnnuler.Location = new System.Drawing.Point(1241, 805);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(167, 68);
            this.btnAnnuler.TabIndex = 4;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            //
            // btnFermer
            //
            this.btnFermer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnFermer.Location = new System.Drawing.Point(1426, 805);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(167, 68);
            this.btnFermer.TabIndex = 5;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            //
            // frmPrix
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnFermer;
            this.ClientSize = new System.Drawing.Size(1634, 912);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.dgvPrix);
            this.Controls.Add(this.btnEnregistrer);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.menuTests);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.menuTests;
            this.MinimumSize = new System.Drawing.Size(1300, 795);
            this.Name = "frmPrix";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modification des prix et des dépenses obligatoires";
            this.Load += new System.EventHandler(this.frmPrix_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrix)).EndInit();
            this.menuTests.ResumeLayout(false);
            this.menuTests.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridView dgvPrix;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.MenuStrip menuTests;
        private System.Windows.Forms.ToolStripMenuItem mnuTests;
        private System.Windows.Forms.ToolStripMenuItem mnuDebloquer;
        private System.Windows.Forms.ToolStripMenuItem mnuRestaurer;
    }
}
