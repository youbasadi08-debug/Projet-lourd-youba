using FleetManager.DAO;
using FleetManager.Models;
using System;
using System.Windows.Forms;

namespace FleetManager.Views
{
    // Ce formulaire affiche la liste des consommations
    public partial class ConsommationList : Form
    {
        private readonly ConsommationDAO _dao = new ConsommationDAO();

        public ConsommationList()
        {
            InitializeComponent();
            LoadConsommations();
        }

        public void LoadConsommations()
        {
            try
            {
                // La source de données sera le Guna2DataGridView que nous allons définir
                dataGridConsommations.DataSource = _dao.GetAll();
                AppliquerEntetesSimples();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des consommations : {ex.Message}", "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AppliquerEntetesSimples()
        {
            if (dataGridConsommations.Columns.Count == 0) return;

            if (dataGridConsommations.Columns["Id"] != null)
                dataGridConsommations.Columns["Id"].HeaderText = "Numero";
            if (dataGridConsommations.Columns["DateControl"] != null)
                dataGridConsommations.Columns["DateControl"].HeaderText = "Date";
            if (dataGridConsommations.Columns["QuantiteCarburant"] != null)
                dataGridConsommations.Columns["QuantiteCarburant"].HeaderText = "Quantite";
            if (dataGridConsommations.Columns["Cout"] != null)
                dataGridConsommations.Columns["Cout"].HeaderText = "Cout carburant";
            if (dataGridConsommations.Columns["IdVehicule"] != null)
                dataGridConsommations.Columns["IdVehicule"].HeaderText = "Vehicule";
            if (dataGridConsommations.Columns["KilometrageInitial"] != null)
                dataGridConsommations.Columns["KilometrageInitial"].HeaderText = "Km initial";
            if (dataGridConsommations.Columns["KilometrageRelever"] != null)
                dataGridConsommations.Columns["KilometrageRelever"].HeaderText = "Km releve";
            if (dataGridConsommations.Columns["TypeCarburant"] != null)
                dataGridConsommations.Columns["TypeCarburant"].HeaderText = "Carburant";
            if (dataGridConsommations.Columns["Notes"] != null)
                dataGridConsommations.Columns["Notes"].HeaderText = "Note";
            if (dataGridConsommations.Columns["Assurance"] != null)
                dataGridConsommations.Columns["Assurance"].HeaderText = "Assurance";
            if (dataGridConsommations.Columns["Entretien"] != null)
                dataGridConsommations.Columns["Entretien"].HeaderText = "Entretien";
            if (dataGridConsommations.Columns["Peage"] != null)
                dataGridConsommations.Columns["Peage"].HeaderText = "Peage";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Ouvre le formulaire de saisie (ConsommationForm) que nous avons développé précédemment
            ConsommationForm form = new ConsommationForm();

            // Si le formulaire est fermé, on rafraîchit la liste
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadConsommations();
            }
            else
            {
                // Si l'utilisateur clique sur la croix ou annule
                LoadConsommations();
            }
        }

        // Ajoutez ici d'autres gestionnaires d'événements (Modifier, Supprimer, etc.)
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}