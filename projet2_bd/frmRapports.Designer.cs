namespace WindowsFormsApp1
{
    partial class frmRapports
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lvDepEmploye = new System.Windows.Forms.ListView();
            this.lvDepEmployeCol1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDepEmployeCol2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDepEmployeCol3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDepEmployeCol4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lvDepAbonnement = new System.Windows.Forms.ListView();
            this.lvDepAbonnementCol1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDepAbonnementCol2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDepAbonnementCol3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDepAbonnementCol4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lvDepAnnee = new System.Windows.Forms.ListView();
            this.lvDepAnneeCol1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDepAnneeCol2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDepAnneeCol3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDepAnneeCol4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvDepAnneeCol5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.lvPartieTerrain = new System.Windows.Forms.ListView();
            this.lvPartieTerrainCol1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvPartieTerrainCol2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvPartieTerrainCol3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.lvPartieAbonnement = new System.Windows.Forms.ListView();
            this.lvPartieAbonnementCol1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvPartieAbonnementCol2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvPartieAbonnementCol3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.lvPartieAnnee = new System.Windows.Forms.ListView();
            this.lvPartieAnneeCol1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvPartieAnneeCol2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvPartieAnneeCol3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvPartieAnneeCol4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Font = new System.Drawing.Font("Rubik", 7.874999F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(12, 123);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1454, 551);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lvDepEmploye);
            this.tabPage1.Location = new System.Drawing.Point(8, 39);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1438, 504);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Dépenses par employé";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lvDepEmploye
            // 
            this.lvDepEmploye.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvDepEmployeCol1,
            this.lvDepEmployeCol2,
            this.lvDepEmployeCol3,
            this.lvDepEmployeCol4});
            this.lvDepEmploye.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvDepEmploye.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvDepEmploye.FullRowSelect = true;
            this.lvDepEmploye.GridLines = true;
            this.lvDepEmploye.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvDepEmploye.HideSelection = false;
            this.lvDepEmploye.Location = new System.Drawing.Point(3, 3);
            this.lvDepEmploye.Name = "lvDepEmploye";
            this.lvDepEmploye.Size = new System.Drawing.Size(1432, 498);
            this.lvDepEmploye.TabIndex = 0;
            this.lvDepEmploye.UseCompatibleStateImageBehavior = false;
            this.lvDepEmploye.View = System.Windows.Forms.View.Details;
            // 
            // lvDepEmployeCol1
            // 
            this.lvDepEmployeCol1.Text = "Type de service";
            this.lvDepEmployeCol1.Width = 300;
            // 
            // lvDepEmployeCol2
            // 
            this.lvDepEmployeCol2.Text = "Montant";
            this.lvDepEmployeCol2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvDepEmployeCol2.Width = 300;
            // 
            // lvDepEmployeCol3
            // 
            this.lvDepEmployeCol3.Text = "Date";
            this.lvDepEmployeCol3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvDepEmployeCol3.Width = 300;
            // 
            // lvDepEmployeCol4
            // 
            this.lvDepEmployeCol4.Text = "Abonné principal";
            this.lvDepEmployeCol4.Width = 300;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.lvDepAbonnement);
            this.tabPage2.Location = new System.Drawing.Point(8, 39);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1438, 504);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Dépenses par abonnement";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lvDepAbonnement
            // 
            this.lvDepAbonnement.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvDepAbonnementCol1,
            this.lvDepAbonnementCol2,
            this.lvDepAbonnementCol3,
            this.lvDepAbonnementCol4});
            this.lvDepAbonnement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvDepAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvDepAbonnement.FullRowSelect = true;
            this.lvDepAbonnement.GridLines = true;
            this.lvDepAbonnement.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvDepAbonnement.HideSelection = false;
            this.lvDepAbonnement.Location = new System.Drawing.Point(3, 3);
            this.lvDepAbonnement.Name = "lvDepAbonnement";
            this.lvDepAbonnement.Size = new System.Drawing.Size(1432, 498);
            this.lvDepAbonnement.TabIndex = 0;
            this.lvDepAbonnement.UseCompatibleStateImageBehavior = false;
            this.lvDepAbonnement.View = System.Windows.Forms.View.Details;
            // 
            // lvDepAbonnementCol1
            // 
            this.lvDepAbonnementCol1.Text = "Montant";
            this.lvDepAbonnementCol1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvDepAbonnementCol1.Width = 300;
            // 
            // lvDepAbonnementCol2
            // 
            this.lvDepAbonnementCol2.Text = "Date";
            this.lvDepAbonnementCol2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvDepAbonnementCol2.Width = 300;
            // 
            // lvDepAbonnementCol3
            // 
            this.lvDepAbonnementCol3.Text = "Type de service";
            this.lvDepAbonnementCol3.Width = 300;
            // 
            // lvDepAbonnementCol4
            // 
            this.lvDepAbonnementCol4.Text = "Employé";
            this.lvDepAbonnementCol4.Width = 300;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lvDepAnnee);
            this.tabPage3.Location = new System.Drawing.Point(8, 39);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1438, 504);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Dépenses par année";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lvDepAnnee
            // 
            this.lvDepAnnee.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvDepAnneeCol1,
            this.lvDepAnneeCol2,
            this.lvDepAnneeCol3,
            this.lvDepAnneeCol4,
            this.lvDepAnneeCol5});
            this.lvDepAnnee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvDepAnnee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvDepAnnee.FullRowSelect = true;
            this.lvDepAnnee.GridLines = true;
            this.lvDepAnnee.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvDepAnnee.HideSelection = false;
            this.lvDepAnnee.Location = new System.Drawing.Point(3, 3);
            this.lvDepAnnee.Name = "lvDepAnnee";
            this.lvDepAnnee.Size = new System.Drawing.Size(1432, 498);
            this.lvDepAnnee.TabIndex = 0;
            this.lvDepAnnee.UseCompatibleStateImageBehavior = false;
            this.lvDepAnnee.View = System.Windows.Forms.View.Details;
            // 
            // lvDepAnneeCol1
            // 
            this.lvDepAnneeCol1.Text = "Abonné principal";
            this.lvDepAnneeCol1.Width = 300;
            // 
            // lvDepAnneeCol2
            // 
            this.lvDepAnneeCol2.Text = "Montant";
            this.lvDepAnneeCol2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvDepAnneeCol2.Width = 300;
            // 
            // lvDepAnneeCol3
            // 
            this.lvDepAnneeCol3.Text = "Date";
            this.lvDepAnneeCol3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvDepAnneeCol3.Width = 300;
            // 
            // lvDepAnneeCol4
            // 
            this.lvDepAnneeCol4.Text = "Type de service";
            this.lvDepAnneeCol4.Width = 300;
            // 
            // lvDepAnneeCol5
            // 
            this.lvDepAnneeCol5.Text = "Employé";
            this.lvDepAnneeCol5.Width = 300;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.lvPartieTerrain);
            this.tabPage4.Location = new System.Drawing.Point(8, 39);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1438, 504);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Parties par terrain";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // lvPartieTerrain
            // 
            this.lvPartieTerrain.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvPartieTerrainCol1,
            this.lvPartieTerrainCol2,
            this.lvPartieTerrainCol3});
            this.lvPartieTerrain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvPartieTerrain.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvPartieTerrain.FullRowSelect = true;
            this.lvPartieTerrain.GridLines = true;
            this.lvPartieTerrain.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvPartieTerrain.HideSelection = false;
            this.lvPartieTerrain.Location = new System.Drawing.Point(3, 3);
            this.lvPartieTerrain.Name = "lvPartieTerrain";
            this.lvPartieTerrain.Size = new System.Drawing.Size(1432, 498);
            this.lvPartieTerrain.TabIndex = 0;
            this.lvPartieTerrain.UseCompatibleStateImageBehavior = false;
            this.lvPartieTerrain.View = System.Windows.Forms.View.Details;
            // 
            // lvPartieTerrainCol1
            // 
            this.lvPartieTerrainCol1.Text = "Date";
            this.lvPartieTerrainCol1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvPartieTerrainCol1.Width = 300;
            // 
            // lvPartieTerrainCol2
            // 
            this.lvPartieTerrainCol2.Text = "Abonné principal";
            this.lvPartieTerrainCol2.Width = 300;
            // 
            // lvPartieTerrainCol3
            // 
            this.lvPartieTerrainCol3.Text = "Pointage";
            this.lvPartieTerrainCol3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvPartieTerrainCol3.Width = 300;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.lvPartieAbonnement);
            this.tabPage5.Location = new System.Drawing.Point(8, 39);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(1438, 504);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Parties par abonnement";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // lvPartieAbonnement
            // 
            this.lvPartieAbonnement.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvPartieAbonnementCol1,
            this.lvPartieAbonnementCol2,
            this.lvPartieAbonnementCol3});
            this.lvPartieAbonnement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvPartieAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvPartieAbonnement.FullRowSelect = true;
            this.lvPartieAbonnement.GridLines = true;
            this.lvPartieAbonnement.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvPartieAbonnement.HideSelection = false;
            this.lvPartieAbonnement.Location = new System.Drawing.Point(3, 3);
            this.lvPartieAbonnement.Name = "lvPartieAbonnement";
            this.lvPartieAbonnement.Size = new System.Drawing.Size(1432, 498);
            this.lvPartieAbonnement.TabIndex = 0;
            this.lvPartieAbonnement.UseCompatibleStateImageBehavior = false;
            this.lvPartieAbonnement.View = System.Windows.Forms.View.Details;
            // 
            // lvPartieAbonnementCol1
            // 
            this.lvPartieAbonnementCol1.Text = "Date";
            this.lvPartieAbonnementCol1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvPartieAbonnementCol1.Width = 300;
            // 
            // lvPartieAbonnementCol2
            // 
            this.lvPartieAbonnementCol2.Text = "Terrain";
            this.lvPartieAbonnementCol2.Width = 300;
            // 
            // lvPartieAbonnementCol3
            // 
            this.lvPartieAbonnementCol3.Text = "Pointage";
            this.lvPartieAbonnementCol3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvPartieAbonnementCol3.Width = 300;
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.lvPartieAnnee);
            this.tabPage6.Location = new System.Drawing.Point(8, 39);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(1438, 504);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "Parties par année";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // lvPartieAnnee
            // 
            this.lvPartieAnnee.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvPartieAnneeCol1,
            this.lvPartieAnneeCol2,
            this.lvPartieAnneeCol3,
            this.lvPartieAnneeCol4});
            this.lvPartieAnnee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvPartieAnnee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvPartieAnnee.FullRowSelect = true;
            this.lvPartieAnnee.GridLines = true;
            this.lvPartieAnnee.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvPartieAnnee.HideSelection = false;
            this.lvPartieAnnee.Location = new System.Drawing.Point(3, 3);
            this.lvPartieAnnee.Name = "lvPartieAnnee";
            this.lvPartieAnnee.Size = new System.Drawing.Size(1432, 498);
            this.lvPartieAnnee.TabIndex = 0;
            this.lvPartieAnnee.UseCompatibleStateImageBehavior = false;
            this.lvPartieAnnee.View = System.Windows.Forms.View.Details;
            // 
            // lvPartieAnneeCol1
            // 
            this.lvPartieAnneeCol1.Text = "Date";
            this.lvPartieAnneeCol1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvPartieAnneeCol1.Width = 300;
            // 
            // lvPartieAnneeCol2
            // 
            this.lvPartieAnneeCol2.Text = "Abonné principal";
            this.lvPartieAnneeCol2.Width = 300;
            // 
            // lvPartieAnneeCol3
            // 
            this.lvPartieAnneeCol3.Text = "Terrain";
            this.lvPartieAnneeCol3.Width = 300;
            // 
            // lvPartieAnneeCol4
            // 
            this.lvPartieAnneeCol4.Text = "Pointage";
            this.lvPartieAnneeCol4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lvPartieAnneeCol4.Width = 300;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Reem Kufi", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(272, 95);
            this.label1.TabIndex = 1;
            this.label1.Text = "Rapports";
            // 
            // frmRapports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1482, 697);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmRapports";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapports";
            this.Load += new System.EventHandler(this.frmRapports_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.ListView lvDepEmploye;
        private System.Windows.Forms.ColumnHeader lvDepEmployeCol1;
        private System.Windows.Forms.ColumnHeader lvDepEmployeCol2;
        private System.Windows.Forms.ColumnHeader lvDepEmployeCol3;
        private System.Windows.Forms.ColumnHeader lvDepEmployeCol4;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.ListView lvDepAbonnement;
        private System.Windows.Forms.ColumnHeader lvDepAbonnementCol1;
        private System.Windows.Forms.ColumnHeader lvDepAbonnementCol2;
        private System.Windows.Forms.ColumnHeader lvDepAbonnementCol3;
        private System.Windows.Forms.ColumnHeader lvDepAbonnementCol4;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.ListView lvDepAnnee;
        private System.Windows.Forms.ColumnHeader lvDepAnneeCol1;
        private System.Windows.Forms.ColumnHeader lvDepAnneeCol2;
        private System.Windows.Forms.ColumnHeader lvDepAnneeCol3;
        private System.Windows.Forms.ColumnHeader lvDepAnneeCol4;
        private System.Windows.Forms.ColumnHeader lvDepAnneeCol5;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.ListView lvPartieTerrain;
        private System.Windows.Forms.ColumnHeader lvPartieTerrainCol1;
        private System.Windows.Forms.ColumnHeader lvPartieTerrainCol2;
        private System.Windows.Forms.ColumnHeader lvPartieTerrainCol3;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.ListView lvPartieAbonnement;
        private System.Windows.Forms.ColumnHeader lvPartieAbonnementCol1;
        private System.Windows.Forms.ColumnHeader lvPartieAbonnementCol2;
        private System.Windows.Forms.ColumnHeader lvPartieAbonnementCol3;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.ListView lvPartieAnnee;
        private System.Windows.Forms.ColumnHeader lvPartieAnneeCol1;
        private System.Windows.Forms.ColumnHeader lvPartieAnneeCol2;
        private System.Windows.Forms.ColumnHeader lvPartieAnneeCol3;
        private System.Windows.Forms.ColumnHeader lvPartieAnneeCol4;
        private System.Windows.Forms.Label label1;
    }
}
