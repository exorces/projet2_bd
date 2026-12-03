using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Cas d'utilisation : Inscription d'une partie de golf jouée.
    /// </summary>
    public partial class frmPartie : Form
    {
        private class ItemAbonnement
        {
            public string Id { get; set; }
            public string Prenom { get; set; }
            public string Nom { get; set; }
            public string Affichage { get { return Id + " - " + Prenom + " " + Nom; } }
        }

        private class ItemTerrain
        {
            public int No { get; set; }
            public string Nom { get; set; }
            public int NombreTrous { get; set; }
            public string Affichage { get { return Nom + " (" + NombreTrous + " trous)"; } }
        }

        public frmPartie()
        {
            InitializeComponent();
        }

        private void frmPartie_Load(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Today.ToLongDateString();
            ChargerListes();
        }

        private void ChargerListes()
        {
            try
            {
                using (LaBaseDataContext db = new LaBaseDataContext())
                {
                    List<ItemAbonnement> abonnements =
                        (from a in db.Abonnements
                         orderby a.Nom, a.Prenom
                         select new ItemAbonnement { Id = a.Id, Prenom = a.Prenom, Nom = a.Nom }).ToList();

                    List<ItemTerrain> terrains =
                        (from t in db.Terrains
                         orderby t.Nom
                         select new ItemTerrain { No = t.No, Nom = t.Nom, NombreTrous = t.NombreTrous }).ToList();

                    cboAbonnement.SelectedIndexChanged -= cboAbonnement_SelectedIndexChanged;
                    cboAbonnement.DisplayMember = "Affichage";
                    cboAbonnement.ValueMember = "Id";
                    cboAbonnement.DataSource = abonnements;
                    cboAbonnement.SelectedIndex = -1;
                    cboAbonnement.SelectedIndexChanged += cboAbonnement_SelectedIndexChanged;

                    cboTerrain.SelectedIndexChanged -= cboTerrain_SelectedIndexChanged;
                    cboTerrain.DisplayMember = "Affichage";
                    cboTerrain.ValueMember = "No";
                    cboTerrain.DataSource = terrains;
                    cboTerrain.SelectedIndex = -1;
                    cboTerrain.SelectedIndexChanged += cboTerrain_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des données :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            lblStatut.Text = "";
            nudPointage.Enabled = false;
        }

        private void cboAbonnement_SelectedIndexChanged(object sender, EventArgs e)
        {
            ItemAbonnement abo = cboAbonnement.SelectedItem as ItemAbonnement;
            if (abo == null)
            {
                lblStatut.Text = "";
                return;
            }

            try
            {
                using (LaBaseDataContext db = new LaBaseDataContext())
                {
                    if (AbonnementHelper.EstAbonnementActif(db, abo.Id))
                    {
                        lblStatut.Text = "✔ Abonnement actif pour " + DateTime.Today.Year;
                        lblStatut.ForeColor = Color.ForestGreen;
                    }
                    else
                    {
                        lblStatut.Text = "✖ Désabonné : aucun abonnement ni réabonnement en " + DateTime.Today.Year;
                        lblStatut.ForeColor = Color.Firebrick;
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatut.Text = "";
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboTerrain_SelectedIndexChanged(object sender, EventArgs e)
        {
            ItemTerrain terrain = cboTerrain.SelectedItem as ItemTerrain;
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

        private void btnInscrire_Click(object sender, EventArgs e)
        {
            ItemAbonnement abo = cboAbonnement.SelectedItem as ItemAbonnement;
            ItemTerrain terrain = cboTerrain.SelectedItem as ItemTerrain;

            if (abo == null)
            {
                MessageBox.Show("Veuillez sélectionner un abonné.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboAbonnement.Focus();
                return;
            }
            if (terrain == null)
            {
                MessageBox.Show("Veuillez sélectionner un terrain.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTerrain.Focus();
                return;
            }

            DateTime aujourdhui = DateTime.Today;
            string remarque = txtRemarque.Text.Trim();

            try
            {
                using (LaBaseDataContext db = new LaBaseDataContext())
                {
                    db.Connection.Open();
                    using (var transaction = db.Connection.BeginTransaction())
                    {
                        db.Transaction = transaction;
                        try
                        {
                            if (!AbonnementHelper.EstAbonnementActif(db, abo.Id))
                            {
                                transaction.Rollback();
                                MessageBox.Show(
                                    "Inscription refusée : " + abo.Affichage + " ne s'est pas réabonné en " +
                                    aujourdhui.Year + ".", "Abonné désabonné",
                                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }

                            bool existeDeja = db.PartiesJouees.Any(p =>
                                p.IdAbonnement == abo.Id &&
                                p.NoTerrain == terrain.No &&
                                p.DatePartie == aujourdhui);

                            if (existeDeja)
                            {
                                transaction.Rollback();
                                MessageBox.Show(
                                    "Une partie est déjà inscrite aujourd'hui pour cet abonné sur ce terrain.",
                                    "Partie existante", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            PartiesJouee partie = new PartiesJouee
                            {
                                IdAbonnement = abo.Id,
                                NoTerrain = terrain.No,
                                DatePartie = aujourdhui,
                                Pointage = (int)nudPointage.Value,
                                Remarque = remarque.Length == 0 ? null : remarque
                            };

                            db.PartiesJouees.InsertOnSubmit(partie);
                            db.SubmitChanges();
                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "Partie inscrite avec succès.\n\n" +
                    "Abonné : " + abo.Affichage + "\n" +
                    "Terrain : " + terrain.Nom + "\n" +
                    "Pointage : " + nudPointage.Value + "\n" +
                    "Date : " + aujourdhui.ToShortDateString(),
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtRemarque.Clear();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Conflit d'accès : un autre utilisateur vient d'inscrire la même partie.
                MessageBox.Show(
                    "Un autre utilisateur vient d'inscrire cette partie (même abonné, terrain et date).",
                    "Conflit d'accès", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'inscription :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
