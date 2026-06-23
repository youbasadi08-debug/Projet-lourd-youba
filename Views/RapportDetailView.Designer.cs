namespace FleetManager.Views
{
    partial class RapportDetailView
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Label lblTitre;
        private Button btnFermer;

        private Label lblVehicule;
        private ComboBox cbVehicules;

        private Label lblResultat;
        private RichTextBox txtRapport;

        private Button btnValider;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitre = new Label();
            btnFermer = new Button();
            lblVehicule = new Label();
            cbVehicules = new ComboBox();
            lblResultat = new Label();
            txtRapport = new RichTextBox();
            btnValider = new Button();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(25, 25, 35);
            panelHeader.Controls.Add(lblTitre);
            panelHeader.Controls.Add(btnFermer);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(15);
            panelHeader.Size = new Size(613, 70);
            panelHeader.TabIndex = 0;
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI Semibold", 20F);
            lblTitre.ForeColor = Color.White;
            lblTitre.Location = new Point(15, 15);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(426, 54);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Création d'un Rapport";
            // 
            // btnFermer
            // 
            btnFermer.BackColor = Color.Transparent;
            btnFermer.Cursor = Cursors.Hand;
            btnFermer.FlatAppearance.BorderSize = 0;
            btnFermer.FlatStyle = FlatStyle.Flat;
            btnFermer.Font = new Font("Segoe UI", 16F);
            btnFermer.ForeColor = Color.White;
            btnFermer.Location = new Point(570, 10);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(50, 50);
            btnFermer.TabIndex = 1;
            btnFermer.Text = "✕";
            btnFermer.UseVisualStyleBackColor = false;
            btnFermer.Click += btnClose_Click;
            // 
            // lblVehicule
            // 
            lblVehicule.AutoSize = true;
            lblVehicule.Font = new Font("Segoe UI", 12F);
            lblVehicule.ForeColor = Color.White;
            lblVehicule.Location = new Point(30, 100);
            lblVehicule.Name = "lblVehicule";
            lblVehicule.Size = new Size(255, 32);
            lblVehicule.TabIndex = 1;
            lblVehicule.Text = "Sélection du véhicule :";
            // 
            // cbVehicules
            // 
            cbVehicules.BackColor = Color.FromArgb(30, 30, 40);
            cbVehicules.DropDownStyle = ComboBoxStyle.DropDownList;
            cbVehicules.FlatStyle = FlatStyle.Flat;
            cbVehicules.Font = new Font("Segoe UI", 11F);
            cbVehicules.ForeColor = Color.White;
            cbVehicules.Location = new Point(35, 135);
            cbVehicules.Name = "cbVehicules";
            cbVehicules.Size = new Size(560, 38);
            cbVehicules.TabIndex = 2;
            // 
            // lblResultat
            // 
            lblResultat.AutoSize = true;
            lblResultat.Font = new Font("Segoe UI", 12F);
            lblResultat.ForeColor = Color.White;
            lblResultat.Location = new Point(30, 190);
            lblResultat.Name = "lblResultat";
            lblResultat.Size = new Size(230, 32);
            lblResultat.TabIndex = 3;
            lblResultat.Text = "Résultat du rapport :";
            // 
            // txtRapport
            // 
            txtRapport.BackColor = Color.FromArgb(30, 30, 40);
            txtRapport.BorderStyle = BorderStyle.None;
            txtRapport.Font = new Font("Segoe UI", 11F);
            txtRapport.ForeColor = Color.White;
            txtRapport.Location = new Point(35, 225);
            txtRapport.Name = "txtRapport";
            txtRapport.Size = new Size(560, 190);
            txtRapport.TabIndex = 4;
            txtRapport.Text = "";
            // 
            // btnValider
            // 
            btnValider.BackColor = Color.FromArgb(80, 0, 150);
            btnValider.Cursor = Cursors.Hand;
            btnValider.FlatAppearance.BorderSize = 0;
            btnValider.FlatStyle = FlatStyle.Flat;
            btnValider.Font = new Font("Segoe UI Semibold", 14F);
            btnValider.ForeColor = Color.White;
            btnValider.Location = new Point(35, 430);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(560, 50);
            btnValider.TabIndex = 5;
            btnValider.Text = "VALIDER LE RAPPORT";
            btnValider.UseVisualStyleBackColor = false;
            btnValider.Click += btnSave_Click;
            // 
            // RapportDetailView
            // 
            BackColor = Color.FromArgb(15, 15, 20);
            ClientSize = new Size(613, 520);
            Controls.Add(panelHeader);
            Controls.Add(lblVehicule);
            Controls.Add(cbVehicules);
            Controls.Add(lblResultat);
            Controls.Add(txtRapport);
            Controls.Add(btnValider);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RapportDetailView";
            StartPosition = FormStartPosition.CenterScreen;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
