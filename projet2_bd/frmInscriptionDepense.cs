using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp1.BDB56P2BKGDataSetTableAdapters;

namespace WindowsFormsApp1
{
    public partial class frmInscriptionDepense : Form
    {
        private readonly BDB56P2BKGDataSet ds = new BDB56P2BKGDataSet();
        private readonly AbonnementsTableAdapter abonnementsAdapter = new AbonnementsTableAdapter();
        private readonly ReabonnementsTableAdapter reabonnementsAdapter = new ReabonnementsTableAdapter();
        private readonly ServicesTableAdapter servicesAdapter = new ServicesTableAdapter();
        private readonly DepensesTableAdapter depensesAdapter = new DepensesTableAdapter();
        private readonly PrixDepensesAbonnementsTableAdapter prixAdapter = new PrixDepensesAbonnementsTableAdapter();
        private readonly EmployesTableAdapter employesAdapter = new EmployesTableAdapter();

        private readonly Employe employeConnecte;

        private sealed class AbonnementItem
        {
            public string Id { get; set; }
            public int NoTypeAbonnement { get; set; }
            public string Affichage { get; set; }
        }

        public frmInscriptionDepense()
        {
            InitializeComponent();
        }

        public frmInscriptionDepense(Employe employe) : this()
        {
            employeConnecte = employe;
        }

