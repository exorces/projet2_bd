using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class menu : Form
    {
        private Employe employeConnecte;

        public menu()
        {
            InitializeComponent();
        }

        public menu(Employe employe) : this()
        {
            this.employeConnecte = employe;
        }

        private void menu_Load(object sender, EventArgs e)
        {
            if (employeConnecte == null) return;

            string descriptionRole = employeConnecte.TypesEmploye != null
                ? employeConnecte.TypesEmploye.Description
                : $"Type #{employeConnecte.NoTypeEmploye}";

            this.Text = $"OmniGolf — Menu Principal | {employeConnecte.Prenom} {employeConnecte.Nom} ({descriptionRole})";

            lblUtilisateur.Text = $"Connecté : {employeConnecte.Prenom} {employeConnecte.Nom} — {descriptionRole}";

            panel1.BackColor = Color.FromArgb(120, 0, 0, 0);
            panel2.BackColor = Color.FromArgb(120, 0, 0, 0);

            ConfigurerAccesParRole(employeConnecte.NoTypeEmploye);
        }

        private void ConfigurerAccesParRole(int role)
        {

            btnGestionEmployes.Visible = (role == 1 || role == 2);

            bool accesAbonnes = (role == 1 || role == 3 || role == 4);
            btnAbonnement.Visible = accesAbonnes;
            btnReabonnement.Visible = accesAbonnes;
            btnMiseAJourAbonnes.Visible = accesAbonnes;

            btnModifierPrix.Visible = (role == 1 || role == 2 || role == 3);

            btnInscriptionPartie.Visible = (role == 1 || role == 3 || role == 4);

            btnInscriptionDepense.Visible = (role != 4);

            bool accesRapportsStats = (role == 1 || role == 2 || role == 3);
            btnRapports.Visible = accesRapportsStats;
            btnStatistiques.Visible = accesRapportsStats;

            btnDeconnexion.Visible = true;
            btnSortie.Visible = true;
        }


        private void btnAbonnement_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmAbonnement frm = new frmAbonnement())
            {
                frm.ShowDialog();
            }
            this.Show();
        }


        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSortie_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnGestionEmployes_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmGestionEmployes frm = new frmGestionEmployes(employeConnecte))
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void btnReabonnement_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmReabonnement frm = new frmReabonnement())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void btnMiseAJourAbonnes_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmMiseAJourAbonnes frm = new frmMiseAJourAbonnes())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void btnModifierPrix_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmPrixDepenses frm = new frmPrixDepenses())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void btnInscriptionPartie_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmPartie frm = new frmPartie())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void btnInscriptionDepense_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmInscriptionDepense frm = new frmInscriptionDepense(employeConnecte))
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void btnRapports_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmRapports frm = new frmRapports())
            {
                frm.ShowDialog();
            }
            this.Show();
        }

        private void btnStatistiques_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (frmStatistiques frm = new frmStatistiques())
            {
                frm.ShowDialog();
            }
            this.Show();
        }
    }
}