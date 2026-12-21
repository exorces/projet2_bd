namespace WindowsFormsApp1
{
    partial class frmMiseAJourAbonnes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMiseAJourAbonnes));
            this.abonnementBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.abonnementBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.dgvAbonnes = new System.Windows.Forms.DataGridView();
            this.dependantsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dgvDependants = new System.Windows.Forms.DataGridView();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateAbonnement = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NoTypeAbonnement = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Prenom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sexe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateNaissance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ville = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Courriel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdDep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdAbonnementDep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NomDep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrenomDep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SexeDep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateNaissanceDep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.abonnementBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.abonnementBindingNavigator)).BeginInit();
            this.abonnementBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonnes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependantsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDependants)).BeginInit();
            this.SuspendLayout();
            // 
            // abonnementBindingSource
            // 
            this.abonnementBindingSource.DataSource = typeof(WindowsFormsApp1.Abonnement);
            // 
            // abonnementBindingNavigator
            // 
            this.abonnementBindingNavigator.AddNewItem = null;
            this.abonnementBindingNavigator.BindingSource = this.abonnementBindingSource;
            this.abonnementBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.abonnementBindingNavigator.DeleteItem = null;
            this.abonnementBindingNavigator.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.abonnementBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2});
            this.abonnementBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.abonnementBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.abonnementBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.abonnementBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.abonnementBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.abonnementBindingNavigator.Name = "abonnementBindingNavigator";
            this.abonnementBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.abonnementBindingNavigator.Size = new System.Drawing.Size(2048, 50);
            this.abonnementBindingNavigator.TabIndex = 0;
            this.abonnementBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(46, 44);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(46, 36);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 42);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 39);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(70, 36);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 42);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(46, 36);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(46, 36);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 42);
            // 
            // dgvAbonnes
            // 
            this.dgvAbonnes.AutoGenerateColumns = false;
            this.dgvAbonnes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAbonnes.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvAbonnes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAbonnes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.DateAbonnement,
            this.NoTypeAbonnement,
            this.Nom,
            this.Prenom,
            this.Sexe,
            this.DateNaissance,
            this.Ville,
            this.Courriel});
            this.dgvAbonnes.DataSource = this.abonnementBindingSource;
            this.dgvAbonnes.Location = new System.Drawing.Point(12, 133);
            this.dgvAbonnes.Name = "dgvAbonnes";
            this.dgvAbonnes.RowHeadersWidth = 82;
            this.dgvAbonnes.RowTemplate.Height = 33;
            this.dgvAbonnes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvAbonnes.Size = new System.Drawing.Size(1758, 374);
            this.dgvAbonnes.TabIndex = 1;
            this.dgvAbonnes.SelectionChanged += new System.EventHandler(this.dgvAbonnes_SelectionChanged);
            // 
            // dependantsBindingSource
            // 
            this.dependantsBindingSource.DataMember = "Dependants";
            this.dependantsBindingSource.DataSource = this.abonnementBindingSource;
            // 
            // dgvDependants
            // 
            this.dgvDependants.AutoGenerateColumns = false;
            this.dgvDependants.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDependants.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvDependants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDependants.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdDep,
            this.IdAbonnementDep,
            this.NomDep,
            this.PrenomDep,
            this.SexeDep,
            this.DateNaissanceDep});
            this.dgvDependants.DataSource = this.dependantsBindingSource;
            this.dgvDependants.Location = new System.Drawing.Point(12, 633);
            this.dgvDependants.Name = "dgvDependants";
            this.dgvDependants.RowHeadersWidth = 82;
            this.dgvDependants.RowTemplate.Height = 33;
            this.dgvDependants.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDependants.Size = new System.Drawing.Size(1758, 313);
            this.dgvDependants.TabIndex = 2;
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Location = new System.Drawing.Point(1340, 970);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(430, 101);
            this.btnEnregistrer.TabIndex = 3;
            this.btnEnregistrer.Text = "Enregistrer les modifications";
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.MinimumWidth = 10;
            this.Id.Name = "Id";
            // 
            // DateAbonnement
            // 
            this.DateAbonnement.DataPropertyName = "DateAbonnement";
            this.DateAbonnement.HeaderText = "DateAbonnement";
            this.DateAbonnement.MinimumWidth = 10;
            this.DateAbonnement.Name = "DateAbonnement";
            // 
            // NoTypeAbonnement
            // 
            this.NoTypeAbonnement.DataPropertyName = "NoTypeAbonnement";
            this.NoTypeAbonnement.HeaderText = "NoTypeAbonnement";
            this.NoTypeAbonnement.MinimumWidth = 10;
            this.NoTypeAbonnement.Name = "NoTypeAbonnement";
            // 
            // Nom
            // 
            this.Nom.DataPropertyName = "Nom";
            this.Nom.HeaderText = "Nom";
            this.Nom.MinimumWidth = 10;
            this.Nom.Name = "Nom";
            // 
            // Prenom
            // 
            this.Prenom.DataPropertyName = "Prenom";
            this.Prenom.HeaderText = "Prenom";
            this.Prenom.MinimumWidth = 10;
            this.Prenom.Name = "Prenom";
            // 
            // Sexe
            // 
            this.Sexe.DataPropertyName = "Sexe";
            this.Sexe.HeaderText = "Sexe";
            this.Sexe.MinimumWidth = 10;
            this.Sexe.Name = "Sexe";
            // 
            // DateNaissance
            // 
            this.DateNaissance.DataPropertyName = "DateNaissance";
            this.DateNaissance.HeaderText = "DateNaissance";
            this.DateNaissance.MinimumWidth = 10;
            this.DateNaissance.Name = "DateNaissance";
            // 
            // Ville
            // 
            this.Ville.DataPropertyName = "Ville";
            this.Ville.HeaderText = "Ville";
            this.Ville.MinimumWidth = 10;
            this.Ville.Name = "Ville";
            // 
            // Courriel
            // 
            this.Courriel.DataPropertyName = "Courriel";
            this.Courriel.HeaderText = "Courriel";
            this.Courriel.MinimumWidth = 10;
            this.Courriel.Name = "Courriel";
            // 
            // IdDep
            // 
            this.IdDep.DataPropertyName = "Id";
            this.IdDep.HeaderText = "Id";
            this.IdDep.MinimumWidth = 10;
            this.IdDep.Name = "IdDep";
            // 
            // IdAbonnementDep
            // 
            this.IdAbonnementDep.DataPropertyName = "IdAbonnement";
            this.IdAbonnementDep.HeaderText = "IdAbonnement";
            this.IdAbonnementDep.MinimumWidth = 10;
            this.IdAbonnementDep.Name = "IdAbonnementDep";
            // 
            // NomDep
            // 
            this.NomDep.DataPropertyName = "Nom";
            this.NomDep.HeaderText = "Nom";
            this.NomDep.MinimumWidth = 10;
            this.NomDep.Name = "NomDep";
            // 
            // PrenomDep
            // 
            this.PrenomDep.DataPropertyName = "Prenom";
            this.PrenomDep.HeaderText = "Prenom";
            this.PrenomDep.MinimumWidth = 10;
            this.PrenomDep.Name = "PrenomDep";
            // 
            // SexeDep
            // 
            this.SexeDep.DataPropertyName = "Sexe";
            this.SexeDep.HeaderText = "Sexe";
            this.SexeDep.MinimumWidth = 10;
            this.SexeDep.Name = "SexeDep";
            // 
            // DateNaissanceDep
            // 
            this.DateNaissanceDep.DataPropertyName = "DateNaissance";
            this.DateNaissanceDep.HeaderText = "DateNaissance";
            this.DateNaissanceDep.MinimumWidth = 10;
            this.DateNaissanceDep.Name = "DateNaissanceDep";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 141);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 575);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(231, 42);
            this.label2.TabIndex = 5;
            this.label2.Text = "Dépendants";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(317, 42);
            this.label3.TabIndex = 6;
            this.label3.Text = "Abonné Principal";
            // 
            // frmMiseAJourAbonnes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(2048, 1083);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnEnregistrer);
            this.Controls.Add(this.dgvDependants);
            this.Controls.Add(this.dgvAbonnes);
            this.Controls.Add(this.abonnementBindingNavigator);
            this.Name = "frmMiseAJourAbonnes";
            this.Text = "frmMiseAJourAbonnes";
            this.Load += new System.EventHandler(this.frmMiseAJourAbonnes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.abonnementBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.abonnementBindingNavigator)).EndInit();
            this.abonnementBindingNavigator.ResumeLayout(false);
            this.abonnementBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonnes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependantsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDependants)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource abonnementBindingSource;
        private System.Windows.Forms.BindingNavigator abonnementBindingNavigator;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.DataGridView dgvAbonnes;
        private System.Windows.Forms.BindingSource dependantsBindingSource;
        private System.Windows.Forms.DataGridView dgvDependants;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateAbonnement;
        private System.Windows.Forms.DataGridViewTextBoxColumn NoTypeAbonnement;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Prenom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sexe;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateNaissance;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ville;
        private System.Windows.Forms.DataGridViewTextBoxColumn Courriel;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdDep;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdAbonnementDep;
        private System.Windows.Forms.DataGridViewTextBoxColumn NomDep;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrenomDep;
        private System.Windows.Forms.DataGridViewTextBoxColumn SexeDep;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateNaissanceDep;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}