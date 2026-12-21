using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Ouvrir(Form f)
        {
            using (f)
            {
                Hide();
                f.ShowDialog(this);
                Show();
            }
        }

        private void btnPrix_Click(object sender, EventArgs e)
        {
            Ouvrir(new frmPrix());
        }

        private void btnPartie_Click(object sender, EventArgs e)
        {
            Ouvrir(new frmPartie());
        }

        private void btnRapports_Click(object sender, EventArgs e)
        {
            Ouvrir(new frmRapports());
        }

        private void btnStatistiques_Click(object sender, EventArgs e)
        {
            Ouvrir(new frmStatistiques());
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}