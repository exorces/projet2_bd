using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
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

        public class LignePrix
        {
            public int NoTypeAbonnement { get; set; }
            public string Description { get; set; }
            public int AnneeEnVigueur { get; set; }
            public decimal Prix { get; set; }
            public decimal DepensesObligatoires { get; set; }
            public string Remarque { get; set; }
        }

        private BindingList<LignePrix> lignes = new BindingList<LignePrix>();
        private bool modifiable;

        public frmPrix()
        {
            InitializeComponent();
            ConfigurerGrille();
        }

        private void ConfigurerGrille()
        {
            dgvPrix.AutoGenerateColumns = false;
            dgvPrix.Columns.Clear();

            dgvPrix.Columns.Add(CreerColonne("NoTypeAbonnement", "No", 50, true, null));
            dgvPrix.Columns.Add(CreerColonne("Description", "Type d'abonnement", 250, true, null));
            dgvPrix.Columns.Add(CreerColonne("AnneeEnVigueur", "En vigueur depuis", 110, true, null));
            dgvPrix.Columns.Add(CreerColonne("Prix", "Prix annuel", 110, false, "C2"));
            dgvPrix.Columns.Add(CreerColonne("DepensesObligatoires", "Dépenses obligatoires", 140, false, "C2"));

            DataGridViewTextBoxColumn colRemarque = CreerColonne("Remarque", "Remarque", 200, false, null);
            colRemarque.MaxInputLength = 255;
            colRemarque.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvPrix.Columns.Add(colRemarque);

            dgvPrix.Columns["Prix"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvPrix.Columns["DepensesObligatoires"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private static DataGridViewTextBoxColumn CreerColonne(string propriete, string entete, int largeur,
            bool lectureSeule, string format)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = propriete;
            col.DataPropertyName = propriete;
            col.HeaderText = entete;
            col.Width = largeur;
            col.ReadOnly = lectureSeule;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            if (format != null) col.DefaultCellStyle.Format = format;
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
            lignes = new BindingList<LignePrix>();

            try
            {
                using (GolfDataContext db = new GolfDataContext())
                {
                    var types = (from t in db.TypesAbonnements
                                 orderby t.No
                                 select new { t.No, t.Description }).ToList();

                    foreach (var t in types)
                    {
                        PrixDepensesAbonnement courant = PrixHelper.GetPrixCourant(db, t.No, annee);
                        lignes.Add(new LignePrix
                        {
                            NoTypeAbonnement = t.No,
                            Description = t.Description,
                            AnneeEnVigueur = courant != null ? courant.Annee : annee,
                            Prix = courant != null ? courant.Prix : 0m,
                            DepensesObligatoires = courant != null ? courant.DepensesObligatoires : 0m,
                            Remarque = courant != null ? courant.Remarque : null
                        });
                    }

                    modifiable = PrixHelper.PrixModifiablesCetteAnnee(db);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des prix :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                modifiable = false;
            }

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
            if (!EssayerLireMontant(Convert.ToString(e.FormattedValue), out montant))
            {
                dgvPrix.Rows[e.RowIndex].ErrorText = "Montant invalide.";
                MessageBox.Show("Veuillez entrer un montant valide (ex. : 1300,00).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
                return;
            }
            if (montant < 0 || montant > MONTANT_MAX)
            {
                dgvPrix.Rows[e.RowIndex].ErrorText = "Montant hors limites.";
                MessageBox.Show("Le montant doit être entre 0,00 $ et " + MONTANT_MAX.ToString("C2") + ".",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
                return;
            }
            dgvPrix.Rows[e.RowIndex].ErrorText = "";
        }

        private void dgvPrix_CellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            string colonne = dgvPrix.Columns[e.ColumnIndex].Name;
            if (colonne != "Prix" && colonne != "DepensesObligatoires") return;

            decimal montant;
            if (EssayerLireMontant(Convert.ToString(e.Value), out montant))
            {
                e.Value = montant;
                e.ParsingApplied = true;
            }
        }

        private void dgvPrix_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
        }

        /// <summary>Accepte "1300", "1 300,00", "1300.00", "1 300,00 $".</summary>
        private static bool EssayerLireMontant(string texte, out decimal montant)
        {
            montant = 0;
            if (string.IsNullOrWhiteSpace(texte)) return false;

            string nettoye = texte.Replace("$", "").Replace(" ", "").Replace(" ", "").Trim();
            return decimal.TryParse(nettoye, NumberStyles.Number, CultureInfo.CurrentCulture, out montant)
                || decimal.TryParse(nettoye, NumberStyles.Number, CultureInfo.InvariantCulture, out montant);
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

            try
            {
                using (GolfDataContext db = new GolfDataContext())
                {
                    db.Connection.Open();
                    using (var transaction = db.Connection.BeginTransaction())
                    {
                        db.Transaction = transaction;
                        try
                        {
                            // Conflit d'accès : quelqu'un a pu enregistrer depuis l'ouverture du formulaire.
                            if (!PrixHelper.PrixModifiablesCetteAnnee(db))
                            {
                                transaction.Rollback();
                                MessageBox.Show(
                                    "Un autre utilisateur a déjà enregistré les prix pour " + annee + ".\n" +
                                    "Les données vont être rechargées.",
                                    "Conflit d'accès", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                Charger();
                                return;
                            }

                            foreach (LignePrix l in lignes)
                            {
                                string remarque = l.Remarque == null ? null : l.Remarque.Trim();
                                db.PrixDepensesAbonnements.InsertOnSubmit(new PrixDepensesAbonnement
                                {
                                    NoTypeAbonnement = l.NoTypeAbonnement,
                                    Annee = annee,
                                    Prix = l.Prix,
                                    DepensesObligatoires = l.DepensesObligatoires,
                                    Remarque = string.IsNullOrEmpty(remarque) ? null : remarque
                                });
                            }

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

                MessageBox.Show("Les prix et dépenses obligatoires de " + annee + " ont été enregistrés.",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Charger();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show(
                    "Un autre utilisateur a enregistré les prix pour " + annee + " en même temps.\n" +
                    "Aucune modification n'a été faite. Les données vont être rechargées.",
                    "Conflit d'accès", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Charger();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            dgvPrix.CancelEdit();
            Charger();
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
