using FleetManager.DAO;
using FleetManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FleetManager.Views
{
    public partial class VehiculeList : Form
    {
        private readonly VehiculeDAO dao = new VehiculeDAO();
        private List<VehiculeModel> vehiculesCache;

        public VehiculeList()
        {
            InitializeComponent();

            // Événements
            btnAjouter.Click += btnAjouter_Click;
            btnModifier.Click += btnModifier_Click;
            btnSupprimer.Click += btnSupprimer_Click;
            btnClose.Click += btnClose_Click;

            txtSearch.TextChanged += txtSearch_TextChanged;
            btnRechercher.Click += btnRechercher_Click;

            ChargerVehicules();
            ApplyRoleRules();
            UpdateButtonsState();
        }

        private void ApplyRoleRules()
        {
            try
            {
                if (!Session.IsAdmin)
                {
                    btnSupprimer.Enabled = false;
                    btnModifier.Enabled = false;
                }
                else
                {
                    UpdateButtonsState();
                }
            }
            catch
            {
                btnSupprimer.Enabled = false;
                btnModifier.Enabled = false;
            }
        }

        private void ChargerVehicules()
        {
            try
            {
                vehiculesCache = dao.GetAll() ?? new List<VehiculeModel>();
                dataGridVehicules.DataSource = vehiculesCache;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur de chargement : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔎 Recherche globale existante (immatriculation/modele/marque)
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (vehiculesCache == null) return;
            string q = txtSearch.Text.Trim().ToLower();

            var result = vehiculesCache.Where(v =>
                   (!string.IsNullOrEmpty(v.Immatriculation) && v.Immatriculation.ToLower().Contains(q))
                || (!string.IsNullOrEmpty(v.Modele) && v.Modele.ToLower().Contains(q))
                || (!string.IsNullOrEmpty(v.Marque) && v.Marque.ToLower().Contains(q))
            ).ToList();

            dataGridVehicules.DataSource = result;
        }

        // 🔎 NOUVELLE RECHERCHE MULTIPLE
        private void btnRechercher_Click(object sender, EventArgs e)
        {
            if (vehiculesCache == null) return;

            string marque = txtMarque.Text.Trim().ToLower();
            string energie = txtEnergie.Text.Trim().ToLower();

            int? kmMax = numKmMax.Value > 0 ? (int?)numKmMax.Value : null;

            var query = vehiculesCache.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(marque))
                query = query.Where(v => v.Marque != null && v.Marque.ToLower().Contains(marque));

            if (!string.IsNullOrWhiteSpace(energie))
                query = query.Where(v => v.Energie != null && v.Energie.ToLower().Contains(energie));

            if (kmMax.HasValue)
                query = query.Where(v => v.Kilometrage <= kmMax.Value);

            dataGridVehicules.DataSource = query.ToList();
        }

        private VehiculeModel GetVehiculeSelectionne()
        {
            return dataGridVehicules.CurrentRow?.DataBoundItem as VehiculeModel;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            using (var form = new VehiculeForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    ChargerVehicules();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            var v = GetVehiculeSelectionne();
            if (v == null)
            {
                MessageBox.Show("Aucun véhicule sélectionné.");
                return;
            }

            using (var form = new VehiculeForm(v))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    ChargerVehicules();
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            var v = GetVehiculeSelectionne();
            if (v == null)
            {
                MessageBox.Show("Aucun véhicule sélectionné.");
                return;
            }

            if (MessageBox.Show($"Supprimer {v.Immatriculation} ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dao.DeleteVehicule(v.Id);
                ChargerVehicules();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridVehicules_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonsState();
        }

        private void UpdateButtonsState()
        {
            var selected = GetVehiculeSelectionne() != null;
            btnModifier.Enabled = selected && Session.IsAdmin;
            btnSupprimer.Enabled = selected && Session.IsAdmin;
        }
    }
}
