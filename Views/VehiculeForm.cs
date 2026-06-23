using FleetManager.DAO;
using FleetManager.Models;
using System;
using System.Windows.Forms;

namespace FleetManager.Views
{
    public partial class VehiculeForm : Form
    {
        private VehiculeModel _vehicule;
        private readonly VehiculeDAO _dao = new VehiculeDAO();

        public VehiculeForm(VehiculeModel veh = null)
        {
            InitializeComponent();

            // on garde l'objet passé (si edition) sinon nouvel objet
            _vehicule = veh ?? new VehiculeModel();

            if (veh != null && veh.Id > 0)
            {
                lblTitre.Text = "Modifier un véhicule";
                txtImmatriculation.Text = veh.Immatriculation;
                txtMarque.Text = veh.Marque;
                txtModele.Text = veh.Modele;
                txtKilometrage.Text = veh.Kilometrage.ToString();
                // si la date est non initialisée, protège
                dateAchat.Value = veh.DateAchat == DateTime.MinValue ? DateTime.Today : veh.DateAchat;
            }
            else
            {
                lblTitre.Text = "Ajouter un véhicule";
                dateAchat.Value = DateTime.Today;
            }
        }

        // Bouton VALIDER (attaché dans le Designer)
        private void btnValider_Click(object sender, EventArgs e)
        {
            // Validation minimale
            if (string.IsNullOrWhiteSpace(txtImmatriculation.Text))
            {
                MessageBox.Show("L'immatriculation est obligatoire.", "Champ manquant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtKilometrage.Text?.Trim(), out int km))
            {
                MessageBox.Show("Saisissez un kilométrage valide (nombre entier).", "Kilométrage invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Remplir l'objet
            _vehicule.Immatriculation = txtImmatriculation.Text.Trim();
            _vehicule.Marque = txtMarque.Text?.Trim();
            _vehicule.Modele = txtModele.Text?.Trim();
            _vehicule.Kilometrage = km;
            _vehicule.DateAchat = dateAchat.Value.Date;

            bool success = false;
            try
            {
                if (_vehicule.Id == 0)
                {
                    // Ajout
                    success = _dao.AddVehicule(_vehicule);
                }
                else
                {
                    // Modification
                    success = _dao.UpdateVehicule(_vehicule);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur inattendue lors de l'enregistrement : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (success)
            {
                MessageBox.Show("Enregistré avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("L'opération a échoué. Vérifiez la base de données ou le format des champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bouton ANNULER
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
