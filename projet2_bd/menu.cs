using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class menu : Form
    {
        private Employe employeConnecte;

        public menu()
        {
            InitializeComponent();
        }

        public menu(Employe employe) : this()
        {
            this.employeConnecte = employe;
        }

        private void menu_Load(object sender, EventArgs e)
        {
            if (employeConnecte != null)
            {
                this.Text = $"OmniGolf — Menu Principal ({employeConnecte.Prenom} {employeConnecte.Nom})";
                ConfigurerAccesParRole(employeConnecte.NoTypeEmploye);
            }
        }

        private void ConfigurerAccesParRole(int noTypeEmploye)
        {
            // Rappel des 7 rôles (NoTypeEmploye) :
            // 1 = Administrateur
            // 2 = Direction
            // 3 = Propriétaire d'un club
            // 4 = Employé d'un club
            // 5 = Employé Pro-Shop
            // 6 = Employé d'un restaurant
            // 7 = Professeur de golf

        }
    }
}