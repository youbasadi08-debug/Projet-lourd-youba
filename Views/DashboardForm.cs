using FleetManager.Models;
using FleetManager.Views;
using System;
using System.Security.AccessControl;
using System.Windows.Forms;

namespace FleetManager.Views
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();

            

            ApplyRoleRules();
        }


        private void ApplyRoleRules()
        {
            if (Session.UtilisateurConnecte != null)
            {
                lblWelcome.Text = $"Bienvenue, {Session.UtilisateurConnecte.Prenom} ({Session.UtilisateurConnecte.Role})";
            }
            else
            {
                lblWelcome.Text = "Bienvenue";
            }

            // Gestion utilisateurs visible seulement pour admin
            btnManageUsers.Visible = Session.IsAdmin;

            // Les boutons consommation et rapports visibles pour tous
            btnGestionConsommation.Visible = true;
            btnAjouterConsommation.Visible = true;
            btnRapports.Visible = true;
        }

        private void btnGestionVehicules_Click(object sender, EventArgs e)
        {
            var list = new VehiculeList();
            list.ShowDialog();
        }

        private void btnManageUsers_Click(Object sender, EventArgs e)
        {
            var list = new UtilisateurList();
            list.ShowDialog();
        }





        private void btnGestionConsommation_Click(object sender, EventArgs e)
        {
            var list = new ConsommationList();
            list.ShowDialog();
        }

        private void btnAjouterConsommation_Click(object sender, EventArgs e)
        {
            var form = new ConsommationForm();
            form.ShowDialog();
        }

        private void btnRapports_Click(object sender, EventArgs e)
        {
            var form = new RapportListeView();
            form.ShowDialog();
        }

        private void btnAjouterunRapport_Click(object sender, EventArgs e)
        {
            var form = new RapportDetailView();
            form.ShowDialog();
        }
        private void DashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }



        private void menuPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void DashboardForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
