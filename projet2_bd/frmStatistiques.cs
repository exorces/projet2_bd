using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Cas d'utilisation : Visualisation des statistiques (6 onglets).
    /// Chaque statistique est regroupée par période (année ou mois), puis par catégorie,
    /// avec un sous-total par période et un total général.
    /// </summary>
    public partial class frmStatistiques : Form
    {
        private static readonly string[] NOMS_MOIS =
        {
            "Janvier", "Février", "Mars", "Avril", "Mai", "Juin",
            "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre"
        };

        private LaBaseDataContext dataContext = new LaBaseDataContext();

        public frmStatistiques()
        {
            InitializeComponent();
        }

        private void frmStatistiques_Load(object sender, EventArgs e)
        {
            Charger();
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            dataContext = new LaBaseDataContext();
            Charger();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            MettreAJourInfo();
        }

        private void Charger()
        {
            try
            {
                // ---------- Données de base (LINQ to SQL) ----------

                // nouveaux abonnements + réabonnements, avec le type d'abonnement
                var nouveauxAbonnements = from unAbonnement in dataContext.Abonnements
                                          join unType in dataContext.TypesAbonnements
                                          on unAbonnement.NoTypeAbonnement equals unType.No
                                          select new EvenementStat
                                          {
                                              Date = unAbonnement.DateAbonnement,
                                              Categorie = unType.Description,
                                              Valeur = 1
                                          };

                var reabonnements = from unReabonnement in dataContext.Reabonnements
                                    join unAbonnement in dataContext.Abonnements
                                    on unReabonnement.IdAbonnement equals unAbonnement.Id
                                    join unType in dataContext.TypesAbonnements
                                    on unAbonnement.NoTypeAbonnement equals unType.No
                                    select new EvenementStat
                                    {
                                        Date = unReabonnement.DateRenouvellement,
                                        Categorie = unType.Description,
                                        Valeur = 1
                                    };

                List<EvenementStat> abonnements = nouveauxAbonnements.ToList()
                                                  .Concat(reabonnements.ToList())
                                                  .ToList();

                // parties jouées, avec le nom du terrain
                List<EvenementStat> parties = (from unePartie in dataContext.PartiesJouees
                                               join unTerrain in dataContext.Terrains
                                               on unePartie.NoTerrain equals unTerrain.No
                                               select new EvenementStat
                                               {
                                                   Date = unePartie.DatePartie,
                                                   Categorie = unTerrain.Nom,
                                                   Valeur = 1
                                               }).ToList();

                // dépenses, avec le nom de l'abonné principal
                List<EvenementStat> depenses = (from uneDepense in dataContext.Depenses
                                                join unAbonnement in dataContext.Abonnements
                                                on uneDepense.IdAbonnement equals unAbonnement.Id
                                                select new EvenementStat
                                                {
                                                    Date = uneDepense.DateDepense,
                                                    Categorie = unAbonnement.Prenom + " " + unAbonnement.Nom +
                                                                " (" + unAbonnement.Id + ")",
                                                    Valeur = uneDepense.Montant
                                                }).ToList();

                // ---------- Les 6 statistiques (LINQ to Objects) ----------
                Afficher(dgvStat1, Regrouper(abonnements, false), "Année", "Type d'abonnement", "Nombre", false);
                Afficher(dgvStat2, Regrouper(abonnements, true), "Mois", "Type d'abonnement", "Nombre", false);
                Afficher(dgvStat3, Regrouper(parties, false), "Année", "Terrain", "Nombre de parties", false);
                Afficher(dgvStat4, Regrouper(parties, true), "Mois", "Terrain", "Nombre de parties", false);
                Afficher(dgvStat5, Regrouper(depenses, false), "Année", "Abonnement", "Montant", true);
                Afficher(dgvStat6, Regrouper(depenses, true), "Mois", "Abonnement", "Montant", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Impossible de charger les statistiques");
            }

            MettreAJourInfo();
        }

        /// <summary>
        /// Regroupe par année (ou par mois de l'année courante), puis par catégorie.
        /// </summary>
        private List<GroupeStat> Regrouper(List<EvenementStat> evenements, bool parMois)
        {
            int anneeCourante = DateTime.Today.Year;

            var aRegrouper = from unEvenement in evenements
                             where !parMois || unEvenement.Date.Year == anneeCourante
                             select unEvenement;

            var groupes = from unEvenement in aRegrouper
                          group unEvenement by (parMois ? unEvenement.Date.Month : unEvenement.Date.Year) into gPeriode
                          orderby gPeriode.Key
                          select new GroupeStat
                          {
                              Periode = parMois ? NOMS_MOIS[gPeriode.Key - 1] + " " + anneeCourante
                                                : gPeriode.Key.ToString(),
                              Details = (from unEvenement in gPeriode
                                         group unEvenement by unEvenement.Categorie into gCategorie
                                         orderby gCategorie.Key
                                         select new LigneStat
                                         {
                                             Categorie = gCategorie.Key,
                                             Valeur = gCategorie.Sum(x => x.Valeur)
                                         }).ToList(),
                              SousTotal = gPeriode.Sum(x => x.Valeur)
                          };

            return groupes.ToList();
        }

        /// <summary>
        /// Affiche les groupes dans la grille : une ligne par catégorie,
        /// un sous-total par période et un total à la fin.
        /// </summary>
        private void Afficher(DataGridView dgv, List<GroupeStat> groupes,
            string titrePeriode, string titreCategorie, string titreValeur, bool estMontant)
        {
            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.Columns.Add("colPeriode", titrePeriode);
            dgv.Columns.Add("colCategorie", titreCategorie);
            dgv.Columns.Add("colValeur", titreValeur);
            dgv.Columns["colValeur"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            foreach (DataGridViewColumn col in dgv.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

            Font gras = new Font(dgv.Font, FontStyle.Bold);

            if (groupes.Count == 0)
            {
                dgv.Rows.Add("Aucune donnée", "", "");
                return;
            }

            foreach (GroupeStat unGroupe in groupes)
            {
                foreach (LigneStat uneLigne in unGroupe.Details)
                {
                    dgv.Rows.Add(unGroupe.Periode, uneLigne.Categorie, Formater(uneLigne.Valeur, estMontant));
                }

                // sous-total de la période
                int i = dgv.Rows.Add("", "Sous-total " + unGroupe.Periode, Formater(unGroupe.SousTotal, estMontant));
                dgv.Rows[i].DefaultCellStyle.Font = gras;
                dgv.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(235, 241, 250);
            }

            // total général
            decimal total = (from unGroupe in groupes select unGroupe.SousTotal).Sum();
            int iTotal = dgv.Rows.Add("Total", "", Formater(total, estMontant));
            dgv.Rows[iTotal].DefaultCellStyle.Font = gras;
            dgv.Rows[iTotal].DefaultCellStyle.BackColor = Color.FromArgb(220, 230, 245);

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ClearSelection();
        }

        private static string Formater(decimal valeur, bool estMontant)
        {
            return estMontant ? valeur.ToString("C2") : valeur.ToString("0");
        }

        private void MettreAJourInfo()
        {
            string[] infos =
            {
                "Nombre d'abonnements (nouveaux + réabonnements) par année et par type d'abonnement.",
                "Nombre d'abonnements (nouveaux + réabonnements) par mois de " + DateTime.Today.Year + " et par type.",
                "Nombre de parties jouées par année et par terrain.",
                "Nombre de parties jouées par mois de " + DateTime.Today.Year + " et par terrain.",
                "Montant des dépenses par année et par abonnement.",
                "Montant des dépenses par mois de " + DateTime.Today.Year + " et par abonnement."
            };
            int i = tabControl1.SelectedIndex;
            lblInfo.Text = (i >= 0 && i < infos.Length) ? infos[i] : "";
        }
    }

    // ---------- Classes pour les statistiques ----------

    public class EvenementStat
    {
        public DateTime Date { get; set; }
        public string Categorie { get; set; }
        public decimal Valeur { get; set; }
    }

    public class LigneStat
    {
        public string Categorie { get; set; }
        public decimal Valeur { get; set; }
    }

    public class GroupeStat
    {
        public string Periode { get; set; }
        public List<LigneStat> Details { get; set; }
        public decimal SousTotal { get; set; }
    }
}
