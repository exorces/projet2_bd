using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp1.BDB56P2BKGDataSetTableAdapters;

namespace WindowsFormsApp1
{
    public partial class frmAjouterEmploye : Form
    {
        private readonly BDB56P2BKGDataSet ds = new BDB56P2BKGDataSet();
        private readonly EmployesTableAdapter employesAdapter = new EmployesTableAdapter();
        private readonly ProvincesTableAdapter provincesAdapter = new ProvincesTableAdapter();
        private readonly TypesEmployeTableAdapter typesAdapter = new TypesEmployeTableAdapter();

        private readonly Employe employeConnecte;
        private readonly int? noEmployeAModifier;

        public frmAjouterEmploye()
        {
            InitializeComponent();
        }

        public frmAjouterEmploye(Employe connecte) : this()
        {
            employeConnecte = connecte;
        }

        public frmAjouterEmploye(Employe connecte, int noEmploye) : this(connecte)
        {
            noEmployeAModifier = noEmploye;
        }

        private void frmAjouterEmploye_Load(object sender, EventArgs e)
        {
            try
            {
                ds.Clear();
                provincesAdapter.Fill(ds.Provinces);
                typesAdapter.Fill(ds.TypesEmploye);
                employesAdapter.Fill(ds.Employes);

                nudAge.Minimum = 14;
                nudAge.Maximum = 100;

                ChargerListesDeroulantes();

                if (noEmployeAModifier.HasValue)
                {
                    Text = "OmniGolf — Modifier un employé";
                    lblTitre.Text = "Modifier un employé";
                    ChargerInfosEmploye(noEmployeAModifier.Value);
                }
                else
                {
                    Text = "OmniGolf — Ajouter un employé";
                    lblTitre.Text = "Ajouter un employé";
                    int prochainNo = ds.Employes.Count > 0
                        ? ds.Employes.Max(emp => emp.No) + 1
                        : 1;
                    txtNo.Text = prochainNo.ToString();
                    cboSexe.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerListesDeroulantes()
        {
            cboSexe.DataSource = null;
            cboSexe.Items.Clear();
            cboSexe.Items.Add("M");
            cboSexe.Items.Add("F");

            cboProvince.DataSource = ds.Provinces;
            cboProvince.DisplayMember = "Nom";
            cboProvince.ValueMember = "Id";

            var typesFiltres = ds.TypesEmploye.AsEnumerable();
            if (employeConnecte != null && employeConnecte.NoTypeEmploye == 2)
            {
                typesFiltres = typesFiltres.Where(t => t.No != 1);
            }

            DataTable dtTypes = typesFiltres.Any()
                ? typesFiltres.CopyToDataTable()
                : ds.TypesEmploye.Clone();

            cboTypeEmploye.DataSource = dtTypes;
            cboTypeEmploye.DisplayMember = "Description";
            cboTypeEmploye.ValueMember = "No";
        }

        private void ChargerInfosEmploye(int noEmploye)
        {
            var emp = ds.Employes.FindByNo(noEmploye);
            if (emp == null) return;

            txtNo.Text = emp.No.ToString();
            txtPrenom.Text = emp.Prenom;
            txtNom.Text = emp.Nom;
            txtMotDePasse.Text = emp.MotDePasse;

            string sexe = emp.Sexe.Trim().ToUpperInvariant();
            cboSexe.SelectedItem = cboSexe.Items.Contains(sexe) ? (object)sexe : "M";

            nudAge.Value = Math.Max(nudAge.Minimum, Math.Min(nudAge.Maximum, emp.Age));
            txtNoCivique.Text = emp.NoCivique.ToString();
            txtRue.Text = emp.Rue;
            txtVille.Text = emp.Ville;
            cboProvince.SelectedValue = emp.IdProvince;
            txtCodePostal.Text = emp.CodePostal;
            txtTelephone.Text = emp.Telephone;
            txtCellulaire.Text = emp.IsCellulaireNull() ? string.Empty : emp.Cellulaire;
            txtCourriel.Text = emp.Courriel;
            txtSalaireHoraire.Text = emp.SalaireHoraire.ToString("0.00", CultureInfo.CurrentCulture);
            cboTypeEmploye.SelectedValue = emp.NoTypeEmploye;
            txtRemarque.Text = emp.IsRemarqueNull() ? string.Empty : emp.Remarque;

            if (employeConnecte != null && emp.No == employeConnecte.No)
            {
                cboTypeEmploye.Enabled = false;
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtMotDePasse.Text) ||
                string.IsNullOrWhiteSpace(txtCourriel.Text) ||
                string.IsNullOrWhiteSpace(txtTelephone.Text) ||
                string.IsNullOrWhiteSpace(txtNoCivique.Text) ||
                string.IsNullOrWhiteSpace(txtRue.Text) ||
                string.IsNullOrWhiteSpace(txtVille.Text) ||
                string.IsNullOrWhiteSpace(txtCodePostal.Text) ||
                string.IsNullOrWhiteSpace(txtSalaireHoraire.Text) ||
                cboSexe.SelectedItem == null ||
                cboProvince.SelectedValue == null ||
                cboTypeEmploye.SelectedValue == null ||
                cboTypeEmploye.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Tous les champs obligatoires doivent être remplis.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtNoCivique.Text.Trim(), out int noCivique))
            {
                MessageBox.Show("Le numéro civique doit être un nombre entier valide.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNoCivique.Focus();
                return;
            }

            string salaireTexte = txtSalaireHoraire.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(salaireTexte, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal salaireHoraire) || salaireHoraire <= 0)
            {
                MessageBox.Show("Le salaire horaire doit être un montant valide supérieur à 0.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalaireHoraire.Focus();
                return;
            }

            if (salaireHoraire < 17.00m || salaireHoraire > 500.00m)
            {
                MessageBox.Show("Le salaire horaire doit être entre 17,00 $ et 500,00 $.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalaireHoraire.Focus();
                return;
            }

            string mdp = txtMotDePasse.Text.Trim();
            if (mdp.Length < 8 ||
                !mdp.Any(char.IsLetter) ||
                !mdp.Any(char.IsDigit) ||
                mdp.All(char.IsLetterOrDigit))
            {
                MessageBox.Show("Le mot de passe doit contenir au moins 8 caractères, 1 lettre, 1 chiffre et 1 caractère spécial.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMotDePasse.Focus();
                return;
            }

            string tel = new string(txtTelephone.Text.Where(char.IsDigit).ToArray());
            if (tel.Length != 10)
            {
                MessageBox.Show("Le téléphone doit contenir exactement 10 chiffres.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelephone.Focus();
                return;
            }

            string cel = new string(txtCellulaire.Text.Where(char.IsDigit).ToArray());
            if (!string.IsNullOrWhiteSpace(txtCellulaire.Text) && cel.Length != 10)
            {
                MessageBox.Show("Le cellulaire doit contenir exactement 10 chiffres.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCellulaire.Focus();
                return;
            }

            string cp = txtCodePostal.Text.Trim().ToUpperInvariant().Replace(" ", "");
            if (!System.Text.RegularExpressions.Regex.IsMatch(cp, @"^[A-Z]\d[A-Z]\d[A-Z]\d$"))
            {
                MessageBox.Show("Le code postal doit respecter le format A1A1A1.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodePostal.Focus();
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtCourriel.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Veuillez saisir une adresse courriel valide.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCourriel.Focus();
                return;
            }

            int typeChoisi = Convert.ToInt32(cboTypeEmploye.SelectedValue);
            if (!noEmployeAModifier.HasValue && typeChoisi == 1)
            {
                MessageBox.Show("Impossible d'ajouter un autre administrateur.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                BDB56P2BKGDataSet.EmployesRow empRow;
                bool estAjout = !noEmployeAModifier.HasValue;

                if (estAjout)
                {
                    empRow = ds.Employes.NewEmployesRow();
                    empRow.No = int.Parse(txtNo.Text);
                }
                else
                {
                    empRow = ds.Employes.FindByNo(noEmployeAModifier.Value);
                    if (empRow == null) return;
                }

                empRow.MotDePasse = txtMotDePasse.Text.Trim();
                empRow.Nom = txtNom.Text.Trim();
                empRow.Prenom = txtPrenom.Text.Trim();
                empRow.Sexe = cboSexe.SelectedItem.ToString();
                empRow.Age = (int)nudAge.Value;
                empRow.NoCivique = noCivique;
                empRow.Rue = txtRue.Text.Trim();
                empRow.Ville = txtVille.Text.Trim();
                empRow.IdProvince = cboProvince.SelectedValue.ToString();
                empRow.CodePostal = txtCodePostal.Text.Trim().ToUpperInvariant().Replace(" ", "");
                empRow.Telephone = txtTelephone.Text.Trim().Replace("-", "").Replace(" ", "");
                empRow.Courriel = txtCourriel.Text.Trim();
                empRow.SalaireHoraire = salaireHoraire;
                empRow.NoTypeEmploye = Convert.ToInt32(cboTypeEmploye.SelectedValue);

                if (string.IsNullOrWhiteSpace(txtCellulaire.Text))
                    empRow.SetCellulaireNull();
                else
                    empRow.Cellulaire = txtCellulaire.Text.Trim().Replace("-", "").Replace(" ", "");

                if (string.IsNullOrWhiteSpace(txtRemarque.Text))
                    empRow.SetRemarqueNull();
                else
                    empRow.Remarque = txtRemarque.Text.Trim();

                if (estAjout)
                {
                    ds.Employes.AddEmployesRow(empRow);
                }

                employesAdapter.Update(ds.Employes);

                MessageBox.Show("Employé enregistré avec succès.",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DBConcurrencyException)
            {
                MessageBox.Show("Conflit d'accès détecté : cet employé a été modifié par un autre utilisateur.",
                    "Conflit d'accès", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}