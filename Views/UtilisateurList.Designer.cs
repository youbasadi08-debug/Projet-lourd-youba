namespace FleetManager.Views
{
    partial class UtilisateurList
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;

        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;

        private System.Windows.Forms.DataGridView dataGridUtilisateurs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Code Designer
        private void InitializeComponent()
        {
            lblTitre = new Label();
            lblNom = new Label();
            txtNom = new TextBox();
            lblPrenom = new Label();
            txtPrenom = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            dataGridUtilisateurs = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridUtilisateurs).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTitre.Location = new Point(0, 10);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(980, 45);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Gestion des Utilisateurs";
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(40, 80);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(61, 25);
            lblNom.TabIndex = 1;
            lblNom.Text = "Nom :";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(40, 105);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(300, 31);
            txtNom.TabIndex = 2;
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Location = new Point(40, 155);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(83, 25);
            lblPrenom.TabIndex = 3;
            lblPrenom.Text = "Prénom :";
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(40, 180);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(300, 31);
            txtPrenom.TabIndex = 4;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(40, 230);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(157, 25);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "Nom d'utilisateur :";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(40, 255);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(300, 31);
            txtUsername.TabIndex = 6;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(40, 305);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(129, 25);
            lblPassword.TabIndex = 7;
            lblPassword.Text = "Mot de passe :";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(40, 330);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(300, 31);
            txtPassword.TabIndex = 8;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(40, 380);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(55, 25);
            lblRole.TabIndex = 9;
            lblRole.Text = "Rôle :";
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Location = new Point(40, 405);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(300, 33);
            cmbRole.TabIndex = 10;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.FromArgb(46, 204, 113);
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(40, 470);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(105, 45);
            btnAjouter.TabIndex = 11;
            btnAjouter.Text = "AJOUTER";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.FromArgb(52, 152, 219);
            btnModifier.FlatStyle = FlatStyle.Flat;
            btnModifier.ForeColor = Color.White;
            btnModifier.Location = new Point(151, 470);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(107, 45);
            btnModifier.TabIndex = 12;
            btnModifier.Text = "MODIFIER";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.FromArgb(231, 76, 60);
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Location = new Point(264, 470);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(117, 45);
            btnSupprimer.TabIndex = 13;
            btnSupprimer.Text = "SUPPRIMER";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // dataGridUtilisateurs
            // 
            dataGridUtilisateurs.ColumnHeadersHeight = 34;
            dataGridUtilisateurs.Location = new Point(420, 80);
            dataGridUtilisateurs.Name = "dataGridUtilisateurs";
            dataGridUtilisateurs.ReadOnly = true;
            dataGridUtilisateurs.RowHeadersWidth = 62;
            dataGridUtilisateurs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridUtilisateurs.Size = new Size(530, 450);
            dataGridUtilisateurs.TabIndex = 14;
            dataGridUtilisateurs.SelectionChanged += dataGridUtilisateurs_SelectionChanged;
            // 
            // UtilisateurList
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(980, 620);
            Controls.Add(lblTitre);
            Controls.Add(lblNom);
            Controls.Add(txtNom);
            Controls.Add(lblPrenom);
            Controls.Add(txtPrenom);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblRole);
            Controls.Add(cmbRole);
            Controls.Add(btnAjouter);
            Controls.Add(btnModifier);
            Controls.Add(btnSupprimer);
            Controls.Add(dataGridUtilisateurs);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "UtilisateurList";
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)dataGridUtilisateurs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
    }
}
