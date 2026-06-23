using System;
using System.Windows.Forms;
using FleetManager.DAO;

namespace FleetManager.Views
{
    public partial class RapportListeView : Form
    {
        private VehiculeDAO _vehDAO = new VehiculeDAO();
        private RapportDAO _rapportDAO = new RapportDAO();

        public RapportListeView()
        {
            InitializeComponent();
            ChargerVehicules();
            // Charge la liste complète par défaut lors de l'ouverture (ou on la laisse vide)
            // Pour l'instant, on laisse l'utilisateur cliquer sur filtrer.
        }

        private void ChargerVehicules()
        {
            try
            {
                comboVehicules.DataSource = _vehDAO.GetAll();
                comboVehicules.DisplayMember = "Immatriculation";
                comboVehicules.ValueMember = "Id";
                comboVehicules.SelectedIndex = -1; // Ne rien sélectionner par défaut
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des véhicules : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrer_Click(object sender, EventArgs e)
        {
            if (comboVehicules.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un véhicule pour filtrer.", "Sélection manquante", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idVeh = (int)comboVehicules.SelectedValue;

            // Assurez-vous que la méthode GetByVehiculeAndDate existe dans RapportDAO
            dataRapports.DataSource = _rapportDAO.GetByVehiculeAndDate(
                idVeh, dateDebut.Value.Date, dateFin.Value.Date);

            if (dataRapports.Rows.Count == 0)
            {
                MessageBox.Show("Aucun rapport trouvé pour ce véhicule dans cette période.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataRapports_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Assurez-vous que le DataGridView contient une colonne nommée "IdConsommation"
            if (dataRapports.Columns.Contains("IdConsommation") && dataRapports.Rows[e.RowIndex].Cells["IdConsommation"].Value != null)
            {
                int idCons = (int)dataRapports.Rows[e.RowIndex].Cells["IdConsommation"].Value;

                // Assurez-vous que RapportGraphView existe et accepte un int dans son constructeur
                var form = new RapportGraphView(idCons);
                form.ShowDialog();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}