using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp1.BDB56P2BKGDataSetTableAdapters;

namespace WindowsFormsApp1
{
    public partial class frmGestionEmployes : Form
    {
        private readonly BDB56P2BKGDataSet ds = new BDB56P2BKGDataSet();
        private readonly EmployesTableAdapter employesAdapter = new EmployesTableAdapter();
        private readonly TypesEmployeTableAdapter typesAdapter = new TypesEmployeTableAdapter();
        private readonly ServicesTableAdapter servicesAdapter = new ServicesTableAdapter();

        private readonly Employe employeConnecte;

        public frmGestionEmployes()
        {
            InitializeComponent();
        }

        public frmGestionEmployes(Employe employe) : this()
        {
            employeConnecte = employe;
        }

        private void frmGestionEmployes_Load(object sender, EventArgs e)
        {
            Text = "OmniGolf — Gestion des employés";
            ChargerEmployes();
        }

        private void ChargerEmployes()
        {
            try
            {
                ds.Clear();
                typesAdapter.Fill(ds.TypesEmploye);
                employesAdapter.Fill(ds.Employes);
                servicesAdapter.Fill(ds.Services);

                var listeEmployes = (from emp in ds.Employes
                                     join t in ds.TypesEmploye on emp.NoTypeEmploye equals t.No into gj
                                     from type in gj.DefaultIfEmpty()
                                     orderby emp.No
                                     select new
                                     {
                                         No = emp.No,
                                         Prenom = emp.Prenom,
                                         Nom = emp.Nom,
                                         Courriel = emp.Courriel,
                                         Telephone = emp.Telephone,
                                         Cellulaire = emp.IsCellulaireNull() ? string.Empty : emp.Cellulaire,
                                         NoTypeEmploye = emp.NoTypeEmploye,
                                         TypeEmploye = type != null ? type.Description : string.Empty
                                     }).ToList();

                dgvEmployes.AutoGenerateColumns = true;
                dgvEmployes.DataSource = null;
                dgvEmployes.DataSource = listeEmployes;

                if (dgvEmployes.Columns["NoTypeEmploye"] != null)
                    dgvEmployes.Columns["NoTypeEmploye"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des employés : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            using (var frm = new frmAjouterEmploye(employeConnecte))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    ChargerEmployes();
                }
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvEmployes.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un employé à modifier.",
                    "Sélection requise", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int noEmpSelectionne = Convert.ToInt32(dgvEmployes.CurrentRow.Cells["No"].Value);
            int typeEmpSelectionne = Convert.ToInt32(dgvEmployes.CurrentRow.Cells["NoTypeEmploye"].Value);

            if (employeConnecte != null && employeConnecte.NoTypeEmploye == 2 && typeEmpSelectionne == 1)
            {
                MessageBox.Show("Un membre de la Direction ne peut pas modifier un Administrateur.",
                    "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new frmAjouterEmploye(employeConnecte, noEmpSelectionne))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    ChargerEmployes();
                }
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvEmployes.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un employé à supprimer.",
                    "Sélection requise", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int noEmpCible = Convert.ToInt32(dgvEmployes.CurrentRow.Cells["No"].Value);
            string nomComplet = $"{dgvEmployes.CurrentRow.Cells["Prenom"].Value} {dgvEmployes.CurrentRow.Cells["Nom"].Value}";

            if (noEmpCible == 1)
            {
                MessageBox.Show("Impossible de supprimer l'administrateur initial (#1).",
                    "Opération interdite", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (employeConnecte != null && noEmpCible == employeConnecte.No)
            {
                MessageBox.Show("Vous ne pouvez pas supprimer votre propre compte.",
                    "Opération interdite", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var empRow = ds.Employes.FindByNo(noEmpCible);
            if (empRow == null) return;

            if (employeConnecte != null && employeConnecte.NoTypeEmploye == 2 && empRow.NoTypeEmploye == 1)
            {
                MessageBox.Show("Un membre de la Direction ne peut pas supprimer un Administrateur.",
                    "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool aDesServices = ds.Services.Any(s => s.RowState != DataRowState.Deleted && s.NoEmploye == noEmpCible);
            if (aDesServices)
            {
                MessageBox.Show("Impossible de supprimer cet employé car il est responsable d'un ou plusieurs services.",
                    "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult rep = MessageBox.Show(
                $"Voulez-vous vraiment supprimer l'employé {nomComplet} (#{noEmpCible}) ?",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rep == DialogResult.Yes)
            {
                try
                {
                    empRow.Delete();
                    employesAdapter.Update(ds.Employes);
                    ChargerEmployes();
                    MessageBox.Show("Employé supprimé avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (DBConcurrencyException)
                {
                    MessageBox.Show("Conflit d'accès détecté : cet employé a été modifié par un autre utilisateur. Les données vont être rechargées.",
                        "Conflit d'accès", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ChargerEmployes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la suppression : " + ex.Message,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}