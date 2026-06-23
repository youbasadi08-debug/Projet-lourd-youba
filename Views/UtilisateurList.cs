using FleetManager.Models;
using FleetManager.DAO;
using System;
using System.Linq;
using System.Windows.Forms;

namespace FleetManager.Views
{
    public partial class UtilisateurList : Form
    {
        private readonly UtilisateurDAO _utilisateurDAO = new UtilisateurDAO();

        public UtilisateurList()
        {
            InitializeComponent();
            LoadRoles();
            LoadUtilisateurs();

            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
        }

        // Remplir la ComboBox des rôles
        private void LoadRoles()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Admin");
       
            cmbRole.Items.Add("Employe");
            cmbRole.SelectedIndex = -1;
        }

        // Charger les utilisateurs
        private void LoadUtilisateurs()
        {
            var utilisateurs = _utilisateurDAO.GetAllUtilisateurs();
            dataGridUtilisateurs.DataSource = utilisateurs;

            if (dataGridUtilisateurs.Columns.Contains("MotDePasse"))
                dataGridUtilisateurs.Columns["MotDePasse"].Visible = false;
        }

        // AJOUTER
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNom.Text) || string.IsNullOrEmpty(txtPrenom.Text) ||
                string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text) ||
                cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = new UtilisateurModel
            {
                Nom = txtNom.Text,
                Prenom = txtPrenom.Text,
                Username = txtUsername.Text,
                MotDePasse = txtPassword.Text,
                Role = cmbRole.SelectedItem.ToString()
            };

            if (_utilisateurDAO.AddUtilisateur(user))
            {
                MessageBox.Show("Utilisateur ajouté avec succès !");
                LoadUtilisateurs();
                ClearFields();
            }
        }

        // MODIFIER
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dataGridUtilisateurs.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dataGridUtilisateurs.SelectedRows[0].Cells["Id"].Value);

            var user = new UtilisateurModel
            {
                Id = id,
                Nom = txtNom.Text,
                Prenom = txtPrenom.Text,
                Username = txtUsername.Text,
                MotDePasse = txtPassword.Text == "" ? null : txtPassword.Text,
                Role = cmbRole.SelectedItem.ToString()
            };

            if (_utilisateurDAO.UpdateUtilisateur(user))
            {
                MessageBox.Show("Utilisateur modifié !");
                LoadUtilisateurs();
                ClearFields();
            }
        }

        // SUPPRIMER
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dataGridUtilisateurs.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dataGridUtilisateurs.SelectedRows[0].Cells["Id"].Value);

            if (MessageBox.Show("Voulez-vous supprimer cet utilisateur ?",
                "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (_utilisateurDAO.DeleteUtilisateur(id))
                {
                    MessageBox.Show("Utilisateur supprimé !");
                    LoadUtilisateurs();
                    ClearFields();
                }
            }
        }

        // SELECTION D’UNE LIGNE = on remplit les champs
        private void dataGridUtilisateurs_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridUtilisateurs.SelectedRows.Count == 0)
            {
                ClearFields();
                btnModifier.Enabled = false;
                btnSupprimer.Enabled = false;
                return;
            }

            var row = dataGridUtilisateurs.SelectedRows[0];

            txtNom.Text = row.Cells["Nom"].Value.ToString();
            txtPrenom.Text = row.Cells["Prenom"].Value.ToString();
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtPassword.Text = "";

            // Rôle → correspondance insensible à la casse
            string role = row.Cells["Role"].Value.ToString();
            cmbRole.SelectedItem = cmbRole.Items.Cast<string>()
                .FirstOrDefault(r => r.ToLower() == role.ToLower());

            btnModifier.Enabled = true;
            btnSupprimer.Enabled = true;
        }

        // Réinitialise les champs
        private void ClearFields()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
        }
    }
}
