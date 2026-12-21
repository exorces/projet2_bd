using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class login : Form
    {
        private LaBaseDataContext monDataContext = new LaBaseDataContext();

        public login()
        {
            InitializeComponent();
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string texteNoEmploye = tbxNoEmploye.Text.Trim();
            string motDePasse = tbxMdP.Text;

            if (string.IsNullOrWhiteSpace(texteNoEmploye) || string.IsNullOrWhiteSpace(motDePasse))
            {
                MessageBox.Show("Veuillez entrer votre numéro d'employé et votre mot de passe.",
                    "Champs obligatoires", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbxNoEmploye.Focus();
                return;
            }

            if (!int.TryParse(texteNoEmploye, out int noEmploye))
            {
                MessageBox.Show("Le numéro d'employé doit être un nombre entier.",
                    "Format invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbxNoEmploye.Focus();
                tbxNoEmploye.SelectAll();
                return;
            }

            if (!EstMotDePasseValide(motDePasse))
            {
                MessageBox.Show("Le mot de passe doit contenir au moins 8 caractères, incluant au moins une lettre, un chiffre et un caractère spécial.",
                    "Mot de passe invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbxMdP.Focus();
                tbxMdP.SelectAll();
                return;
            }

            try
            {
                Employe employeConnecte = (from emp in monDataContext.Employes
                                           where emp.No == noEmploye && emp.MotDePasse == motDePasse
                                           select emp).FirstOrDefault();

                if (employeConnecte == null)
                {
                    MessageBox.Show("Numéro d'employé ou mot de passe incorrect.",
                        "Échec de l'authentification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbxMdP.Clear();
                    tbxMdP.Focus();
                    return;
                }

                this.Hide();

                menu menuPrincipal = new menu(employeConnecte);
                menuPrincipal.ShowDialog();

                tbxNoEmploye.Clear();
                tbxMdP.Clear();
                this.Show();
                tbxNoEmploye.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de connexion à la base de données : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool EstMotDePasseValide(string motDePasse)
        {
            if (motDePasse.Length < 8)
                return false;

            bool contientLettre = motDePasse.Any(char.IsLetter);
            bool contientChiffre = motDePasse.Any(char.IsDigit);
            bool contientSpecial = motDePasse.Any(c => !char.IsLetterOrDigit(c));

            return contientLettre && contientChiffre && contientSpecial;
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
