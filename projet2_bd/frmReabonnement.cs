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
    public partial class frmReabonnement : Form
    {
        public frmReabonnement()
        {
            InitializeComponent();

            ChargerAbonnementsRenouvelables();
        }

        private void frmReabonnement_Load(object sender, EventArgs e)
        {

        }

        private void ChargerAbonnementsRenouvelables()
        {
            using (LaBaseDataContext db = new LaBaseDataContext())
            {
                int annee = DateTime.Today.Year;

                DateTime debutAnnee = new DateTime(annee, 1, 1);
                DateTime debutAnneeSuivante = debutAnnee.AddYears(1);

                var abonnements = db.Abonnements
                    .Where(a => !db.Reabonnements.Any(r =>
                        r.IdAbonnement == a.Id &&
                        r.DateRenouvellement >= debutAnnee &&
                        r.DateRenouvellement < debutAnneeSuivante))
                    .Select(a => new
                    {
                        Id = a.Id,
                        NomComplet = a.Id + " - " + a.Nom + " " + a.Prenom
                    })
                    .ToList();

                cmbAbonnementsRenouvelables.DisplayMember = "NomComplet";
                cmbAbonnementsRenouvelables.ValueMember = "Id";
                cmbAbonnementsRenouvelables.DataSource = abonnements;
                cmbAbonnementsRenouvelables.SelectedIndex = -1;
            }
        }

        private void btnRenouveler_Click(object sender, EventArgs e)
        {
            if (cmbAbonnementsRenouvelables.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un abonnement.");
                return;
            }

            string id = cmbAbonnementsRenouvelables.SelectedValue.ToString();

            using (LaBaseDataContext db = new LaBaseDataContext())
            {
                int annee = DateTime.Today.Year;

                DateTime debutAnnee = new DateTime(annee, 1, 1);
                DateTime debutAnneeSuivante = debutAnnee.AddYears(1);

                bool dejaRenouvele = db.Reabonnements.Any(r =>
                    r.IdAbonnement == id &&
                    r.DateRenouvellement >= debutAnnee &&
                    r.DateRenouvellement < debutAnneeSuivante);

                if (dejaRenouvele)
                {
                    MessageBox.Show(
                        "Cet abonnement a déjà été renouvelé cette année."
                    );

                    ChargerAbonnementsRenouvelables();
                    return;
                }

                Reabonnement reabonnement = new Reabonnement
                {
                    IdAbonnement = id,
                    DateRenouvellement = DateTime.Today,
                    Remarque = txtRemarqueRenouvellement.Text.Trim()
                };

                db.Reabonnements.InsertOnSubmit(reabonnement);
                db.SubmitChanges();

                MessageBox.Show(
                    "Le réabonnement a été effectué avec succès !"
                );

                txtRemarqueRenouvellement.Clear();

                ChargerAbonnementsRenouvelables();
            }
        }
    }
}
