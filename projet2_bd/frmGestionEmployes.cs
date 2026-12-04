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
    public partial class frmGestionEmployes : Form
    {

        private Employe employeConnecte;

        public frmGestionEmployes()
        {
            InitializeComponent();
        }

        public frmGestionEmployes(Employe employe) : this()
        {
            this.employeConnecte = employe;
        }

        private void frmGestionEmployes_Load(object sender, EventArgs e)
        {

        }
    }
}
