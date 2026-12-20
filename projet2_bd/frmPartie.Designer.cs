namespace WindowsFormsApp1
{
    partial class frmPartie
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
            this.components = new System.ComponentModel.Container();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblAbonnement = new System.Windows.Forms.Label();
            this.cboAbonnement = new System.Windows.Forms.ComboBox();
            this.lblStatut = new System.Windows.Forms.Label();
            this.lblTerrain = new System.Windows.Forms.Label();
            this.cboTerrain = new System.Windows.Forms.ComboBox();
            this.lblPointage = new System.Windows.Forms.Label();
            this.nudPointage = new System.Windows.Forms.NumericUpDown();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.txtRemarque = new System.Windows.Forms.TextBox();
            this.lblDateTitre = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnInscrire = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            this.errMessage = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.nudPointage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errMessage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.Location = new System.Drawing.Point(37, 32);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(548, 59);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Inscrire une partie de golf";
            // 
            // lblAbonnement
            // 
            this.lblAbonnement.AutoSize = true;
            this.lblAbonnement.Location = new System.Drawing.Point(41, 149);
            this.lblAbonnement.Name = "lblAbonnement";
            this.lblAbonnement.Size = new System.Drawing.Size(208, 32);
            this.lblAbonnement.TabIndex = 1;
            this.lblAbonnement.Text = "Abonné principal :";
            // 
            // cboAbonnement
            // 
            this.cboAbonnement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAbonnement.FormattingEnabled = true;
            this.cboAbonnement.Location = new System.Drawing.Point(279, 143);
            this.cboAbonnement.Name = "cboAbonnement";
            this.cboAbonnement.Size = new System.Drawing.Size(613, 40);
            this.cboAbonnement.TabIndex = 2;
            this.cboAbonnement.SelectedIndexChanged += new System.EventHandler(this.cboAbonnement_SelectedIndexChanged);
            this.cboAbonnement.Validating += new System.ComponentModel.CancelEventHandler(this.cboAbonnement_Validating);
            // 
            // lblStatut
            // 
            this.lblStatut.AutoSize = true;
            this.lblStatut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatut.Location = new System.Drawing.Point(273, 205);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(0, 32);
            this.lblStatut.TabIndex = 3;
            // 
            // lblTerrain
            // 
            this.lblTerrain.AutoSize = true;
            this.lblTerrain.Location = new System.Drawing.Point(41, 273);
            this.lblTerrain.Name = "lblTerrain";
            this.lblTerrain.Size = new System.Drawing.Size(98, 32);
            this.lblTerrain.TabIndex = 4;
            this.lblTerrain.Text = "Terrain :";
            // 
            // cboTerrain
            // 
            this.cboTerrain.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTerrain.FormattingEnabled = true;
            this.cboTerrain.Location = new System.Drawing.Point(279, 267);
            this.cboTerrain.Name = "cboTerrain";
            this.cboTerrain.Size = new System.Drawing.Size(613, 40);
            this.cboTerrain.TabIndex = 5;
            this.cboTerrain.SelectedIndexChanged += new System.EventHandler(this.cboTerrain_SelectedIndexChanged);
            this.cboTerrain.Validating += new System.ComponentModel.CancelEventHandler(this.cboTerrain_Validating);
            // 
            // lblPointage
            // 
            this.lblPointage.AutoSize = true;
            this.lblPointage.Location = new System.Drawing.Point(41, 354);
            this.lblPointage.Name = "lblPointage";
            this.lblPointage.Size = new System.Drawing.Size(119, 32);
            this.lblPointage.TabIndex = 6;
            this.lblPointage.Text = "Pointage :";
            // 
            // nudPointage
            // 
            this.nudPointage.Location = new System.Drawing.Point(279, 350);
            this.nudPointage.Maximum = new decimal(new int[] {
            180,
            0,
            0,
            0});
            this.nudPointage.Minimum = new decimal(new int[] {
            9,
            0,
            0,
            0});
            this.nudPointage.Name = "nudPointage";
            this.nudPointage.Size = new System.Drawing.Size(167, 39);
            this.nudPointage.TabIndex = 7;
            this.nudPointage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudPointage.Value = new decimal(new int[] {
            45,
            0,
            0,
            0});
            // 
            // lblRemarque
            // 
            this.lblRemarque.AutoSize = true;
            this.lblRemarque.Location = new System.Drawing.Point(41, 435);
            this.lblRemarque.Name = "lblRemarque";
            this.lblRemarque.Size = new System.Drawing.Size(134, 32);
            this.lblRemarque.TabIndex = 8;
            this.lblRemarque.Text = "Remarque :";
            // 
            // txtRemarque
            // 
            this.txtRemarque.Location = new System.Drawing.Point(279, 429);
            this.txtRemarque.MaxLength = 255;
            this.txtRemarque.Multiline = true;
            this.txtRemarque.Name = "txtRemarque";
            this.txtRemarque.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarque.Size = new System.Drawing.Size(613, 149);
            this.txtRemarque.TabIndex = 9;
            // 
            // lblDateTitre
            // 
            this.lblDateTitre.AutoSize = true;
            this.lblDateTitre.Location = new System.Drawing.Point(41, 612);
            this.lblDateTitre.Name = "lblDateTitre";
            this.lblDateTitre.Size = new System.Drawing.Size(203, 32);
            this.lblDateTitre.TabIndex = 10;
            this.lblDateTitre.Text = "Date de la partie :";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(273, 612);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(0, 32);
            this.lblDate.TabIndex = 11;
            // 
            // btnInscrire
            // 
            this.btnInscrire.Location = new System.Drawing.Point(464, 693);
            this.btnInscrire.Name = "btnInscrire";
            this.btnInscrire.Size = new System.Drawing.Size(241, 68);
            this.btnInscrire.TabIndex = 12;
            this.btnInscrire.Text = "Inscrire la partie";
            this.btnInscrire.UseVisualStyleBackColor = true;
            this.btnInscrire.Click += new System.EventHandler(this.btnInscrire_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.CausesValidation = false;
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnFermer.Location = new System.Drawing.Point(724, 693);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(167, 68);
            this.btnFermer.TabIndex = 13;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // errMessage
            // 
            this.errMessage.ContainerControl = this;
            // 
            // frmPartie
            // 
            this.AcceptButton = this.btnInscrire;
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.CancelButton = this.btnFermer;
            this.ClientSize = new System.Drawing.Size(936, 804);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.lblAbonnement);
            this.Controls.Add(this.cboAbonnement);
            this.Controls.Add(this.lblStatut);
            this.Controls.Add(this.lblTerrain);
            this.Controls.Add(this.cboTerrain);
            this.Controls.Add(this.lblPointage);
            this.Controls.Add(this.nudPointage);
            this.Controls.Add(this.lblRemarque);
            this.Controls.Add(this.txtRemarque);
            this.Controls.Add(this.lblDateTitre);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.btnInscrire);
            this.Controls.Add(this.btnFermer);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPartie";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inscription d\'une partie";
            this.Load += new System.EventHandler(this.frmPartie_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudPointage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errMessage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblAbonnement;
        private System.Windows.Forms.ComboBox cboAbonnement;
        private System.Windows.Forms.Label lblStatut;
        private System.Windows.Forms.Label lblTerrain;
        private System.Windows.Forms.ComboBox cboTerrain;
        private System.Windows.Forms.Label lblPointage;
        private System.Windows.Forms.NumericUpDown nudPointage;
        private System.Windows.Forms.Label lblRemarque;
        private System.Windows.Forms.TextBox txtRemarque;
        private System.Windows.Forms.Label lblDateTitre;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnInscrire;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.ErrorProvider errMessage;
    }
}
