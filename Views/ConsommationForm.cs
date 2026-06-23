using FleetManager.DAO;
using FleetManager.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace FleetManager.Views
{
    public partial class ConsommationForm : Form
    {
        private readonly VehiculeDAO _vehDAO = new VehiculeDAO();
        private readonly ConsommationDAO _consDAO = new ConsommationDAO();

        public ConsommationForm()
        {
            InitializeComponent();
            ChargerVehicules();
            ChargerTypesCarburant();
            dtDate.Value = DateTime.Now;
            txtAssurance.Text = "0";
            txtEntretien.Text = "0";
            txtPeage.Text = "0";
        }

        private void ChargerVehicules()
        {
            try
            {
                // On suppose que GetAll() retourne List<VehiculeModel>
                List<VehiculeModel> list = _vehDAO.GetAll() ?? new List<VehiculeModel>();

                cbVehicule.DataSource = list;
                cbVehicule.DisplayMember = "Immatriculation"; // adapte si ton modèle a un autre nom
                cbVehicule.ValueMember = "Id";
                cbVehicule.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement véhicules : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerTypesCarburant()
        {
            try
            {
                cbTypeCarburant.Items.Clear();
                cbTypeCarburant.Items.AddRange(new object[] { "Essence", "Diesel", "GPL", "Électrique", "E85" });
                if (cbTypeCarburant.Items.Count > 0) cbTypeCarburant.SelectedIndex = 0;
            }
            catch { }
        }

        private int? GetSelectedVehiculeId()
        {
            try
            {
                if (cbVehicule.SelectedValue != null && int.TryParse(cbVehicule.SelectedValue.ToString(), out int id))
                    return id;

                var item = cbVehicule.SelectedItem;
                if (item == null) return null;
                var prop = item.GetType().GetProperty("Id");
                if (prop != null)
                {
                    var val = prop.GetValue(item);
                    if (val != null && int.TryParse(val.ToString(), out int id2)) return id2;
                }
            }
            catch { }
            return null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation minimale
            var vehId = GetSelectedVehiculeId();
            if (vehId == null)
            {
                MessageBox.Show("Veuillez sélectionner un véhicule.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQuantite.Text) ||
                string.IsNullOrWhiteSpace(txtCout.Text) ||
                string.IsNullOrWhiteSpace(txtAssurance.Text) ||
                string.IsNullOrWhiteSpace(txtEntretien.Text) ||
                string.IsNullOrWhiteSpace(txtPeage.Text) ||
                string.IsNullOrWhiteSpace(txtKilometrage.Text))
            {
                MessageBox.Show("Veuillez remplir Quantité, Coût, Assurance, Entretien, Péage et Kilométrage.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // parse numérique en tolérant la virgule ou le point
            if (!double.TryParse(txtQuantite.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double quantite))
            {
                MessageBox.Show("Quantité invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtCout.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cout))
            {
                MessageBox.Show("Coût invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAssurance.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal assurance))
            {
                MessageBox.Show("Assurance invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtEntretien.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal entretien))
            {
                MessageBox.Show("Entretien invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPeage.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal peage))
            {
                MessageBox.Show("Péage invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtKilometrage.Text.Trim(), out int kilometrage))
            {
                MessageBox.Show("Kilométrage invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var conso = new ConsommationModel
            {
                IdVehicule = vehId.Value,
                TypeCarburant = cbTypeCarburant.Text,
                QuantiteCarburant = (decimal)quantite,
                Cout = cout,
                Assurance = assurance,
                Entretien = entretien,
                Peage = peage,
                KilometrageRelever = kilometrage,
                DateControl = dtDate.Value,
                Notes = txtNotes.Text
            };

            try
            {
                bool ok = false;

                // On tente d'appeler Add(conso) (comme dans ton code précédent)
                try
                {
                    ok = _consDAO.Add(conso);
                }
                catch
                {
                    // Si la méthode s'appelle Insert ou autre, on tente via reflection
                    var method = _consDAO.GetType().GetMethod("Insert") ?? _consDAO.GetType().GetMethod("AddConsommation");
                    if (method != null)
                    {
                        var ret = method.Invoke(_consDAO, new object[] { conso });
                        if (ret is bool b) ok = b;
                        else ok = true; // méthode void -> on suppose réussi
                    }
                    else
                    {
                        // Rien trouvé : on essaye encore Add pour forcer l'exception affichée ci-dessous
                        ok = _consDAO.Add(conso);
                    }
                }

                if (ok)
                {
                    MessageBox.Show("Consommation enregistrée.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Échec de l'enregistrement (DAO a retourné false).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtQuantite.Clear();
            txtCout.Clear();
            txtAssurance.Clear();
            txtEntretien.Clear();
            txtPeage.Clear();
            txtKilometrage.Clear();
            txtNotes.Clear();
            dtDate.Value = DateTime.Now;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
