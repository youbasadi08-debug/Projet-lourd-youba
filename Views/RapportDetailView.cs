using FleetManager.DAO;
using FleetManager.Models;
using System;
using System.Windows.Forms;

namespace FleetManager.Views
{
    public partial class RapportDetailView : Form
    {
        // DAO
        private readonly VehiculeDAO vehiculeDAO = new VehiculeDAO();
        private readonly ConsommationDAO consoDAO = new ConsommationDAO();
        private readonly RapportDAO rapportDAO = new RapportDAO();

        public RapportDetailView()
        {
            InitializeComponent();
            ChargerVehicules();
        }

        private void ChargerVehicules()
        {
            try
            {
                cbVehicules.DataSource = vehiculeDAO.GetAll();
                cbVehicules.DisplayMember = "Immatriculation";
                cbVehicules.ValueMember = "Id";
                cbVehicules.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur lors du chargement des véhicules : {ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cbVehicules.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un véhicule.",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRapport.Text))
            {
                MessageBox.Show("Veuillez saisir le résultat du rapport.",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int idVehicule = (int)cbVehicules.SelectedValue;

            // ID de la dernière consommation associée à ce véhicule
            int idConsommation = consoDAO.GetLastConsommationIdByVehiculeId(idVehicule);

            if (idConsommation == 0)
            {
                MessageBox.Show(
                    "Aucune consommation récente trouvée pour ce véhicule.",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Création du rapport
            RapportModel rapport = new RapportModel
            {
                DateRapport = DateTime.Now,
                Resultat = txtRapport.Text,
                IdConsommation = idConsommation
            };

            // Enregistrement
            if (rapportDAO.Add(rapport))
            {
                MessageBox.Show(
                    $"Rapport ajouté avec succès pour le véhicule {cbVehicules.Text}.",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Échec de l'ajout du rapport.",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
