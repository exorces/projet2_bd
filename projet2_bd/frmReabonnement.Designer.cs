namespace WindowsFormsApp1
{
    partial class frmReabonnement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReabonnement));
            this.cmbAbonnementsRenouvelables = new System.Windows.Forms.ComboBox();
            this.btnRenouveler = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtRemarqueRenouvellement = new System.Windows.Forms.TextBox();
            this.reabonnementBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.reabonnementBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.reabonnementBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.reabonnementBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.reabonnementBindingNavigator)).BeginInit();
            this.reabonnementBindingNavigator.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbAbonnementsRenouvelables
            // 
            this.cmbAbonnementsRenouvelables.FormattingEnabled = true;
            this.cmbAbonnementsRenouvelables.Location = new System.Drawing.Point(74, 129);
            this.cmbAbonnementsRenouvelables.Name = "cmbAbonnementsRenouvelables";
            this.cmbAbonnementsRenouvelables.Size = new System.Drawing.Size(316, 33);
            this.cmbAbonnementsRenouvelables.TabIndex = 0;
            // 
            // btnRenouveler
            // 
            this.btnRenouveler.Location = new System.Drawing.Point(74, 390);
            this.btnRenouveler.Name = "btnRenouveler";
            this.btnRenouveler.Size = new System.Drawing.Size(326, 63);
            this.btnRenouveler.TabIndex = 1;
            this.btnRenouveler.Text = "Renouveler";
            this.btnRenouveler.UseVisualStyleBackColor = true;
            this.btnRenouveler.Click += new System.EventHandler(this.btnRenouveler_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtRemarqueRenouvellement
            // 
            this.txtRemarqueRenouvellement.Location = new System.Drawing.Point(502, 131);
            this.txtRemarqueRenouvellement.Name = "txtRemarqueRenouvellement";
            this.txtRemarqueRenouvellement.Size = new System.Drawing.Size(323, 31);
            this.txtRemarqueRenouvellement.TabIndex = 3;
            // 
            // reabonnementBindingSource
            // 
            this.reabonnementBindingSource.DataSource = typeof(WindowsFormsApp1.Reabonnement);
            // 
            // reabonnementBindingNavigator
            // 
            this.reabonnementBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.reabonnementBindingNavigator.BindingSource = this.reabonnementBindingSource;
            this.reabonnementBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.reabonnementBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.reabonnementBindingNavigator.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.reabonnementBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.reabonnementBindingNavigatorSaveItem});
            this.reabonnementBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.reabonnementBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.reabonnementBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.reabonnementBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.reabonnementBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.reabonnementBindingNavigator.Name = "reabonnementBindingNavigator";
            this.reabonnementBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.reabonnementBindingNavigator.Size = new System.Drawing.Size(1037, 42);
            this.reabonnementBindingNavigator.TabIndex = 4;
            this.reabonnementBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(46, 36);
            this.bindingNavigatorAddNewItem.Text = "Add new";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(70, 36);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(46, 36);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(46, 36);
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
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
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
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 42);
            // 
            // reabonnementBindingNavigatorSaveItem
            // 
            this.reabonnementBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.reabonnementBindingNavigatorSaveItem.Enabled = false;
            this.reabonnementBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("reabonnementBindingNavigatorSaveItem.Image")));
            this.reabonnementBindingNavigatorSaveItem.Name = "reabonnementBindingNavigatorSaveItem";
            this.reabonnementBindingNavigatorSaveItem.Size = new System.Drawing.Size(46, 36);
            this.reabonnementBindingNavigatorSaveItem.Text = "Save Data";
            // 
            // frmReabonnement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1037, 731);
            this.Controls.Add(this.reabonnementBindingNavigator);
            this.Controls.Add(this.txtRemarqueRenouvellement);
            this.Controls.Add(this.btnRenouveler);
            this.Controls.Add(this.cmbAbonnementsRenouvelables);
            this.Name = "frmReabonnement";
            this.Text = "frmReabonnement";
            this.Load += new System.EventHandler(this.frmReabonnement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.reabonnementBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.reabonnementBindingNavigator)).EndInit();
            this.reabonnementBindingNavigator.ResumeLayout(false);
            this.reabonnementBindingNavigator.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbAbonnementsRenouvelables;
        private System.Windows.Forms.Button btnRenouveler;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtRemarqueRenouvellement;
        private System.Windows.Forms.BindingSource reabonnementBindingSource;
        private System.Windows.Forms.BindingNavigator reabonnementBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton reabonnementBindingNavigatorSaveItem;
    }
}