using FleetManager.DAO;
using FleetManager.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FleetManager.Views
{
    public partial class LoginForm : Form
    {
        private readonly UtilisateurDAO _utilisateurDAO = new UtilisateurDAO();

        public LoginForm()
        {
            InitializeComponent();
            ApplyDarkStyle(); // ⭐ ACTIVE LE MODE DARK
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(identifiant.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Veuillez entrer le nom d'utilisateur et le mot de passe.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UtilisateurModel authenticatedUser = _utilisateurDAO.Authenticate(identifiant.Text, txtPassword.Text);

            if (authenticatedUser != null)
            {
                Session.UtilisateurConnecte = authenticatedUser;

                MessageBox.Show($"Connexion réussie ! Bienvenue, {authenticatedUser.Prenom}.",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                new DashboardForm().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.",
                    "Échec", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
            }
        }

        // ------------------------ DESIGNER ------------------------

        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private TextBox identifiant;
        private TextBox txtPassword;
        private Button btnLogin;
        private Panel panelContainer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelContainer = new Panel();
            this.lblTitle = new Label();
            this.identifiant = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();

            panelContainer.SuspendLayout();
            SuspendLayout();

            // Panel
            panelContainer.Controls.Add(lblTitle);
            panelContainer.Controls.Add(identifiant);
            panelContainer.Controls.Add(txtPassword);
            panelContainer.Controls.Add(btnLogin);
            panelContainer.Location = new Point(25, 25);
            panelContainer.Size = new Size(350, 320);
            panelContainer.BackColor = Color.FromArgb(40, 40, 45);

            // Title
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Text = "Fleet Manager";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Height = 70;

            // Username
            identifiant.Location = new Point(30, 110);
            identifiant.Size = new Size(290, 35);
            identifiant.Font = new Font("Segoe UI", 11F);
            identifiant.PlaceholderText = "Nom d'utilisateur";

            // Password
            txtPassword.Location = new Point(30, 165);
            txtPassword.Size = new Size(290, 35);
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.PlaceholderText = "Mot de passe";
            txtPassword.UseSystemPasswordChar = true;

            // Button Login
            btnLogin.Location = new Point(30, 225);
            btnLogin.Size = new Size(290, 40);
            btnLogin.Text = "Connexion";
            btnLogin.Click += btnLogin_Click;

            // Form
            this.ClientSize = new Size(400, 380);
            this.Controls.Add(panelContainer);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Text = "Connexion";

            panelContainer.ResumeLayout(false);
            panelContainer.PerformLayout();
            ResumeLayout(false);
        }

        // ------------------------ MODE DARK ------------------------

        private void ApplyDarkStyle()
        {
            try
            {
                this.BackColor = Color.FromArgb(20, 20, 25);

                if (panelContainer != null)
                {
                    panelContainer.BackColor = Color.FromArgb(35, 35, 40);
                    panelContainer.Padding = new Padding(20);
                }

                if (lblTitle != null)
                {
                    lblTitle.ForeColor = Color.White;
                }

                if (identifiant != null)
                {
                    identifiant.BackColor = Color.FromArgb(55, 55, 60);
                    identifiant.ForeColor = Color.White;
                    identifiant.BorderStyle = BorderStyle.FixedSingle;
                }

                if (txtPassword != null)
                {
                    txtPassword.BackColor = Color.FromArgb(55, 55, 60);
                    txtPassword.ForeColor = Color.White;
                    txtPassword.BorderStyle = BorderStyle.FixedSingle;
                }

                if (btnLogin != null)
                {
                    btnLogin.BackColor = Color.FromArgb(0, 120, 255);
                    btnLogin.ForeColor = Color.White;
                    btnLogin.FlatStyle = FlatStyle.Flat;
                    btnLogin.FlatAppearance.BorderSize = 0;
                    btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    btnLogin.Cursor = Cursors.Hand;
                }
            }
            catch { }
        }
    }
}
