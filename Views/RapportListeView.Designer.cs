// Designer complet modernisé pour RapportListeView
// Coller ce code dans RapportListeView.Designer.cs

using System;
using System.Windows.Forms;

namespace FleetManager.Views
{
    partial class RapportListeView
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private GroupBox groupBoxFiltres;
        private Label label1;
        private ComboBox comboVehicules;
        private Label label2;
        private DateTimePicker dateDebut;
        private Label label3;
        private DateTimePicker dateFin;
        private Button btnFiltrer;
        private DataGridView dataRapports;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBoxFiltres = new System.Windows.Forms.GroupBox();
            this.btnFiltrer = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.dateFin = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dateDebut = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.comboVehicules = new System.Windows.Forms.ComboBox();
            this.dataRapports = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.groupBoxFiltres.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataRapports)).BeginInit();
            this.SuspendLayout();

            // ==== HEADER ====
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(32, 43, 55);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 70;

            this.lblTitle.Text = "📊 Liste des rapports";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Dock = DockStyle.Left;
            this.lblTitle.Padding = new Padding(15, 15, 0, 0);

            // ==== GROUPE : FILTRES ====
            this.groupBoxFiltres.Text = "Filtres";
            this.groupBoxFiltres.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.groupBoxFiltres.Location = new System.Drawing.Point(20, 85);
            this.groupBoxFiltres.Size = new System.Drawing.Size(760, 120);

            this.label1.Text = "Véhicule :";
            this.label1.Location = new System.Drawing.Point(20, 30);

            this.comboVehicules.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboVehicules.Location = new System.Drawing.Point(120, 27);
            this.comboVehicules.Width = 180;

            this.label2.Text = "Date début :";
            this.label2.Location = new System.Drawing.Point(330, 30);

            this.dateDebut.Format = DateTimePickerFormat.Short;
            this.dateDebut.Location = new System.Drawing.Point(420, 27);

            this.label3.Text = "Date fin :";
            this.label3.Location = new System.Drawing.Point(330, 70);

            this.dateFin.Format = DateTimePickerFormat.Short;
            this.dateFin.Location = new System.Drawing.Point(420, 67);

            this.btnFiltrer.Text = "Filtrer";
            this.btnFiltrer.BackColor = System.Drawing.Color.FromArgb(46, 134, 193);
            this.btnFiltrer.ForeColor = System.Drawing.Color.White;
            this.btnFiltrer.FlatStyle = FlatStyle.Flat;
            this.btnFiltrer.Location = new System.Drawing.Point(620, 45);
            this.btnFiltrer.Size = new System.Drawing.Size(110, 35);
            this.btnFiltrer.Click += new EventHandler(this.btnFiltrer_Click);

            this.groupBoxFiltres.Controls.Add(this.label1);
            this.groupBoxFiltres.Controls.Add(this.comboVehicules);
            this.groupBoxFiltres.Controls.Add(this.label2);
            this.groupBoxFiltres.Controls.Add(this.dateDebut);
            this.groupBoxFiltres.Controls.Add(this.label3);
            this.groupBoxFiltres.Controls.Add(this.dateFin);
            this.groupBoxFiltres.Controls.Add(this.btnFiltrer);

            // ==== TABLEAU ====
            this.dataRapports.Location = new System.Drawing.Point(20, 220);
            this.dataRapports.Size = new System.Drawing.Size(760, 330);
            this.dataRapports.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataRapports.ReadOnly = true;
            this.dataRapports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataRapports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataRapports.CellDoubleClick += new DataGridViewCellEventHandler(this.dataRapports_CellDoubleClick);

            // ==== BOUTON QUITTER ====
            this.btnClose.Text = "Quitter";
            this.btnClose.BackColor = System.Drawing.Color.Firebrick;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(650, 560);
            this.btnClose.Size = new System.Drawing.Size(130, 40);
            this.btnClose.Click += new EventHandler(this.btnClose_Click);

            // ==== FORM ====
            this.ClientSize = new System.Drawing.Size(800, 620);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.groupBoxFiltres);
            this.Controls.Add(this.dataRapports);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Liste des rapports";

            this.panelHeader.ResumeLayout(false);
            this.groupBoxFiltres.ResumeLayout(false);
            this.groupBoxFiltres.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataRapports)).EndInit();
            this.ResumeLayout(false);
        }
    }
}