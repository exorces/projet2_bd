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
    public partial class frmAbonnement : Form
    {

        public frmAbonnement()
        {
            InitializeComponent();
            nudNombreEnfants.ValueChanged += nudNombreEnfants_ValueChanged;
            ConfigurerComboSexe(cmbSexePrincipal);
            ConfigurerComboSexe(cmbSexeConjoint);

            ConfigurerComboSexe(cmbSexeEnfant1);
            ConfigurerComboSexe(cmbSexeEnfant2);
            ConfigurerComboSexe(cmbSexeEnfant3);
            ConfigurerComboSexe(cmbSexeEnfant4);
            ConfigurerComboSexe(cmbSexeEnfant5);
            ConfigurerComboSexe(cmbSexeEnfant6);
            ConfigurerComboSexe(cmbSexeEnfant7);
            ConfigurerComboSexe(cmbSexeEnfant8);
            ConfigurerComboSexe(cmbSexeEnfant9);

            cmbSexePrincipal.DropDownStyle = ComboBoxStyle.DropDownList;

            AfficherAbonnements();

            cmbTypeAbonnement.SelectedIndexChanged += cmbTypeAbonnement_SelectedIndexChanged;

            ActiverChampsConjoint(false);

            ActiverChampsEnfant1(false);
            ActiverChampsEnfant2(false);
            ActiverChampsEnfants3a9(false);

            ChargerProvinces();
            ChargerTypesAbonnement();
        }

        private void ConfigurerComboSexe(ComboBox cmb)
        {
            cmb.Items.Clear();
            cmb.Items.Add("H");
            cmb.Items.Add("F");

            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void AfficherAbonnements()
        {
            using (LaBaseDataContext db = new LaBaseDataContext())
            {
                dgvAbonnements.DataSource = db.Abonnements
                    .Select(a => new
                    {
                        a.Id,
                        a.DateAbonnement,
                        a.Nom,
                        a.Prenom,
                        a.Sexe,
                        a.DateNaissance,
                        a.NoCivique,
                        a.Rue,
                        a.Ville,
                        a.IdProvince,
                        a.CodePostal,
                        a.Telephone,
                        a.Cellulaire,
                        a.Courriel,
                        a.NoTypeAbonnement,
                        a.Remarque
                    })
                    .ToList();
            }

            dgvAbonnements.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvAbonnements.ReadOnly = true;
            dgvAbonnements.AllowUserToAddRows = false;
            dgvAbonnements.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }

        private void ActiverChampsConjoint(bool activer)
        {
            txtNomConjoint.Enabled = activer;
            txtPrenomConjoint.Enabled = activer;
            cmbSexeConjoint.Enabled = activer;
            dtpDateNaissanceConjoint.Enabled = activer;
            txtRemarqueConjoint.Enabled = activer;
        }

        private void ActiverChampsEnfant1(bool activer)
        {
            txtNomEnfant1.Enabled = activer;
            txtPrenomEnfant1.Enabled = activer;
            cmbSexeEnfant1.Enabled = activer;
            dtpDateNaissanceEnfant1.Enabled = activer;
            txtRemarqueEnfant1.Enabled = activer;
        }

        private void ActiverChampsEnfant2(bool activer)
        {
            txtNomEnfant2.Enabled = activer;
            txtPrenomEnfant2.Enabled = activer;
            cmbSexeEnfant2.Enabled = activer;
            dtpDateNaissanceEnfant2.Enabled = activer;
            txtRemarqueEnfant2.Enabled = activer;
        }

        private void ActiverChampsEnfants3a9(bool activer)
        {
            // Enfant 3
            txtNomEnfant3.Enabled = activer;
            txtPrenomEnfant3.Enabled = activer;
            cmbSexeEnfant3.Enabled = activer;
            dtpDateNaissanceEnfant3.Enabled = activer;
            txtRemarqueEnfant3.Enabled = activer;

            // Enfant 4
            txtNomEnfant4.Enabled = activer;
            txtPrenomEnfant4.Enabled = activer;
            cmbSexeEnfant4.Enabled = activer;
            dtpDateNaissanceEnfant4.Enabled = activer;
            txtRemarqueEnfant4.Enabled = activer;

            // Enfant 5
            txtNomEnfant5.Enabled = activer;
            txtPrenomEnfant5.Enabled = activer;
            cmbSexeEnfant5.Enabled = activer;
            dtpDateNaissanceEnfant5.Enabled = activer;
            txtRemarqueEnfant5.Enabled = activer;

            // Enfant 6
            txtNomEnfant6.Enabled = activer;
            txtPrenomEnfant6.Enabled = activer;
            cmbSexeEnfant6.Enabled = activer;
            dtpDateNaissanceEnfant6.Enabled = activer;
            txtRemarqueEnfant6.Enabled = activer;

            // Enfant 7
            txtNomEnfant7.Enabled = activer;
            txtPrenomEnfant7.Enabled = activer;
            cmbSexeEnfant7.Enabled = activer;
            dtpDateNaissanceEnfant7.Enabled = activer;
            txtRemarqueEnfant7.Enabled = activer;

            // Enfant 8
            txtNomEnfant8.Enabled = activer;
            txtPrenomEnfant8.Enabled = activer;
            cmbSexeEnfant8.Enabled = activer;
            dtpDateNaissanceEnfant8.Enabled = activer;
            txtRemarqueEnfant8.Enabled = activer;

            // Enfant 9
            txtNomEnfant9.Enabled = activer;
            txtPrenomEnfant9.Enabled = activer;
            cmbSexeEnfant9.Enabled = activer;
            dtpDateNaissanceEnfant9.Enabled = activer;
            txtRemarqueEnfant9.Enabled = activer;
        }

        private void VerifierTypeAbonnement()
        {
            if (!(cmbTypeAbonnement.SelectedValue is int))
                return;

            int type = (int)cmbTypeAbonnement.SelectedValue;

            ActiverChampsConjoint(type >= 3);

            nudNombreEnfants.Enabled = (type == 6);

            if (type == 4)
            {
                ActiverChampsEnfantsSelonNombre(1);
            }
            else if (type == 5)
            {
                ActiverChampsEnfantsSelonNombre(2);
            }
            else if (type == 6)
            {
                ActiverChampsEnfantsSelonNombre((int)nudNombreEnfants.Value);
            }
            else
            {
                ActiverChampsEnfantsSelonNombre(0);
            }
        }

        private void cmbTypeAbonnement_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerifierTypeAbonnement();
        }

        private void ChargerProvinces()
        {
            using (LaBaseDataContext db = new LaBaseDataContext())
            {
                var provinces = db.Provinces
                    .Select(p => new
                    {
                        Id = p.Id,
                        Nom = p.Nom
                    })
                    .ToList();

                cmbProvince.DisplayMember = "Nom";
                cmbProvince.ValueMember = "Id";
                cmbProvince.DataSource = provinces;
            }

            cmbProvince.SelectedIndex = -1;
            cmbProvince.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void ChargerTypesAbonnement()
        {
            using (LaBaseDataContext db = new LaBaseDataContext())
            {
                var types = db.TypesAbonnements
            .Select(t => new
            {
                Id = t.No,
                Nom = t.Description
            })
                    .ToList();
                cmbTypeAbonnement.DisplayMember = "Nom";
                cmbTypeAbonnement.ValueMember = "Id";
                cmbTypeAbonnement.DataSource = types;
            }

            //cmbTypeAbonnement.DisplayMember = "Nom";
            //cmbTypeAbonnement.ValueMember = "Id";
            cmbTypeAbonnement.SelectedIndex = -1;
            cmbTypeAbonnement.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private int CalculerAge(DateTime dateNaissance)
        {
            int age = DateTime.Today.Year - dateNaissance.Year;

            if (dateNaissance.Date > DateTime.Today.AddYears(-age))
                age--;

            return age;
        }

        private bool VerifierAgeAbonne(int type, DateTime dateNaissance)
        {
            int age = CalculerAge(dateNaissance);

            if (type == 2 && age < 60)
            {
                MessageBox.Show(
                    "L'abonné principal doit avoir au moins 60 ans pour un abonnement âge d'or."
                );
                return false;
            }

            if (type != 2 && age < 18)
            {
                MessageBox.Show(
                    "L'abonné principal doit avoir au moins 18 ans."
                );
                return false;
            }

            return true;
        }

        private bool VerifierAgeConjoint(DateTime dateNaissance)
        {
            if (CalculerAge(dateNaissance) < 18)
            {
                MessageBox.Show("Le conjoint doit avoir au moins 18 ans.");
                return false;
            }

            return true;
        }

        private bool VerifierAgeEnfant(DateTime dateNaissance)
        {
            int age = CalculerAge(dateNaissance);

            if (age <= 0 || age >= 18)
            {
                MessageBox.Show(
                    "Chaque enfant doit avoir plus de 0 an et moins de 18 ans."
                );
                return false;
            }

            return true;
        }

        private int ObtenirProchainLien(LaBaseDataContext db)
        {
            int dernierLien = 0;

            foreach (var abonnement in db.Abonnements)
            {
                var match = System.Text.RegularExpressions.Regex.Match(
                    abonnement.Id,
                    @"(\d+)P$"
                );

                if (match.Success)
                {
                    int lien = int.Parse(match.Groups[1].Value);

                    if (lien > dernierLien)
                        dernierLien = lien;
                }
            }

            return dernierLien + 1;
        }

        private void EnregistrerAbonnement(
    Abonnement abonnement,
    Dependant conjoint,
    List<Dependant> enfants)
        {
            using (LaBaseDataContext db = new LaBaseDataContext())
            {
                db.Connection.Open();

                using (var transaction = db.Connection.BeginTransaction(
                    System.Data.IsolationLevel.Serializable))
                {
                    db.Transaction = transaction;

                    try
                    {
                        // Générer le numéro séquentiel
                        int lien = ObtenirProchainLien(db);

                        // Créer l'ID de l'abonné principal
                        string id = abonnement.Nom + lien + "P";

                        abonnement.Id = id;
                        abonnement.DateAbonnement = DateTime.Today;

                        // Ajouter l'abonné principal
                        db.Abonnements.InsertOnSubmit(abonnement);

                        // Ajouter le conjoint, s'il existe
                        if (conjoint != null)
                        {
                            conjoint.Id = abonnement.Nom + lien
                                + conjoint.Sexe + "0";

                            conjoint.IdAbonnement = id;

                            db.Dependants.InsertOnSubmit(conjoint);
                        }

                        // Ajouter les enfants
                        for (int i = 0; i < enfants.Count; i++)
                        {
                            enfants[i].Id = abonnement.Nom + lien + "E" + (i + 1);

                            enfants[i].IdAbonnement = id;

                            db.Dependants.InsertOnSubmit(enfants[i]);
                        }

                        // Envoyer tous les ajouts à la base de données
                        db.SubmitChanges();

                        // Confirmer la transaction
                        transaction.Commit();
                        AfficherAbonnements();

                        MessageBox.Show(
                            "L'abonnement a été ajouté avec succès !\nID : " + id
                        );
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "Erreur lors de l'ajout de l'abonnement : " + ex.Message
                        );
                    }
                }
            }
        }

        private Abonnement CreerAbonnement()
        {
            return new Abonnement
            {
                Nom = txtNomPrincipal.Text.Trim(),
                Prenom = txtPrenomPrincipal.Text.Trim(),
                Sexe = Convert.ToChar(cmbSexePrincipal.SelectedItem),
                DateNaissance = dateNaissancePrincipal.Value.Date,

                NoCivique = int.Parse(txtNoCivique.Text),
                Rue = txtRue.Text.Trim(),
                Ville = txtVille.Text.Trim(),

                IdProvince = cmbProvince.SelectedValue.ToString(),
                CodePostal = txtCodePostal.Text.Trim(),
                Telephone = txtTelephone.Text.Trim(),
                Cellulaire = txtCellulaire.Text.Trim(),
                Courriel = txtCourriel.Text.Trim(),

                NoTypeAbonnement = Convert.ToInt32(
                    cmbTypeAbonnement.SelectedValue
                ),

                Remarque = txtRemarquePrincipal.Text.Trim()
            };
        }

        private Dependant CreerConjoint()
        {
            return new Dependant
            {
                Nom = txtNomConjoint.Text.Trim(),
                Prenom = txtPrenomConjoint.Text.Trim(),
                Sexe = Convert.ToChar(cmbSexeConjoint.SelectedItem),
                DateNaissance = dtpDateNaissanceConjoint.Value.Date,
                Remarque = txtRemarqueConjoint.Text.Trim()
            };
        }

        private Dependant CreerEnfant(int numero)
        {
            TextBox[] noms =
            {
        txtNomEnfant1, txtNomEnfant2, txtNomEnfant3,
        txtNomEnfant4, txtNomEnfant5, txtNomEnfant6,
        txtNomEnfant7, txtNomEnfant8, txtNomEnfant9
    };

            TextBox[] prenoms =
            {
        txtPrenomEnfant1, txtPrenomEnfant2, txtPrenomEnfant3,
        txtPrenomEnfant4, txtPrenomEnfant5, txtPrenomEnfant6,
        txtPrenomEnfant7, txtPrenomEnfant8, txtPrenomEnfant9
    };

            ComboBox[] sexes =
            {
        cmbSexeEnfant1, cmbSexeEnfant2, cmbSexeEnfant3,
        cmbSexeEnfant4, cmbSexeEnfant5, cmbSexeEnfant6,
        cmbSexeEnfant7, cmbSexeEnfant8, cmbSexeEnfant9
    };

            DateTimePicker[] dates =
            {
        dtpDateNaissanceEnfant1, dtpDateNaissanceEnfant2,
        dtpDateNaissanceEnfant3, dtpDateNaissanceEnfant4,
        dtpDateNaissanceEnfant5, dtpDateNaissanceEnfant6,
        dtpDateNaissanceEnfant7, dtpDateNaissanceEnfant8,
        dtpDateNaissanceEnfant9
    };

            TextBox[] remarques =
            {
        txtRemarqueEnfant1, txtRemarqueEnfant2,
        txtRemarqueEnfant3, txtRemarqueEnfant4,
        txtRemarqueEnfant5, txtRemarqueEnfant6,
        txtRemarqueEnfant7, txtRemarqueEnfant8,
        txtRemarqueEnfant9
    };

            int index = numero - 1;

            return new Dependant
            {
                Nom = noms[index].Text.Trim(),
                Prenom = prenoms[index].Text.Trim(),
                Sexe = Convert.ToChar(sexes[index].SelectedItem),
                DateNaissance = dates[index].Value.Date,
                Remarque = remarques[index].Text.Trim()
            };
        }

        private List<Dependant> CreerEnfants(int type)
        {
            List<Dependant> enfants = new List<Dependant>();

            int nombreEnfants = 0;

            if (type == 4)
                nombreEnfants = 1;

            else if (type == 5)
                nombreEnfants = 2;

            else if (type == 6)
                nombreEnfants = (int)nudNombreEnfants.Value;

            for (int i = 1; i <= nombreEnfants; i++)
            {
                enfants.Add(CreerEnfant(i));
            }

            return enfants;
        }

        private void ActiverUnEnfant(int numero, bool activer)
        {
            switch (numero)
            {
                case 3:
                    txtNomEnfant3.Enabled = activer;
                    txtPrenomEnfant3.Enabled = activer;
                    cmbSexeEnfant3.Enabled = activer;
                    dtpDateNaissanceEnfant3.Enabled = activer;
                    txtRemarqueEnfant3.Enabled = activer;
                    break;

                case 4:
                    txtNomEnfant4.Enabled = activer;
                    txtPrenomEnfant4.Enabled = activer;
                    cmbSexeEnfant4.Enabled = activer;
                    dtpDateNaissanceEnfant4.Enabled = activer;
                    txtRemarqueEnfant4.Enabled = activer;
                    break;

                case 5:
                    txtNomEnfant5.Enabled = activer;
                    txtPrenomEnfant5.Enabled = activer;
                    cmbSexeEnfant5.Enabled = activer;
                    dtpDateNaissanceEnfant5.Enabled = activer;
                    txtRemarqueEnfant5.Enabled = activer;
                    break;

                case 6:
                    txtNomEnfant6.Enabled = activer;
                    txtPrenomEnfant6.Enabled = activer;
                    cmbSexeEnfant6.Enabled = activer;
                    dtpDateNaissanceEnfant6.Enabled = activer;
                    txtRemarqueEnfant6.Enabled = activer;
                    break;

                case 7:
                    txtNomEnfant7.Enabled = activer;
                    txtPrenomEnfant7.Enabled = activer;
                    cmbSexeEnfant7.Enabled = activer;
                    dtpDateNaissanceEnfant7.Enabled = activer;
                    txtRemarqueEnfant7.Enabled = activer;
                    break;

                case 8:
                    txtNomEnfant8.Enabled = activer;
                    txtPrenomEnfant8.Enabled = activer;
                    cmbSexeEnfant8.Enabled = activer;
                    dtpDateNaissanceEnfant8.Enabled = activer;
                    txtRemarqueEnfant8.Enabled = activer;
                    break;

                case 9:
                    txtNomEnfant9.Enabled = activer;
                    txtPrenomEnfant9.Enabled = activer;
                    cmbSexeEnfant9.Enabled = activer;
                    dtpDateNaissanceEnfant9.Enabled = activer;
                    txtRemarqueEnfant9.Enabled = activer;
                    break;
            }
        }

        private void ActiverChampsEnfantsSelonNombre(int nombre)
        {
            ActiverChampsEnfant1(nombre >= 1);
            ActiverChampsEnfant2(nombre >= 2);

            ActiverUnEnfant(3, nombre >= 3);
            ActiverUnEnfant(4, nombre >= 4);
            ActiverUnEnfant(5, nombre >= 5);
            ActiverUnEnfant(6, nombre >= 6);
            ActiverUnEnfant(7, nombre >= 7);
            ActiverUnEnfant(8, nombre >= 8);
            ActiverUnEnfant(9, nombre >= 9);
        }



        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                // Récupérer le type d'abonnement
                if (cmbTypeAbonnement.SelectedValue == null)
                {
                    MessageBox.Show("Veuillez choisir un type d'abonnement.");
                    return;
                }

                int type = Convert.ToInt32(cmbTypeAbonnement.SelectedValue);

                // Créer l'abonné principal
                Abonnement abonnement = CreerAbonnement();

                // Vérifier son âge
                if (!VerifierAgeAbonne(type, abonnement.DateNaissance))
                    return;

                // Préparer le conjoint
                Dependant conjoint = null;

                if (type >= 3)
                {
                    conjoint = CreerConjoint();

                    if (!VerifierAgeConjoint(conjoint.DateNaissance))
                        return;
                }

                // Préparer les enfants
                List<Dependant> enfants = new List<Dependant>();

                if (type >= 4)
                {
                    enfants = CreerEnfants(type);

                    foreach (Dependant enfant in enfants)
                    {
                        if (!VerifierAgeEnfant(enfant.DateNaissance))
                            return;
                    }
                }

                // Enregistrer dans la base de données
                EnregistrerAbonnement(abonnement, conjoint, enfants);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            // Vider les champs de l'abonné principal
            txtNomPrincipal.Clear();
            txtPrenomPrincipal.Clear();
            cmbSexePrincipal.SelectedIndex = -1;
            dateNaissancePrincipal.Value = DateTime.Today;

            txtNoCivique.Clear();
            txtRue.Clear();
            txtVille.Clear();
            cmbProvince.SelectedIndex = -1;
            txtCodePostal.Clear();
            txtTelephone.Clear();
            txtCellulaire.Clear();
            txtCourriel.Clear();
            txtRemarquePrincipal.Clear();

            // Réinitialiser le type d'abonnement
            cmbTypeAbonnement.SelectedIndex = -1;

            // Vider les champs du conjoint
            txtNomConjoint.Clear();
            txtPrenomConjoint.Clear();
            cmbSexeConjoint.SelectedIndex = -1;
            dtpDateNaissanceConjoint.Value = DateTime.Today;
            txtRemarqueConjoint.Clear();

            // Vider les champs des enfants
            // Enfant 1
            txtNomEnfant1.Clear();
            txtPrenomEnfant1.Clear();
            cmbSexeEnfant1.SelectedIndex = -1;
            dtpDateNaissanceEnfant1.Value = DateTime.Today;
            txtRemarqueEnfant1.Clear();

            // Enfant 2
            txtNomEnfant2.Clear();
            txtPrenomEnfant2.Clear();
            cmbSexeEnfant2.SelectedIndex = -1;
            dtpDateNaissanceEnfant2.Value = DateTime.Today;
            txtRemarqueEnfant2.Clear();

            // Enfant 3
            txtNomEnfant3.Clear();
            txtPrenomEnfant3.Clear();
            cmbSexeEnfant3.SelectedIndex = -1;
            dtpDateNaissanceEnfant3.Value = DateTime.Today;
            txtRemarqueEnfant3.Clear();

            // Enfant 4
            txtNomEnfant4.Clear();
            txtPrenomEnfant4.Clear();
            cmbSexeEnfant4.SelectedIndex = -1;
            dtpDateNaissanceEnfant4.Value = DateTime.Today;
            txtRemarqueEnfant4.Clear();

            // Enfant 5
            txtNomEnfant5.Clear();
            txtPrenomEnfant5.Clear();
            cmbSexeEnfant5.SelectedIndex = -1;
            dtpDateNaissanceEnfant5.Value = DateTime.Today;
            txtRemarqueEnfant5.Clear();

            // Enfant 6
            txtNomEnfant6.Clear();
            txtPrenomEnfant6.Clear();
            cmbSexeEnfant6.SelectedIndex = -1;
            dtpDateNaissanceEnfant6.Value = DateTime.Today;
            txtRemarqueEnfant6.Clear();

            // Enfant 7
            txtNomEnfant7.Clear();
            txtPrenomEnfant7.Clear();
            cmbSexeEnfant7.SelectedIndex = -1;
            dtpDateNaissanceEnfant7.Value = DateTime.Today;
            txtRemarqueEnfant7.Clear();

            // Enfant 8
            txtNomEnfant8.Clear();
            txtPrenomEnfant8.Clear();
            cmbSexeEnfant8.SelectedIndex = -1;
            dtpDateNaissanceEnfant8.Value = DateTime.Today;
            txtRemarqueEnfant8.Clear();

            // Enfant 9
            txtNomEnfant9.Clear();
            txtPrenomEnfant9.Clear();
            cmbSexeEnfant9.SelectedIndex = -1;
            dtpDateNaissanceEnfant9.Value = DateTime.Today;
            txtRemarqueEnfant9.Clear();

            // Désactiver les champs du conjoint et des enfants
            ActiverChampsConjoint(false);
            ActiverChampsEnfant1(false);
            ActiverChampsEnfant2(false);
            ActiverChampsEnfants3a9(false);
            nudNombreEnfants.Value = 3;
            nudNombreEnfants.Enabled = false;
        }

        private void nudNombreEnfants_ValueChanged(object sender, EventArgs e)
        {
            if (cmbTypeAbonnement.SelectedValue is int &&
                (int)cmbTypeAbonnement.SelectedValue == 6)
            {
                ActiverChampsEnfantsSelonNombre((int)nudNombreEnfants.Value);
            }
        }

        private void frmAbonnement_Load(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

