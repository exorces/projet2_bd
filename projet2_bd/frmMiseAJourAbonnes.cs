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
    public partial class frmMiseAJourAbonnes : Form
    {
        LaBaseDataContext db = new LaBaseDataContext();

        public frmMiseAJourAbonnes()
        {
            InitializeComponent();

            ChargerAbonnes();
        }

        private void frmMiseAJourAbonnes_Load(object sender, EventArgs e)
        {

        }

        private void ChargerAbonnes()
        {
            dgvAbonnes.DataSource = db.Abonnements.ToList();

            dgvAbonnes.ReadOnly = false;
            dgvAbonnes.AllowUserToAddRows = false;
            dgvAbonnes.AllowUserToDeleteRows = false;
            dgvAbonnes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAbonnes.MultiSelect = false;

            dgvAbonnes.Columns["Id"].ReadOnly = true;
            dgvAbonnes.Columns["Nom"].ReadOnly = true;
            dgvAbonnes.Columns["DateNaissance"].ReadOnly = true;
            dgvAbonnes.Columns["DateAbonnement"].ReadOnly = true;
            dgvAbonnes.Columns["NoTypeAbonnement"].ReadOnly = true;
        }

        private void dgvAbonnes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAbonnes.CurrentRow == null)
                return;

            string idAbonnement = dgvAbonnes.CurrentRow.Cells["Id"].Value.ToString();

            ChargerDependants(idAbonnement);
        }

        private void ChargerDependants(string idAbonnement)
        {
            dgvDependants.DataSource = db.Dependants
                .Where(d => d.IdAbonnement == idAbonnement)
                .ToList();

            dgvDependants.ReadOnly = false;
            dgvDependants.AllowUserToAddRows = false;
            dgvDependants.AllowUserToDeleteRows = false;
            dgvDependants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDependants.MultiSelect = false;

            dgvDependants.Columns["IdDep"].ReadOnly = true;
            dgvDependants.Columns["IdAbonnementDep"].ReadOnly = true;
            dgvDependants.Columns["DateNaissanceDep"].ReadOnly = true;
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            dgvAbonnes.EndEdit();
            dgvDependants.EndEdit();

            try
            {
                if (db.Connection.State != ConnectionState.Open)
                    db.Connection.Open();

                using (var transaction = db.Connection.BeginTransaction())
                {
                    db.Transaction = transaction;

                    try
                    {
                        db.SubmitChanges(); // Enregistre les modifications des deux grilles
                        transaction.Commit(); // Confirme la transaction

                        MessageBox.Show("Les modifications ont été enregistrées !");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Erreur lors de la sauvegarde : " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
    }
