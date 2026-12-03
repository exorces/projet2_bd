using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Cas d'utilisation : Visualisation des rapports (6 onglets).
    /// Chaque rapport est une ListView regroupée (ListViewGroup) selon le critère demandé.
    /// </summary>
    public partial class frmRapports : Form
    {
        private class LigneDepense
        {
            public DateTime Date { get; set; }
            public decimal Montant { get; set; }
            public string TypeService { get; set; }
            public string Employe { get; set; }
            public string IdAbonnement { get; set; }
            public string Abonne { get; set; }
        }

        private class LignePartie
        {
            public DateTime Date { get; set; }
            public int Pointage { get; set; }
            public string Terrain { get; set; }
            public string IdAbonnement { get; set; }
            public string Abonne { get; set; }
        }

        public frmRapports()
        {
            InitializeComponent();
        }

        private void frmRapports_Load(object sender, EventArgs e)
        {
            ChargerRapports();
        }

        private void ChargerRapports()
        {
            List<LigneDepense> depenses;
            List<LignePartie> parties;

            try
            {
                using (LaBaseDataContext db = new LaBaseDataContext())
                {
                    depenses = (from d in db.Depenses
                                join s in db.Services on d.NoService equals s.No
                                join emp in db.Employes on s.NoEmploye equals emp.No
                                join a in db.Abonnements on d.IdAbonnement equals a.Id
                                select new LigneDepense
                                {
                                    Date = d.DateDepense,
                                    Montant = d.Montant,
                                    TypeService = s.TypeService,
                                    Employe = emp.Prenom + " " + emp.Nom,
                                    IdAbonnement = a.Id,
                                    Abonne = a.Prenom + " " + a.Nom
                                }).ToList();

                    parties = (from p in db.PartiesJouees
                               join t in db.Terrains on p.NoTerrain equals t.No
                               join a in db.Abonnements on p.IdAbonnement equals a.Id
                               select new LignePartie
                               {
                                   Date = p.DatePartie,
                                   Pointage = p.Pointage,
                                   Terrain = t.Nom,
                                   IdAbonnement = a.Id,
                                   Abonne = a.Prenom + " " + a.Nom
                               }).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des rapports :\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 1. Dépenses par employé
            var parEmploye = from d in depenses
                             group d by d.Employe into g
                             orderby g.Key
                             select g;
            Remplir(lvDepEmploye, parEmploye.Select(g => new Groupe
            {
                Titre = g.Key + "   —   " + g.Count() + " dépense(s), total " + g.Sum(d => d.Montant).ToString("C2"),
                Lignes = g.OrderBy(d => d.Date).Select(d => new[]
                {
                    d.TypeService, d.Montant.ToString("C2"), d.Date.ToShortDateString(), d.Abonne
                }).ToList()
            }));

            // 2. Dépenses par abonnement
            var parAbonnementDep = from d in depenses
                                   group d by new { d.IdAbonnement, d.Abonne } into g
                                   orderby g.Key.Abonne
                                   select g;
            Remplir(lvDepAbonnement, parAbonnementDep.Select(g => new Groupe
            {
                Titre = g.Key.Abonne + " (" + g.Key.IdAbonnement + ")   —   " + g.Count() +
                        " dépense(s), total " + g.Sum(d => d.Montant).ToString("C2"),
                Lignes = g.OrderBy(d => d.Date).Select(d => new[]
                {
                    d.Montant.ToString("C2"), d.Date.ToShortDateString(), d.TypeService, d.Employe
                }).ToList()
            }));

            // 3. Dépenses par année
            var parAnneeDep = from d in depenses
                              group d by d.Date.Year into g
                              orderby g.Key descending
                              select g;
            Remplir(lvDepAnnee, parAnneeDep.Select(g => new Groupe
            {
                Titre = g.Key + "   —   " + g.Count() + " dépense(s), total " + g.Sum(d => d.Montant).ToString("C2"),
                Lignes = g.OrderBy(d => d.Date).Select(d => new[]
                {
                    d.Abonne, d.Montant.ToString("C2"), d.Date.ToShortDateString(), d.TypeService, d.Employe
                }).ToList()
            }));

            // 4. Parties jouées par terrain
            var parTerrain = from p in parties
                             group p by p.Terrain into g
                             orderby g.Key
                             select g;
            Remplir(lvPartieTerrain, parTerrain.Select(g => new Groupe
            {
                Titre = g.Key + "   —   " + g.Count() + " partie(s), moyenne " + g.Average(p => p.Pointage).ToString("0.0"),
                Lignes = g.OrderBy(p => p.Date).Select(p => new[]
                {
                    p.Date.ToShortDateString(), p.Abonne, p.Pointage.ToString()
                }).ToList()
            }));

            // 5. Parties jouées par abonnement
            var parAbonnementPartie = from p in parties
                                      group p by new { p.IdAbonnement, p.Abonne } into g
                                      orderby g.Key.Abonne
                                      select g;
            Remplir(lvPartieAbonnement, parAbonnementPartie.Select(g => new Groupe
            {
                Titre = g.Key.Abonne + " (" + g.Key.IdAbonnement + ")   —   " + g.Count() +
                        " partie(s), moyenne " + g.Average(p => p.Pointage).ToString("0.0"),
                Lignes = g.OrderBy(p => p.Date).Select(p => new[]
                {
                    p.Date.ToShortDateString(), p.Terrain, p.Pointage.ToString()
                }).ToList()
            }));

            // 6. Parties jouées par année
            var parAnneePartie = from p in parties
                                 group p by p.Date.Year into g
                                 orderby g.Key descending
                                 select g;
            Remplir(lvPartieAnnee, parAnneePartie.Select(g => new Groupe
            {
                Titre = g.Key + "   —   " + g.Count() + " partie(s)",
                Lignes = g.OrderBy(p => p.Date).Select(p => new[]
                {
                    p.Date.ToShortDateString(), p.Abonne, p.Terrain, p.Pointage.ToString()
                }).ToList()
            }));
        }

        private class Groupe
        {
            public string Titre { get; set; }
            public List<string[]> Lignes { get; set; }
        }

        private static void Remplir(ListView lv, IEnumerable<Groupe> groupes)
        {
            lv.BeginUpdate();
            lv.Items.Clear();
            lv.Groups.Clear();

            foreach (Groupe g in groupes)
            {
                ListViewGroup groupe = new ListViewGroup(g.Titre);
                lv.Groups.Add(groupe);
                foreach (string[] ligne in g.Lignes)
                {
                    lv.Items.Add(new ListViewItem(ligne, groupe));
                }
            }

            if (lv.Items.Count == 0)
            {
                ListViewGroup vide = new ListViewGroup("Aucune donnée");
                lv.Groups.Add(vide);
                lv.Items.Add(new ListViewItem("Aucune donnée à afficher.", vide));
            }
            else
            {
                lv.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
                foreach (ColumnHeader c in lv.Columns)
                {
                    if (c.Width < 140) c.Width = 140;
                }
            }

            lv.EndUpdate();
        }
    }
}