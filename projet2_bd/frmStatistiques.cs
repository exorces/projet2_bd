using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Cas d'utilisation : Visualisation des statistiques (6 onglets).
    /// Chaque statistique est un tableau croisé avec sous-totaux (colonne Total)
    /// et totaux (ligne Total).
    /// </summary>
    public partial class frmStatistiques : Form
    {
        private const string TOTAL = "Total";
        private Font policeGras;

        private class Evenement
        {
            public DateTime Date { get; set; }
            public string Cle { get; set; }      // type, terrain ou abonné
            public decimal Valeur { get; set; }  // 1 pour un compte, montant pour une dépense
        }

        public frmStatistiques()
        {
            InitializeComponent();

            foreach (DataGridView dgv in new[] { dgvStat1, dgvStat2, dgvStat3, dgvStat4, dgvStat5, dgvStat6 })
            {
                dgv.DataBindingComplete += dgvStat_DataBindingComplete;
                dgv.CellFormatting += dgvStat_CellFormatting;
            }
        }

        private void frmStatistiques_Load(object sender, EventArgs e)
        {
            Charger();
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Charger();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            MettreAJourInfo();
        }

        private void Charger()
        {
            int anneeCourante = DateTime.Today.Year;

            try
            {
                using (GolfDataContext db = new GolfDataContext())
                {
                    // ---------- Données de base (LINQ to SQL) ----------
                    var types = (from t in db.TypesAbonnements
                                 orderby t.No
                                 select new { t.No, t.Description }).ToList();

                    var terrains = (from t in db.Terrains
                                    orderby t.No
                                    select new { t.No, t.Nom }).ToList();

                    var abonnements = (from a in db.Abonnements
                                       orderby a.Nom, a.Prenom
                                       select new { a.Id, a.Prenom, a.Nom, a.DateAbonnement, a.NoTypeAbonnement }).ToList();

                    var reabonnements = (from r in db.Reabonnements
                                         join a in db.Abonnements on r.IdAbonnement equals a.Id
                                         select new { r.DateRenouvellement, a.NoTypeAbonnement }).ToList();

                    var parties = (from p in db.PartiesJouees
                                   join t in db.Terrains on p.NoTerrain equals t.No
                                   select new { p.DatePartie, t.Nom }).ToList();

                    var depenses = (from d in db.Depenses
                                    select new { d.DateDepense, d.IdAbonnement, d.Montant }).ToList();

                    // ---------- Préparation (LINQ to Objects) ----------
                    Dictionary<int, string> nomType = types.ToDictionary(t => t.No, t => t.Description);
                    List<string> colonnesTypes = types.Select(t => t.Description).ToList();
                    List<string> colonnesTerrains = terrains.Select(t => t.Nom).ToList();

                    Dictionary<string, string> nomAbonne = abonnements.ToDictionary(
                        a => a.Id, a => a.Id + " - " + a.Prenom + " " + a.Nom);
                    List<string> lignesAbonnes = abonnements.Select(a => nomAbonne[a.Id]).ToList();

                    // Abonnements = nouveaux abonnements + réabonnements de l'année
                    List<Evenement> evtAbonnements =
                        abonnements.Select(a => new Evenement { Date = a.DateAbonnement, Cle = nomType[a.NoTypeAbonnement], Valeur = 1 })
                        .Concat(reabonnements.Select(r => new Evenement { Date = r.DateRenouvellement, Cle = nomType[r.NoTypeAbonnement], Valeur = 1 }))
                        .ToList();

                    List<Evenement> evtParties = parties
                        .Select(p => new Evenement { Date = p.DatePartie, Cle = p.Nom, Valeur = 1 })
                        .ToList();

                    List<Evenement> evtDepenses = depenses
                        .Select(d => new Evenement { Date = d.DateDepense, Cle = nomAbonne[d.IdAbonnement], Valeur = d.Montant })
                        .ToList();

                    // ---------- 1. Abonnements par année et par type ----------
                    AfficherPivot(dgvStat1, "Année",
                        Annees(evtAbonnements), colonnesTypes,
                        evtAbonnements, ev => ev.Date.Year.ToString(), ev => ev.Cle, "N0");

                    // ---------- 2. Abonnements par mois (année courante) et par type ----------
                    List<Evenement> aboCetteAnnee = evtAbonnements.Where(ev => ev.Date.Year == anneeCourante).ToList();
                    AfficherPivot(dgvStat2, "Mois " + anneeCourante,
                        Mois(), colonnesTypes,
                        aboCetteAnnee, ev => NomMois(ev.Date.Month), ev => ev.Cle, "N0");

                    // ---------- 3. Parties par année et par terrain ----------
                    AfficherPivot(dgvStat3, "Année",
                        Annees(evtParties), colonnesTerrains,
                        evtParties, ev => ev.Date.Year.ToString(), ev => ev.Cle, "N0");

                    // ---------- 4. Parties par mois (année courante) et par terrain ----------
                    List<Evenement> partiesCetteAnnee = evtParties.Where(ev => ev.Date.Year == anneeCourante).ToList();
                    AfficherPivot(dgvStat4, "Mois " + anneeCourante,
                        Mois(), colonnesTerrains,
                        partiesCetteAnnee, ev => NomMois(ev.Date.Month), ev => ev.Cle, "N0");

                    // ---------- 5. Dépenses par année et par abonnement ----------
                    AfficherPivot(dgvStat5, "Abonnement",
                        lignesAbonnes, Annees(evtDepenses),
                        evtDepenses, ev => ev.Cle, ev => ev.Date.Year.ToString(), "C2");

                    // ---------- 6. Dépenses par mois (année courante) et par abonnement ----------
                    List<Evenement> depCetteAnnee = evtDepenses.Where(ev => ev.Date.Year == anneeCourante).ToList();
                    AfficherPivot(dgvStat6, "Abonnement",
                        lignesAbonnes, Mois(),
                        depCetteAnnee, ev => ev.Cle, ev => NomMois(ev.Date.Month), "C2");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des statistiques :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            MettreAJourInfo();
        }

        private void MettreAJourInfo()
        {
            string[] infos =
            {
                "Nombre d'abonnements (nouveaux + réabonnements) par année et par type d'abonnement.",
                "Nombre d'abonnements (nouveaux + réabonnements) par mois de " + DateTime.Today.Year + " et par type.",
                "Nombre de parties jouées par année et par terrain.",
                "Nombre de parties jouées par mois de " + DateTime.Today.Year + " et par terrain.",
                "Montant des dépenses par abonnement et par année.",
                "Montant des dépenses par abonnement et par mois de " + DateTime.Today.Year + "."
            };
            int i = tabControl1.SelectedIndex;
            lblInfo.Text = (i >= 0 && i < infos.Length) ? infos[i] : "";
        }

        // ---------- Utilitaires ----------

        private static List<string> Annees(IEnumerable<Evenement> evenements)
        {
            return evenements.Select(ev => ev.Date.Year)
                             .Distinct()
                             .OrderBy(a => a)
                             .Select(a => a.ToString())
                             .ToList();
        }

        private static List<string> Mois()
        {
            return Enumerable.Range(1, 12).Select(NomMois).ToList();
        }

        private static string NomMois(int mois)
        {
            string nom = CultureInfo.GetCultureInfo("fr-CA").DateTimeFormat.GetMonthName(mois);
            return char.ToUpper(nom[0]) + nom.Substring(1);
        }

        /// <summary>
        /// Construit un tableau croisé : lignes x colonnes, somme des valeurs,
        /// avec une colonne Total (sous-totaux) et une ligne Total (totaux).
        /// </summary>
        private static void AfficherPivot(DataGridView dgv, string titreLignes,
            IList<string> lignes, IList<string> colonnes,
            IList<Evenement> donnees, Func<Evenement, string> cleLigne, Func<Evenement, string> cleColonne,
            string format)
        {
            DataTable table = new DataTable();
            table.Columns.Add(titreLignes, typeof(string));
            foreach (string c in colonnes)
                table.Columns.Add(c, typeof(decimal));
            table.Columns.Add(TOTAL, typeof(decimal));

            // Sous-totaux par ligne
            foreach (string l in lignes)
            {
                List<Evenement> deLaLigne = donnees.Where(ev => cleLigne(ev) == l).ToList();
                DataRow row = table.NewRow();
                row[0] = l;
                foreach (string c in colonnes)
                    row[c] = deLaLigne.Where(ev => cleColonne(ev) == c).Sum(ev => ev.Valeur);
                row[TOTAL] = deLaLigne.Sum(ev => ev.Valeur);
                table.Rows.Add(row);
            }

            // Totaux par colonne + total général
            DataRow total = table.NewRow();
            total[0] = TOTAL;
            foreach (string c in colonnes)
                total[c] = donnees.Where(ev => colonnes.Contains(cleColonne(ev)) && lignes.Contains(cleLigne(ev))
                                               && cleColonne(ev) == c).Sum(ev => ev.Valeur);
            total[TOTAL] = donnees.Where(ev => colonnes.Contains(cleColonne(ev)) && lignes.Contains(cleLigne(ev)))
                                  .Sum(ev => ev.Valeur);
            table.Rows.Add(total);

            dgv.Tag = format;
            dgv.DataSource = null;
            dgv.Columns.Clear();
            dgv.DataSource = table;
        }

        // Le style est appliqué ici : une grille dans un onglet caché
        // ne crée ses colonnes/lignes que lorsqu'elle est affichée.
        private void dgvStat_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            if (dgv.Columns.Count == 0) return;

            string format = dgv.Tag as string ?? "N0";
            Font gras = new Font(dgv.Font, FontStyle.Bold);

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (col.Index > 0)
                {
                    col.DefaultCellStyle.Format = format;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            dgv.Columns[0].DefaultCellStyle.Font = gras;
            if (dgv.Columns.Contains(TOTAL))
            {
                dgv.Columns[TOTAL].DefaultCellStyle.Font = gras;
                dgv.Columns[TOTAL].DefaultCellStyle.BackColor = Color.FromArgb(235, 241, 250);
            }

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ClearSelection();
        }

        // Ligne Total (dernière ligne) en gras et surlignée.
        private void dgvStat_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            if (e.RowIndex == dgv.Rows.Count - 1 && e.RowIndex >= 0)
            {
                if (policeGras == null) policeGras = new Font(dgv.Font, FontStyle.Bold);
                e.CellStyle.Font = policeGras;
                e.CellStyle.BackColor = Color.FromArgb(220, 230, 245);
            }
        }
    }
}
