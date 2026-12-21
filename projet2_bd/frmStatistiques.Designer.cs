namespace WindowsFormsApp1
{
    partial class frmStatistiques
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabStat1 = new System.Windows.Forms.TabPage();
            this.dgvStat1 = new System.Windows.Forms.DataGridView();
            this.tabStat2 = new System.Windows.Forms.TabPage();
            this.dgvStat2 = new System.Windows.Forms.DataGridView();
            this.tabStat3 = new System.Windows.Forms.TabPage();
            this.dgvStat3 = new System.Windows.Forms.DataGridView();
            this.tabStat4 = new System.Windows.Forms.TabPage();
            this.dgvStat4 = new System.Windows.Forms.DataGridView();
            this.tabStat5 = new System.Windows.Forms.TabPage();
            this.dgvStat5 = new System.Windows.Forms.DataGridView();
            this.tabStat6 = new System.Windows.Forms.TabPage();
            this.dgvStat6 = new System.Windows.Forms.DataGridView();
            this.btnActualiser = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabStat1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat1)).BeginInit();
            this.tabStat2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat2)).BeginInit();
            this.tabStat3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat3)).BeginInit();
            this.tabStat4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat4)).BeginInit();
            this.tabStat5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat5)).BeginInit();
            this.tabStat6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat6)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.Location = new System.Drawing.Point(37, 32);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(260, 59);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Statistiques";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(41, 111);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(0, 32);
            this.lblInfo.TabIndex = 1;
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabStat1);
            this.tabControl1.Controls.Add(this.tabStat2);
            this.tabControl1.Controls.Add(this.tabStat3);
            this.tabControl1.Controls.Add(this.tabStat4);
            this.tabControl1.Controls.Add(this.tabStat5);
            this.tabControl1.Controls.Add(this.tabStat6);
            this.tabControl1.Font = new System.Drawing.Font("Rubik", 7.874999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(37, 166);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1857, 1024);
            this.tabControl1.TabIndex = 2;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabStat1
            // 
            this.tabStat1.Controls.Add(this.dgvStat1);
            this.tabStat1.Location = new System.Drawing.Point(8, 39);
            this.tabStat1.Name = "tabStat1";
            this.tabStat1.Padding = new System.Windows.Forms.Padding(6);
            this.tabStat1.Size = new System.Drawing.Size(1841, 977);
            this.tabStat1.TabIndex = 0;
            this.tabStat1.Text = "Abonnements / année";
            this.tabStat1.UseVisualStyleBackColor = true;
            // 
            // dgvStat1
            // 
            this.dgvStat1.AllowUserToAddRows = false;
            this.dgvStat1.AllowUserToDeleteRows = false;
            this.dgvStat1.AllowUserToResizeRows = false;
            this.dgvStat1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvStat1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStat1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStat1.Location = new System.Drawing.Point(6, 6);
            this.dgvStat1.Name = "dgvStat1";
            this.dgvStat1.ReadOnly = true;
            this.dgvStat1.RowHeadersVisible = false;
            this.dgvStat1.RowHeadersWidth = 82;
            this.dgvStat1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStat1.Size = new System.Drawing.Size(1829, 965);
            this.dgvStat1.TabIndex = 0;
            // 
            // tabStat2
            // 
            this.tabStat2.Controls.Add(this.dgvStat2);
            this.tabStat2.Location = new System.Drawing.Point(8, 39);
            this.tabStat2.Name = "tabStat2";
            this.tabStat2.Padding = new System.Windows.Forms.Padding(6);
            this.tabStat2.Size = new System.Drawing.Size(1841, 977);
            this.tabStat2.TabIndex = 1;
            this.tabStat2.Text = "Abonnements / mois";
            this.tabStat2.UseVisualStyleBackColor = true;
            // 
            // dgvStat2
            // 
            this.dgvStat2.AllowUserToAddRows = false;
            this.dgvStat2.AllowUserToDeleteRows = false;
            this.dgvStat2.AllowUserToResizeRows = false;
            this.dgvStat2.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvStat2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStat2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStat2.Location = new System.Drawing.Point(6, 6);
            this.dgvStat2.Name = "dgvStat2";
            this.dgvStat2.ReadOnly = true;
            this.dgvStat2.RowHeadersVisible = false;
            this.dgvStat2.RowHeadersWidth = 82;
            this.dgvStat2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStat2.Size = new System.Drawing.Size(1829, 965);
            this.dgvStat2.TabIndex = 0;
            // 
            // tabStat3
            // 
            this.tabStat3.Controls.Add(this.dgvStat3);
            this.tabStat3.Location = new System.Drawing.Point(8, 39);
            this.tabStat3.Name = "tabStat3";
            this.tabStat3.Padding = new System.Windows.Forms.Padding(6);
            this.tabStat3.Size = new System.Drawing.Size(1841, 977);
            this.tabStat3.TabIndex = 2;
            this.tabStat3.Text = "Parties / année";
            this.tabStat3.UseVisualStyleBackColor = true;
            // 
            // dgvStat3
            // 
            this.dgvStat3.AllowUserToAddRows = false;
            this.dgvStat3.AllowUserToDeleteRows = false;
            this.dgvStat3.AllowUserToResizeRows = false;
            this.dgvStat3.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvStat3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStat3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStat3.Location = new System.Drawing.Point(6, 6);
            this.dgvStat3.Name = "dgvStat3";
            this.dgvStat3.ReadOnly = true;
            this.dgvStat3.RowHeadersVisible = false;
            this.dgvStat3.RowHeadersWidth = 82;
            this.dgvStat3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStat3.Size = new System.Drawing.Size(1829, 965);
            this.dgvStat3.TabIndex = 0;
            // 
            // tabStat4
            // 
            this.tabStat4.Controls.Add(this.dgvStat4);
            this.tabStat4.Location = new System.Drawing.Point(8, 39);
            this.tabStat4.Name = "tabStat4";
            this.tabStat4.Padding = new System.Windows.Forms.Padding(6);
            this.tabStat4.Size = new System.Drawing.Size(1841, 977);
            this.tabStat4.TabIndex = 3;
            this.tabStat4.Text = "Parties / mois";
            this.tabStat4.UseVisualStyleBackColor = true;
            // 
            // dgvStat4
            // 
            this.dgvStat4.AllowUserToAddRows = false;
            this.dgvStat4.AllowUserToDeleteRows = false;
            this.dgvStat4.AllowUserToResizeRows = false;
            this.dgvStat4.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvStat4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStat4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStat4.Location = new System.Drawing.Point(6, 6);
            this.dgvStat4.Name = "dgvStat4";
            this.dgvStat4.ReadOnly = true;
            this.dgvStat4.RowHeadersVisible = false;
            this.dgvStat4.RowHeadersWidth = 82;
            this.dgvStat4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStat4.Size = new System.Drawing.Size(1829, 965);
            this.dgvStat4.TabIndex = 0;
            // 
            // tabStat5
            // 
            this.tabStat5.Controls.Add(this.dgvStat5);
            this.tabStat5.Location = new System.Drawing.Point(8, 39);
            this.tabStat5.Name = "tabStat5";
            this.tabStat5.Padding = new System.Windows.Forms.Padding(6);
            this.tabStat5.Size = new System.Drawing.Size(1841, 977);
            this.tabStat5.TabIndex = 4;
            this.tabStat5.Text = "Dépenses / année";
            this.tabStat5.UseVisualStyleBackColor = true;
            // 
            // dgvStat5
            // 
            this.dgvStat5.AllowUserToAddRows = false;
            this.dgvStat5.AllowUserToDeleteRows = false;
            this.dgvStat5.AllowUserToResizeRows = false;
            this.dgvStat5.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvStat5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStat5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStat5.Location = new System.Drawing.Point(6, 6);
            this.dgvStat5.Name = "dgvStat5";
            this.dgvStat5.ReadOnly = true;
            this.dgvStat5.RowHeadersVisible = false;
            this.dgvStat5.RowHeadersWidth = 82;
            this.dgvStat5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStat5.Size = new System.Drawing.Size(1829, 965);
            this.dgvStat5.TabIndex = 0;
            // 
            // tabStat6
            // 
            this.tabStat6.Controls.Add(this.dgvStat6);
            this.tabStat6.Location = new System.Drawing.Point(8, 39);
            this.tabStat6.Name = "tabStat6";
            this.tabStat6.Padding = new System.Windows.Forms.Padding(6);
            this.tabStat6.Size = new System.Drawing.Size(1841, 977);
            this.tabStat6.TabIndex = 5;
            this.tabStat6.Text = "Dépenses / mois";
            this.tabStat6.UseVisualStyleBackColor = true;
            // 
            // dgvStat6
            // 
            this.dgvStat6.AllowUserToAddRows = false;
            this.dgvStat6.AllowUserToDeleteRows = false;
            this.dgvStat6.AllowUserToResizeRows = false;
            this.dgvStat6.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvStat6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStat6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStat6.Location = new System.Drawing.Point(6, 6);
            this.dgvStat6.Name = "dgvStat6";
            this.dgvStat6.ReadOnly = true;
            this.dgvStat6.RowHeadersVisible = false;
            this.dgvStat6.RowHeadersWidth = 82;
            this.dgvStat6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStat6.Size = new System.Drawing.Size(1829, 965);
            this.dgvStat6.TabIndex = 0;
            // 
            // btnActualiser
            // 
            this.btnActualiser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualiser.Location = new System.Drawing.Point(1690, 43);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(204, 64);
            this.btnActualiser.TabIndex = 3;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = true;
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            // 
            // frmStatistiques
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1931, 1233);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnActualiser);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1300, 853);
            this.Name = "frmStatistiques";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Statistiques";
            this.Load += new System.EventHandler(this.frmStatistiques_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabStat1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat1)).EndInit();
            this.tabStat2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat2)).EndInit();
            this.tabStat3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat3)).EndInit();
            this.tabStat4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat4)).EndInit();
            this.tabStat5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat5)).EndInit();
            this.tabStat6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStat6)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabStat1;
        private System.Windows.Forms.DataGridView dgvStat1;
        private System.Windows.Forms.TabPage tabStat2;
        private System.Windows.Forms.DataGridView dgvStat2;
        private System.Windows.Forms.TabPage tabStat3;
        private System.Windows.Forms.DataGridView dgvStat3;
        private System.Windows.Forms.TabPage tabStat4;
        private System.Windows.Forms.DataGridView dgvStat4;
        private System.Windows.Forms.TabPage tabStat5;
        private System.Windows.Forms.DataGridView dgvStat5;
        private System.Windows.Forms.TabPage tabStat6;
        private System.Windows.Forms.DataGridView dgvStat6;
        private System.Windows.Forms.Button btnActualiser;
    }
}
