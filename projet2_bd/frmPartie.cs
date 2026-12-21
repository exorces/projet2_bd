using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Transactions;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Cas d'utilisation : Inscription d'une partie de golf jouée.
    /// </summary>
    public partial class frmPartie : Form
    {
        private LaBaseDataContext dataContext = new LaBaseDataContext();

        public frmPartie()
        {
            InitializeComponent();
        }

        private void frmPartie_Load(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Today.ToLongDateString();

            try
            {
                // chargement des abonnements (combo)
                cboAbonnement.DisplayMember = "Affichage";
                cboAbonnement.ValueMember = "Id";
                cboAbonnement.DataSource =
                    (from unAbonnement in dataContext.Abonnements
                     orderby unAbonnement.Nom, unAbonnement.Prenom
                     select new IdEtNomAbonne(unAbonnement.Id, unAbonnement.Prenom + " " + unAbonnement.Nom))
                    .ToList();
                cboAbonnement.SelectedIndex = -1;

                // chargement des terrains (combo)
                cboTerrain.DisplayMember = "Affichage";
                cboTerrain.ValueMember = "No";
                cboTerrain.DataSource =
                    (from unTerrain in dataContext.Terrains
                     orderby unTerrain.Nom
                     select new NoEtNomTerrain(unTerrain.No, unTerrain.Nom, unTerrain.NombreTrous))
                    .ToList();
                cboTerrain.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Impossible de charger les données");
            }

            lblStatut.Text = "";
            nudPointage.Enabled = false;
        }

        // ---------- Affichage du statut de l'abonné ----------

        private void cboAbonnement_SelectedIndexChanged(object sender, EventArgs e)
        {
            IdEtNomAbonne abonne = cboAbonnement.SelectedItem as IdEtNomAbonne;
            if (abonne == null)
            {
                lblStatut.Text = "";
                return;
            }

            if (AbonnementHelper.EstAbonnementActif(dataContext, abonne.Id))
            {
                lblStatut.Text = "Abonnement actif pour " + DateTime.Today.Year;
                lblStatut.ForeColor = Color.ForestGreen;
            }
            else
            {
                lblStatut.Text = "Désabonné : aucun abonnement ni réabonnement en " + DateTime.Today.Year;
                lblStatut.ForeColor = Color.Firebrick;
            }
        }

        private void cboTerrain_SelectedIndexChanged(object sender, EventArgs e)
        {
            NoEtNomTerrain terrain = cboTerrain.SelectedItem as NoEtNomTerrain;
            if (terrain == null)
            {
                nudPointage.Enabled = false;
                return;
            }

            // Au moins 1 coup par trou, au plus 10 coups par trou.
            nudPointage.Enabled = true;
            nudPointage.Minimum = terrain.NombreTrous;
            nudPointage.Maximum = terrain.NombreTrous * 10;
            nudPointage.Value = terrain.NombreTrous == 18 ? 90 : 45;
        }

        // ---------- Validation ----------

        private void cboAbonnement_Validating(object sender, CancelEventArgs e)
        {
            IdEtNomAbonne abonne = cboAbonnement.SelectedItem as IdEtNomAbonne;

            if (abonne == null)
            {
                errMessage.SetError(cboAbonnement, "Vous devez sélectionner un abonné");
                e.Cancel = true;
            }
            else if (!AbonnementHelper.EstAbonnementActif(dataContext, abonne.Id))
            {
                errMessage.SetError(cboAbonnement, "Cet abonné ne s'est pas réabonné en " + DateTime.Today.Year);
                e.Cancel = true;
            }
            else errMessage.SetError(cboAbonnement, "");
        }

        private void cboTerrain_Validating(object sender, CancelEventArgs e)
        {
            if (cboTerrain.SelectedItem == null)
            {
                errMessage.SetError(cboTerrain, "Vous devez sélectionner un terrain");
                e.Cancel = true;
            }
            else errMessage.SetError(cboTerrain, "");
        }

        // ---------- Inscription ----------

        private void btnInscrire_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren(ValidationConstraints.Enabled))
                return;

            string idAbonnement = (string)cboAbonnement.SelectedValue;
            int noTerrain = (int)cboTerrain.SelectedValue;
            DateTime aujourdhui = DateTime.Today;

            // une seule partie par abonné, par terrain et par jour (clé primaire)
            bool existeDeja = (from unePartie in dataContext.PartiesJouees
                               where unePartie.IdAbonnement == idAbonnement
                                  && unePartie.NoTerrain == noTerrain
                                  && unePartie.DatePartie == aujourdhui
                               select unePartie).Any();
            if (existeDeja)
            {
                MessageBox.Show("Une partie est déjà inscrite aujourd'hui pour cet abonné sur ce terrain.",
                    "Inscription d'une partie");
                return;
            }

            string remarque = txtRemarque.Text.Trim();

            var nouvellePartie = new PartiesJouee
            {
                IdAbonnement = idAbonnement,
                NoTerrain = noTerrain,
                DatePartie = aujourdhui,
                Pointage = (int)nudPointage.Value,
                Remarque = remarque == "" ? null : remarque
            };

            // insère la partie dans le contexte
            dataContext.PartiesJouees.InsertOnSubmit(nouvellePartie);

            using (var porteeTransaction = new TransactionScope())
            {
                try
                {
                    dataContext.SubmitChanges();
                    porteeTransaction.Complete();

                    MessageBox.Show("La partie de " + cboAbonnement.Text + " sur le terrain " + cboTerrain.Text +
                        " (pointage " + nudPointage.Value + ") a été inscrite.", "Inscription d'une partie");
                    txtRemarque.Clear();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                        MessageBox.Show("Un autre utilisateur vient d'inscrire cette partie.", "Conflit d'accès");
                    else
                        MessageBox.Show(ex.Message, "Impossible de modifier la base de données");

                    // vide les insertions en attente pour ne pas bloquer les prochains essais
                    dataContext = new LaBaseDataContext();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Impossible de modifier la base de données");
                    dataContext = new LaBaseDataContext();
                }
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

    // ---------- Classes pour les listes déroulantes ----------

    public class IdEtNomAbonne
    {
        public string Id { get; set; }
        public string NomComplet { get; set; }
        public string Affichage { get { return Id + " - " + NomComplet; } }

        public IdEtNomAbonne(string id, string nomComplet)
        {
            Id = id;
            NomComplet = nomComplet;
        }
    }

    public class NoEtNomTerrain
    {
        public int No { get; set; }
        public string Nom { get; set; }
        public int NombreTrous { get; set; }
        public string Affichage { get { return Nom; } }

        public NoEtNomTerrain(int no, string nom, int nombreTrous)
        {
            No = no;
            Nom = nom;
            NombreTrous = nombreTrous;
        }
    }
}
