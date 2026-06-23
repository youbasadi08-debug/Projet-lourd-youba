namespace FleetManager.Views
{
    partial class VehiculeList
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridVehicules;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitre;

        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;

        // 🔥 NOUVEAUX CHAMPS :
        private System.Windows.Forms.TextBox txtMarque;
        private System.Windows.Forms.TextBox txtEnergie;
        private System.Windows.Forms.NumericUpDown numKmMax;
        private System.Windows.Forms.Button btnRechercher;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitre = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            dataGridVehicules = new DataGridView();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnClose = new Button();
            txtMarque = new TextBox();
            txtEnergie = new TextBox();
            numKmMax = new NumericUpDown();
            btnRechercher = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridVehicules).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKmMax).BeginInit();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblTitre.Location = new Point(12, 9);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(760, 40);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Gestion des Véhicules";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 52);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(100, 25);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Recherche :";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(104, 48);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(306, 31);
            txtSearch.TabIndex = 2;
            // 
            // dataGridVehicules
            // 
            dataGridVehicules.ColumnHeadersHeight = 34;
            dataGridVehicules.Location = new Point(12, 130);
            dataGridVehicules.Name = "dataGridVehicules";
            dataGridVehicules.RowHeadersWidth = 62;
            dataGridVehicules.Size = new Size(760, 300);
            dataGridVehicules.TabIndex = 7;
            dataGridVehicules.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(12, 450);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(120, 40);
            btnAjouter.TabIndex = 8;
            btnAjouter.Text = "AJOUTER";
            btnAjouter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(150, 450);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(120, 40);
            btnModifier.TabIndex = 9;
            btnModifier.Text = "MODIFIER";
            btnModifier.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(288, 450);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(120, 40);
            btnSupprimer.TabIndex = 10;
            btnSupprimer.Text = "SUPPRIMER";
            btnSupprimer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(652, 450);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 40);
            btnClose.TabIndex = 11;
            btnClose.Text = "FERMER";
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            // 
            // txtMarque
            // 
            txtMarque.Location = new Point(12, 90);
            txtMarque.Name = "txtMarque";
            txtMarque.PlaceholderText = "Marque";
            txtMarque.Size = new Size(180, 31);
            txtMarque.TabIndex = 3;
            // 
            // txtEnergie
            // 
            txtEnergie.Location = new Point(170, 90);
            txtEnergie.Name = "txtEnergie";
            txtEnergie.PlaceholderText = "Énergie";
            txtEnergie.Size = new Size(180, 31);
            txtEnergie.TabIndex = 4;
            // 
            // numKmMax
            // 
            numKmMax.Location = new Point(358, 90);
            numKmMax.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numKmMax.Name = "numKmMax";
            numKmMax.Size = new Size(150, 31);
            numKmMax.TabIndex = 5;
            // 
            // btnRechercher
            // 
            btnRechercher.Location = new Point(516, 90);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(140, 34);
            btnRechercher.TabIndex = 6;
            btnRechercher.Text = "Rechercher";
            // 
            // VehiculeList
            // 
            ClientSize = new Size(784, 511);
            Controls.Add(lblTitre);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(txtMarque);
            Controls.Add(txtEnergie);
            Controls.Add(numKmMax);
            Controls.Add(btnRechercher);
            Controls.Add(dataGridVehicules);
            Controls.Add(btnAjouter);
            Controls.Add(btnModifier);
            Controls.Add(btnSupprimer);
            Controls.Add(btnClose);
            MinimumSize = new Size(860, 560);
            Name = "VehiculeList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Véhicules";
            ((System.ComponentModel.ISupportInitialize)dataGridVehicules).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKmMax).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