        private void frmInscriptionDepense_Load(object sender, EventArgs e)
        {
            Text = "OmniGolf — Inscription d'une dépense";

            try
            {
                ds.Clear();
                abonnementsAdapter.Fill(ds.Abonnements);
                reabonnementsAdapter.Fill(ds.Reabonnements);
                servicesAdapter.Fill(ds.Services);
                depensesAdapter.Fill(ds.Depenses);
                prixAdapter.Fill(ds.PrixDepensesAbonnements);
                employesAdapter.Fill(ds.Employes);

                ConfigurerTypeServiceParRole();
                ChargerAbonnements();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurerTypeServiceParRole()
        {
            int role = employeConnecte?.NoTypeEmploye ?? 0;
            string serviceAuto = ObtenirServiceAutomatique(role);

            if (!string.IsNullOrEmpty(serviceAuto))
            {
                txtTypeService.Text = serviceAuto;
                txtTypeService.ReadOnly = true;
            }
            else
            {
                txtTypeService.Text = string.Empty;
                txtTypeService.ReadOnly = false;
            }
        }

        private static string ObtenirServiceAutomatique(int role)
        {
            switch (role)
            {
                case 5: return "Magasin Pro Shop";
                case 6: return "Restaurant";
                case 7: return "Leçon de golf";
                default: return null;
            }
        }

        private void ChargerAbonnements()
        {
            var items = ds.Abonnements
                .OrderBy(a => a.Nom)
                .ThenBy(a => a.Prenom)
                .Select(a => new AbonnementItem
                {
                    Id = a.Id,
                    NoTypeAbonnement = a.NoTypeAbonnement,
                    Affichage = $"{a.Id} — {a.Prenom} {a.Nom}"
                })
                .ToList();

            cboAbonnement.DataSource = items;
            cboAbonnement.DisplayMember = "Affichage";
            cboAbonnement.ValueMember = "Id";
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (employeConnecte == null)
            {
                MessageBox.Show("Aucun employé connecté.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cboAbonnement.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un abonnement.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string typeService = txtTypeService.Text.Trim();
            if (string.IsNullOrWhiteSpace(typeService))
            {
                MessageBox.Show("Veuillez saisir le type de service.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTypeService.Focus();
                return;
            }

            string montantTexte = txtMontant.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(montantTexte, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal montant) ||
                montant <= 0m || montant > 1000.00m)
            {
                MessageBox.Show("Le montant doit être supérieur à 0,00 $ et au maximum de 1 000,00 $.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontant.Focus();
                return;
            }

            var abo = (AbonnementItem)cboAbonnement.SelectedItem;
            int anneeCourante = DateTime.Today.Year;

            bool estRenouvele = ds.Reabonnements.Any(r =>
                r.IdAbonnement == abo.Id &&
                r.DateRenouvellement.Year == anneeCourante);

            if (!estRenouvele)
            {
                MessageBox.Show($"Impossible d'inscrire une dépense : l'abonnement {abo.Id} n'a pas été renouvelé pour {anneeCourante}.",
                    "Abonnement inactif", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlTransaction transaction = null;

            try
            {
                var conn = depensesAdapter.Connection;
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                transaction = conn.BeginTransaction();

                servicesAdapter.Transaction = transaction;
                depensesAdapter.Transaction = transaction;

                // 1. Vérifier ou créer le service pour cet employé
                var serviceRow = ds.Services.FirstOrDefault(s =>
                    s.RowState != DataRowState.Deleted &&
                    s.NoEmploye == employeConnecte.No &&
                    s.TypeService.Trim().Equals(typeService, StringComparison.OrdinalIgnoreCase));

                if (serviceRow == null)
                {
                    int prochainServiceNo = ds.Services.Count > 0
                        ? ds.Services.Max(s => s.No) + 1
                        : 1;

                    serviceRow = ds.Services.NewServicesRow();
                    serviceRow.No = prochainServiceNo;
                    serviceRow.TypeService = typeService;
                    serviceRow.NoEmploye = employeConnecte.No;
                    serviceRow.SetRemarqueNull();

                    ds.Services.AddServicesRow(serviceRow);
                    servicesAdapter.Update(ds.Services);
                }

                // 2. Calculer le prochain numéro de dépense et insérer
                int prochainDepenseNo = ds.Depenses.Count > 0
                    ? ds.Depenses.Max(d => d.No) + 1
                    : 1;

                var depRow = ds.Depenses.NewDepensesRow();
                depRow.No = prochainDepenseNo;
                depRow.IdAbonnement = abo.Id;
                depRow.DateDepense = DateTime.Today;
                depRow.Montant = montant;
                depRow.NoService = serviceRow.No;

                if (string.IsNullOrWhiteSpace(txtRemarque.Text))
                    depRow.SetRemarqueNull();
                else
                    depRow.Remarque = txtRemarque.Text.Trim();

                ds.Depenses.AddDepensesRow(depRow);
                depensesAdapter.Update(ds.Depenses);

                transaction.Commit();

                // 3. Résumé demandé à la fin de l'inscription
                decimal depensesEffectuees = ds.Depenses
                    .Where(d => d.RowState != DataRowState.Deleted &&
                                d.IdAbonnement == abo.Id &&
                                d.DateDepense.Year == anneeCourante)
                    .Sum(d => d.Montant);

                var prixRow = ds.PrixDepensesAbonnements.FirstOrDefault(p =>
                    p.NoTypeAbonnement == abo.NoTypeAbonnement &&
                    p.Annee == anneeCourante);

                decimal obligatoire = prixRow != null ? prixRow.DepensesObligatoires : 0m;
                decimal restant = Math.Max(0m, obligatoire - depensesEffectuees);

                var empRow = ds.Employes.FindByNo(employeConnecte.No);
                string nomEmploye = empRow != null ? $"{empRow.Prenom} {empRow.Nom}" : $"#{employeConnecte.No}";

                MessageBox.Show(
                    $"Abonné : {abo.Affichage}\n" +
                    $"Date : {DateTime.Today:yyyy-MM-dd}\n" +
                    $"Montant : {montant:C2}\n" +
                    $"Service : {typeService}\n" +
                    $"Employé : {nomEmploye}\n" +
                    $"Total dépensé ({anneeCourante}) : {depensesEffectuees:C2}\n" +
                    $"Restant pour dépenses obligatoires : {restant:C2}",
                    "Dépense enregistrée",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DBConcurrencyException)
            {
                transaction?.Rollback();
                MessageBox.Show("Conflit d'accès détecté lors de l'enregistrement.",
                    "Conflit", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                servicesAdapter.Transaction = null;
                depensesAdapter.Transaction = null;
                if (depensesAdapter.Connection.State == ConnectionState.Open)
                    depensesAdapter.Connection.Close();
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}