using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Transactions;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Cas d'utilisation : Modification des prix et des dépenses obligatoires.
    /// Une seule modification par année; tous les types sont insérés (modifiés ou non).
    /// </summary>
    public partial class frmPrix : Form
    {
        private const decimal MONTANT_MAX = 99999.99m;

        private LaBaseDataContext dataContext = new LaBaseDataContext();
        private List<LignePrix> lignes = new List<LignePrix>();

        public frmPrix()
        {
            InitializeComponent();
            ConfigurerGrille();
        }

        private void ConfigurerGrille()
        {
            dgvPrix.AutoGenerateColumns = false;
            dgvPrix.Columns.Clear();

            dgvPrix.Columns.Add(CreerColonne("NoTypeAbonnement", "No", 50, true));
            dgvPrix.Columns.Add(CreerColonne("Description", "Type d'abonnement", 250, true));
            dgvPrix.Columns.Add(CreerColonne("AnneeEnVigueur", "En vigueur depuis", 110, true));
            dgvPrix.Columns.Add(CreerColonne("Prix", "Prix annuel ($)", 110, false));
            dgvPrix.Columns.Add(CreerColonne("DepensesObligatoires", "Dépenses obligatoires ($)", 160, false));
            dgvPrix.Columns.Add(CreerColonne("Remarque", "Remarque", 200, false));

            dgvPrix.Columns["Prix"].DefaultCellStyle.Format = "0.00";
            dgvPrix.Columns["DepensesObligatoires"].DefaultCellStyle.Format = "0.00";
            dgvPrix.Columns["Prix"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvPrix.Columns["DepensesObligatoires"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            ((DataGridViewTextBoxColumn)dgvPrix.Columns["Remarque"]).MaxInputLength = 255;
            dgvPrix.Columns["Remarque"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private static DataGridViewTextBoxColumn CreerColonne(string propriete, string entete, int largeur, bool lectureSeule)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = propriete;
            col.DataPropertyName = propriete;
            col.HeaderText = entete;
            col.Width = largeur;
            col.ReadOnly = lectureSeule;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            if (lectureSeule) col.DefaultCellStyle.BackColor = System.Drawing.SystemColors.Control;
            return col;
        }

        private void frmPrix_Load(object sender, EventArgs e)
        {
            Charger();
        }

        private void Charger()
        {
            int annee = DateTime.Today.Year;
            bool modifiable = false;

            try
            {
                var types = from unType in dataContext.TypesAbonnements
                            orderby unType.No
                            select unType;

                lignes = new List<LignePrix>();
                foreach (var unType in types.ToList())
                {
                    // prix en vigueur = la ligne la plus récente
                    PrixDepensesAbonnement courant = PrixHelper.GetPrixCourant(dataContext, unType.No, annee);

                    lignes.Add(new LignePrix
                    {
                        NoTypeAbonnement = unType.No,
                        Description = unType.Description,
                        AnneeEnVigueur = courant != null ? courant.Annee : annee,
                        Prix = courant != null ? courant.Prix : 0m,
                        DepensesObligatoires = courant != null ? courant.DepensesObligatoires : 0m,
                        Remarque = courant != null ? courant.Remarque : null
                    });
                }

                modifiable = PrixHelper.PrixModifiablesCetteAnnee(dataContext);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Impossible de charger les prix");
            }

            dgvPrix.DataSource = null;
            dgvPrix.DataSource = lignes;
            dgvPrix.ReadOnly = !modifiable;
            btnEnregistrer.Enabled = modifiable;
            btnAnnuler.Enabled = modifiable;

            if (modifiable)
            {
                lblInfo.Text = "Modifiez les prix et dépenses obligatoires directement dans la grille, puis enregistrez. " +
                               "Les nouveaux montants s'appliqueront pour " + annee + ".\n" +
                               "Attention : une seule modification est permise par année.";
                lblInfo.ForeColor = System.Drawing.SystemColors.ControlText;
            }
            else
            {
                lblInfo.Text = "Les prix ont déjà été fixés pour " + annee + ". " +
                               "La prochaine modification sera possible en " + (annee + 1) + ".";
                lblInfo.ForeColor = System.Drawing.Color.Firebrick;
            }
        }

        // ---------- Validation directement dans la grille ----------

        private void dgvPrix_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            string colonne = dgvPrix.Columns[e.ColumnIndex].Name;
            if (colonne != "Prix" && colonne != "DepensesObligatoires") return;
            if (dgvPrix.ReadOnly || !dgvPrix.IsCurrentCellInEditMode) return;

            decimal montant;
            if (!decimal.TryParse(e.FormattedValue.ToString(), out montant))
            {
                dgvPrix.Rows[e.RowIndex].ErrorText = "Le montant doit être un nombre (ex. : 1300,00)";
                e.Cancel = true;
            }
            else if (montant < 0 || montant > MONTANT_MAX)
            {
                dgvPrix.Rows[e.RowIndex].ErrorText = "Le montant doit être entre 0,00 et " + MONTANT_MAX;
                e.Cancel = true;
            }
            else dgvPrix.Rows[e.RowIndex].ErrorText = "";
        }

        private void dgvPrix_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            dgvPrix.Rows[e.RowIndex].ErrorText = "Valeur invalide";
            e.ThrowException = false;
            e.Cancel = true;
        }

        // ---------- Enregistrement (une transaction) ----------

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!dgvPrix.EndEdit()) return;
            int annee = DateTime.Today.Year;

            DialogResult reponse = MessageBox.Show(
                "Enregistrer ces prix et dépenses obligatoires pour " + annee + " ?\n\n" +
                "Vous ne pourrez plus les modifier avant " + (annee + 1) + ".",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (reponse != DialogResult.Yes) return;

            // conflit d'accès : un autre utilisateur a pu enregistrer depuis l'ouverture du formulaire
            if (!PrixHelper.PrixModifiablesCetteAnnee(dataContext))
            {
                MessageBox.Show("Un autre utilisateur a déjà enregistré les prix pour " + annee + ".\n" +
                    "Les données vont être rechargées.", "Conflit d'accès");
                Charger();
                return;
            }

            // insère une ligne pour chaque type, modifié ou non
            foreach (LignePrix uneLigne in lignes)
            {
                string remarque = uneLigne.Remarque == null ? "" : uneLigne.Remarque.Trim();

                dataContext.PrixDepensesAbonnements.InsertOnSubmit(new PrixDepensesAbonnement
                {
                    NoTypeAbonnement = uneLigne.NoTypeAbonnement,
                    Annee = annee,
                    Prix = uneLigne.Prix,
                    DepensesObligatoires = uneLigne.DepensesObligatoires,
                    Remarque = remarque == "" ? null : remarque
                });
            }

            using (var porteeTransaction = new TransactionScope())
            {
                try
                {
                    dataContext.SubmitChanges();
                    porteeTransaction.Complete();

                    MessageBox.Show("Les prix et dépenses obligatoires de " + annee + " ont été enregistrés.",
                        "Modification des prix");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                        MessageBox.Show("Un autre utilisateur a enregistré les prix pour " + annee + " en même temps.\n" +
                            "Aucune modification n'a été faite.", "Conflit d'accès");
                    else
                        MessageBox.Show(ex.Message, "Impossible de modifier la base de données");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Impossible de modifier la base de données");
                }
            }

            // vide les insertions en attente et recharge
            dataContext = new LaBaseDataContext();
            Charger();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            dgvPrix.CancelEdit();
            Charger();
        }

        // ---------- Menu Tests (pour tester sans passer par SSMS) ----------

        /// <summary>Supprime les prix de l'année courante pour pouvoir tester la modification.</summary>
        private void mnuDebloquer_Click(object sender, EventArgs e)
        {
            int annee = DateTime.Today.Year;

            DialogResult reponse = MessageBox.Show(
                "Supprimer les prix de " + annee + " pour débloquer la modification ?",
                "Tests", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (reponse != DialogResult.Yes) return;

            dataContext = new LaBaseDataContext();
            var prixDeCetteAnnee = from unPrix in dataContext.PrixDepensesAbonnements
                                   where unPrix.Annee == annee
                                   select unPrix;

            dataContext.PrixDepensesAbonnements.DeleteAllOnSubmit(prixDeCetteAnnee);

            using (var porteeTransaction = new TransactionScope())
            {
                try
                {
                    dataContext.SubmitChanges();
                    porteeTransaction.Complete();
                    MessageBox.Show("Les prix de " + annee + " ont été supprimés. La modification est débloquée.", "Tests");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Impossible de modifier la base de données");
                }
            }

            dataContext = new LaBaseDataContext();
            Charger();
        }

        /// <summary>Remet les prix d'origine de l'énoncé pour l'année courante.</summary>
        private void mnuRestaurer_Click(object sender, EventArgs e)
        {
            int annee = DateTime.Today.Year;

            DialogResult reponse = MessageBox.Show(
                "Remplacer les prix de " + annee + " par les prix d'origine ?",
                "Tests", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (reponse != DialogResult.Yes) return;

            // prix d'origine (énoncé) : type, prix, dépenses obligatoires
            decimal[,] prixOrigine =
            {
                { 1,  900.00m, 450.00m },
                { 2,  550.00m, 450.00m },
                { 3, 1300.00m, 750.00m },
                { 4, 1800.00m, 750.00m },
                { 5, 2000.00m, 750.00m },
                { 6, 2200.00m, 750.00m }
            };

            dataContext = new LaBaseDataContext();

            // supprime ce qui existe déjà pour l'année
            var prixDeCetteAnnee = from unPrix in dataContext.PrixDepensesAbonnements
                                   where unPrix.Annee == annee
                                   select unPrix;
            dataContext.PrixDepensesAbonnements.DeleteAllOnSubmit(prixDeCetteAnnee);

            // réinsère les 6 types
            for (int i = 0; i < prixOrigine.GetLength(0); i++)
            {
                dataContext.PrixDepensesAbonnements.InsertOnSubmit(new PrixDepensesAbonnement
                {
                    NoTypeAbonnement = (int)prixOrigine[i, 0],
                    Annee = annee,
                    Prix = prixOrigine[i, 1],
                    DepensesObligatoires = prixOrigine[i, 2],
                    Remarque = null
                });
            }

            using (var porteeTransaction = new TransactionScope())
            {
                try
                {
                    dataContext.SubmitChanges();
                    porteeTransaction.Complete();
                    MessageBox.Show("Les prix d'origine de " + annee + " ont été restaurés.", "Tests");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Impossible de modifier la base de données");
                }
            }

            dataContext = new LaBaseDataContext();
            Charger();
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

    public class LignePrix
    {
        public int NoTypeAbonnement { get; set; }
        public string Description { get; set; }
        public int AnneeEnVigueur { get; set; }
        public decimal Prix { get; set; }
        public decimal DepensesObligatoires { get; set; }
        public string Remarque { get; set; }
    }
}
