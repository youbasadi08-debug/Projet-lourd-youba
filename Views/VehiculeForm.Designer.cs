namespace FleetManager.Views
{
    partial class VehiculeForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitre;

        private System.Windows.Forms.Label lblImmatriculation;
        private System.Windows.Forms.TextBox txtImmatriculation;

        private System.Windows.Forms.Label lblMarque;
        private System.Windows.Forms.TextBox txtMarque;

        private System.Windows.Forms.Label lblModele;
        private System.Windows.Forms.TextBox txtModele;

        private System.Windows.Forms.Label lblKilometrage;
        private System.Windows.Forms.TextBox txtKilometrage;

        private System.Windows.Forms.Label lblDateAchat;
        private System.Windows.Forms.DateTimePicker dateAchat;

        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.Button btnAnnuler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Code généré par le concepteur

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.lblTitre = new System.Windows.Forms.Label();
            this.lblImmatriculation = new System.Windows.Forms.Label();
            this.txtImmatriculation = new System.Windows.Forms.TextBox();
            this.lblMarque = new System.Windows.Forms.Label();
            this.txtMarque = new System.Windows.Forms.TextBox();
            this.lblModele = new System.Windows.Forms.Label();
            this.txtModele = new System.Windows.Forms.TextBox();
            this.lblKilometrage = new System.Windows.Forms.Label();
            this.txtKilometrage = new System.Windows.Forms.TextBox();
            this.lblDateAchat = new System.Windows.Forms.Label();
            this.dateAchat = new System.Windows.Forms.DateTimePicker();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // 
            // VehiculeForm (Form)
            // 
            this.ClientSize = new System.Drawing.Size(520, 560);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitre.Location = new System.Drawing.Point(0, 10);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(520, 50);
            this.lblTitre.Text = "Ajouter un véhicule";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Immatriculation
            this.lblImmatriculation.AutoSize = true;
            this.lblImmatriculation.Location = new System.Drawing.Point(40, 80);
            this.lblImmatriculation.Text = "Immatriculation :";

            this.txtImmatriculation.Location = new System.Drawing.Point(40, 105);
            this.txtImmatriculation.Size = new System.Drawing.Size(430, 30);
            this.txtImmatriculation.Name = "txtImmatriculation";
            this.txtImmatriculation.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            // Marque
            this.lblMarque.AutoSize = true;
            this.lblMarque.Location = new System.Drawing.Point(40, 155);
            this.lblMarque.Text = "Marque :";

            this.txtMarque.Location = new System.Drawing.Point(40, 180);
            this.txtMarque.Size = new System.Drawing.Size(430, 30);
            this.txtMarque.Name = "txtMarque";
            this.txtMarque.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            // Modele
            this.lblModele.AutoSize = true;
            this.lblModele.Location = new System.Drawing.Point(40, 230);
            this.lblModele.Text = "Modèle :";

            this.txtModele.Location = new System.Drawing.Point(40, 255);
            this.txtModele.Size = new System.Drawing.Size(430, 30);
            this.txtModele.Name = "txtModele";
            this.txtModele.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            // Kilometrage
            this.lblKilometrage.AutoSize = true;
            this.lblKilometrage.Location = new System.Drawing.Point(40, 305);
            this.lblKilometrage.Text = "Kilométrage :";

            this.txtKilometrage.Location = new System.Drawing.Point(40, 330);
            this.txtKilometrage.Size = new System.Drawing.Size(430, 30);
            this.txtKilometrage.Name = "txtKilometrage";
            this.txtKilometrage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            // Date achat
            this.lblDateAchat.AutoSize = true;
            this.lblDateAchat.Location = new System.Drawing.Point(40, 380);
            this.lblDateAchat.Text = "Date d'achat :";

            this.dateAchat.Location = new System.Drawing.Point(40, 405);
            this.dateAchat.Size = new System.Drawing.Size(430, 30);
            this.dateAchat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateAchat.Name = "dateAchat";
            this.dateAchat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            // Btn Valider
            this.btnValider.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnValider.ForeColor = System.Drawing.Color.White;
            this.btnValider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValider.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnValider.Location = new System.Drawing.Point(70, 470);
            this.btnValider.Size = new System.Drawing.Size(160, 45);
            this.btnValider.Text = "VALIDER";
            this.btnValider.UseVisualStyleBackColor = false;
            this.btnValider.Name = "btnValider";
            this.btnValider.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            // ATTACHEMENT DE L'ÉVÉNEMENT
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);

            // Btn Annuler
            this.btnAnnuler.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnAnnuler.ForeColor = System.Drawing.Color.White;
            this.btnAnnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnnuler.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnAnnuler.Location = new System.Drawing.Point(285, 470);
            this.btnAnnuler.Size = new System.Drawing.Size(160, 45);
            this.btnAnnuler.Text = "ANNULER";
            this.btnAnnuler.UseVisualStyleBackColor = false;
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);

            // Set Accept/Cancel buttons for convenience (Enter/Echap)
            this.AcceptButton = this.btnValider;
            this.CancelButton = this.btnAnnuler;

            // Ajout des contrôles
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.lblImmatriculation);
            this.Controls.Add(this.txtImmatriculation);
            this.Controls.Add(this.lblMarque);
            this.Controls.Add(this.txtMarque);
            this.Controls.Add(this.lblModele);
            this.Controls.Add(this.txtModele);
            this.Controls.Add(this.lblKilometrage);
            this.Controls.Add(this.txtKilometrage);
            this.Controls.Add(this.lblDateAchat);
            this.Controls.Add(this.dateAchat);
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.btnAnnuler);
            this.MinimumSize = new System.Drawing.Size(536, 599);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
