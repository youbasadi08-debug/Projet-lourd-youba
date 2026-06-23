namespace FleetManager.Views
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Panel menuPanel;

        private System.Windows.Forms.Button btnGestionVehicules;
        private System.Windows.Forms.Button btnGestionConsommation;
        private System.Windows.Forms.Button btnAjouterConsommation;
        private System.Windows.Forms.Button btnRapports;
        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnAjouterunRapport;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            topPanel = new Panel();
            lblWelcome = new Label();
            menuPanel = new Panel();
            btnAjouterunRapport = new Button();
            btnGestionVehicules = new Button();
            btnGestionConsommation = new Button();
            btnAjouterConsommation = new Button();
            btnRapports = new Button();
            btnManageUsers = new Button();
            topPanel.SuspendLayout();
            menuPanel.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(240, 240, 240);
            topPanel.Controls.Add(lblWelcome);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(900, 70);
            topPanel.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblWelcome.Location = new Point(0, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(900, 70);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Bienvenue";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // menuPanel
            // 
            menuPanel.AutoScroll = true;
            menuPanel.BackColor = Color.WhiteSmoke;
            menuPanel.Controls.Add(btnAjouterunRapport);
            menuPanel.Controls.Add(btnGestionVehicules);
            menuPanel.Controls.Add(btnGestionConsommation);
            menuPanel.Controls.Add(btnAjouterConsommation);
            menuPanel.Controls.Add(btnRapports);
            menuPanel.Controls.Add(btnManageUsers);
            menuPanel.Dock = DockStyle.Left;
            menuPanel.Location = new Point(0, 70);
            menuPanel.Name = "menuPanel";
            menuPanel.Size = new Size(286, 597);
            menuPanel.TabIndex = 0;
            menuPanel.Paint += menuPanel_Paint;
            // 
            // btnAjouterunRapport
            // 
            btnAjouterunRapport.BackColor = Color.FromArgb(230, 230, 230);
            btnAjouterunRapport.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAjouterunRapport.FlatStyle = FlatStyle.Flat;
            btnAjouterunRapport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAjouterunRapport.Location = new Point(12, 214);
            btnAjouterunRapport.Name = "btnAjouterunRapport";
            btnAjouterunRapport.Size = new Size(260, 45);
            btnAjouterunRapport.TabIndex = 5;
            btnAjouterunRapport.Text = "Nouveau Rapport";
            btnAjouterunRapport.TextAlign = ContentAlignment.MiddleLeft;
            btnAjouterunRapport.Padding = new Padding(14, 0, 6, 0);
            btnAjouterunRapport.UseVisualStyleBackColor = false;
            btnAjouterunRapport.Click += btnAjouterunRapport_Click;
            // 
            // btnGestionVehicules
            // 
            btnGestionVehicules.BackColor = Color.FromArgb(230, 230, 230);
            btnGestionVehicules.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnGestionVehicules.FlatStyle = FlatStyle.Flat;
            btnGestionVehicules.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGestionVehicules.Location = new Point(12, 82);
            btnGestionVehicules.Name = "btnGestionVehicules";
            btnGestionVehicules.Size = new Size(260, 45);
            btnGestionVehicules.TabIndex = 0;
            btnGestionVehicules.Text = "Gestion Vehicules";
            btnGestionVehicules.TextAlign = ContentAlignment.MiddleLeft;
            btnGestionVehicules.Padding = new Padding(14, 0, 6, 0);
            btnGestionVehicules.UseVisualStyleBackColor = false;
            btnGestionVehicules.Click += btnGestionVehicules_Click;
            // 
            // btnGestionConsommation
            // 
            btnGestionConsommation.BackColor = Color.FromArgb(230, 230, 230);
            btnGestionConsommation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnGestionConsommation.FlatStyle = FlatStyle.Flat;
            btnGestionConsommation.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGestionConsommation.Location = new Point(12, 16);
            btnGestionConsommation.Name = "btnGestionConsommation";
            btnGestionConsommation.Size = new Size(260, 45);
            btnGestionConsommation.TabIndex = 1;
            btnGestionConsommation.Text = "Gestion Consommations";
            btnGestionConsommation.TextAlign = ContentAlignment.MiddleLeft;
            btnGestionConsommation.Padding = new Padding(14, 0, 6, 0);
            btnGestionConsommation.UseVisualStyleBackColor = false;
            btnGestionConsommation.Click += btnGestionConsommation_Click;
            // 
            // btnAjouterConsommation
            // 
            btnAjouterConsommation.BackColor = Color.FromArgb(230, 230, 230);
            btnAjouterConsommation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAjouterConsommation.FlatStyle = FlatStyle.Flat;
            btnAjouterConsommation.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAjouterConsommation.Location = new Point(12, 148);
            btnAjouterConsommation.Name = "btnAjouterConsommation";
            btnAjouterConsommation.Size = new Size(260, 45);
            btnAjouterConsommation.TabIndex = 2;
            btnAjouterConsommation.Text = "Ajouter Consommation";
            btnAjouterConsommation.TextAlign = ContentAlignment.MiddleLeft;
            btnAjouterConsommation.Padding = new Padding(14, 0, 6, 0);
            btnAjouterConsommation.UseVisualStyleBackColor = false;
            btnAjouterConsommation.Click += btnAjouterConsommation_Click;
            // 
            // btnRapports
            // 
            btnRapports.BackColor = Color.FromArgb(230, 230, 230);
            btnRapports.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnRapports.FlatStyle = FlatStyle.Flat;
            btnRapports.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRapports.Location = new Point(12, 280);
            btnRapports.Name = "btnRapports";
            btnRapports.Size = new Size(260, 45);
            btnRapports.TabIndex = 3;
            btnRapports.Text = "Rapports";
            btnRapports.TextAlign = ContentAlignment.MiddleLeft;
            btnRapports.Padding = new Padding(14, 0, 6, 0);
            btnRapports.UseVisualStyleBackColor = false;
            btnRapports.Click += btnRapports_Click;
            // 
            // btnManageUsers
            // 
            btnManageUsers.BackColor = Color.FromArgb(230, 230, 230);
            btnManageUsers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnManageUsers.FlatStyle = FlatStyle.Flat;
            btnManageUsers.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnManageUsers.Location = new Point(12, 346);
            btnManageUsers.Name = "btnManageUsers";
            btnManageUsers.Size = new Size(260, 45);
            btnManageUsers.TabIndex = 4;
            btnManageUsers.Text = "Gestion Utilisateurs";
            btnManageUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnManageUsers.Padding = new Padding(14, 0, 6, 0);
            btnManageUsers.UseVisualStyleBackColor = false;
            btnManageUsers.Click += btnManageUsers_Click;
            // 
            // DashboardForm
            // 
            ClientSize = new Size(900, 667);
            Controls.Add(menuPanel);
            Controls.Add(topPanel);
            MinimumSize = new Size(1060, 706);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard Fleet Manager";
            FormClosed += DashboardForm_FormClosed;
            Load += DashboardForm_Load_1;
            topPanel.ResumeLayout(false);
            menuPanel.ResumeLayout(false);
            ResumeLayout(false);
        }


    }
}
