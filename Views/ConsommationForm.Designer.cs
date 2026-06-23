namespace FleetManager.Views
{
    partial class ConsommationForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.ComboBox cbVehicule;
        private System.Windows.Forms.ComboBox cbTypeCarburant;

        private System.Windows.Forms.Label lblVehicule;
        private System.Windows.Forms.Label lblTypeCarburant;

        private System.Windows.Forms.Label lblQuantite;
        private System.Windows.Forms.TextBox txtQuantite;

        private System.Windows.Forms.Label lblCout;
        private System.Windows.Forms.TextBox txtCout;

        private System.Windows.Forms.Label lblAssurance;
        private System.Windows.Forms.TextBox txtAssurance;
        private System.Windows.Forms.Label lblEntretien;
        private System.Windows.Forms.TextBox txtEntretien;
        private System.Windows.Forms.Label lblPeage;
        private System.Windows.Forms.TextBox txtPeage;

        private System.Windows.Forms.Label lblKilometrage;
        private System.Windows.Forms.TextBox txtKilometrage;

        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtDate;

        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.RichTextBox txtNotes;

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Code généré par le concepteur

        private void InitializeComponent()
        {
            lblTitre = new System.Windows.Forms.Label();
            cbVehicule = new System.Windows.Forms.ComboBox();
            cbTypeCarburant = new System.Windows.Forms.ComboBox();
            lblVehicule = new System.Windows.Forms.Label();
            lblTypeCarburant = new System.Windows.Forms.Label();
            lblQuantite = new System.Windows.Forms.Label();
            txtQuantite = new System.Windows.Forms.TextBox();
            lblCout = new System.Windows.Forms.Label();
            txtCout = new System.Windows.Forms.TextBox();
            lblAssurance = new System.Windows.Forms.Label();
            txtAssurance = new System.Windows.Forms.TextBox();
            lblEntretien = new System.Windows.Forms.Label();
            txtEntretien = new System.Windows.Forms.TextBox();
            lblPeage = new System.Windows.Forms.Label();
            txtPeage = new System.Windows.Forms.TextBox();
            lblKilometrage = new System.Windows.Forms.Label();
            txtKilometrage = new System.Windows.Forms.TextBox();
            lblDate = new System.Windows.Forms.Label();
            dtDate = new System.Windows.Forms.DateTimePicker();
            lblNotes = new System.Windows.Forms.Label();
            txtNotes = new System.Windows.Forms.RichTextBox();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            lblTitre.Location = new System.Drawing.Point(0, 10);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new System.Drawing.Size(600, 50);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Ajouter une consommation";
            lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbVehicule
            // 
            cbVehicule.Location = new System.Drawing.Point(40, 105);
            cbVehicule.Name = "cbVehicule";
            cbVehicule.Size = new System.Drawing.Size(500, 33);
            cbVehicule.TabIndex = 3;
            cbVehicule.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // cbTypeCarburant
            // 
            cbTypeCarburant.Location = new System.Drawing.Point(40, 180);
            cbTypeCarburant.Name = "cbTypeCarburant";
            cbTypeCarburant.Size = new System.Drawing.Size(500, 33);
            cbTypeCarburant.TabIndex = 5;
            cbTypeCarburant.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // lblVehicule
            // 
            lblVehicule.AutoSize = true;
            lblVehicule.Location = new System.Drawing.Point(40, 80);
            lblVehicule.Name = "lblVehicule";
            lblVehicule.Size = new System.Drawing.Size(85, 25);
            lblVehicule.TabIndex = 2;
            lblVehicule.Text = "Véhicule :";
            // 
            // lblTypeCarburant
            // 
            lblTypeCarburant.AutoSize = true;
            lblTypeCarburant.Location = new System.Drawing.Point(40, 155);
            lblTypeCarburant.Name = "lblTypeCarburant";
            lblTypeCarburant.Size = new System.Drawing.Size(163, 25);
            lblTypeCarburant.TabIndex = 4;
            lblTypeCarburant.Text = "Type de carburant :";
            // 
            // lblQuantite
            // 
            lblQuantite.AutoSize = true;
            lblQuantite.Location = new System.Drawing.Point(40, 230);
            lblQuantite.Name = "lblQuantite";
            lblQuantite.Size = new System.Drawing.Size(112, 25);
            lblQuantite.TabIndex = 6;
            lblQuantite.Text = "Quantité (L) :";
            // 
            // txtQuantite
            // 
            txtQuantite.Location = new System.Drawing.Point(40, 255);
            txtQuantite.Name = "txtQuantite";
            txtQuantite.Size = new System.Drawing.Size(220, 31);
            txtQuantite.TabIndex = 7;
            // 
            // lblCout
            // 
            lblCout.AutoSize = true;
            lblCout.Location = new System.Drawing.Point(320, 230);
            lblCout.Name = "lblCout";
            lblCout.Size = new System.Drawing.Size(84, 25);
            lblCout.TabIndex = 8;
            lblCout.Text = "Coût (€) :";
            // 
            // txtCout
            // 
            txtCout.Location = new System.Drawing.Point(320, 255);
            txtCout.Name = "txtCout";
            txtCout.Size = new System.Drawing.Size(220, 31);
            txtCout.TabIndex = 9;
            // 
            // lblAssurance
            // 
            lblAssurance.AutoSize = true;
            lblAssurance.Location = new System.Drawing.Point(40, 302);
            lblAssurance.Name = "lblAssurance";
            lblAssurance.Size = new System.Drawing.Size(101, 25);
            lblAssurance.TabIndex = 10;
            lblAssurance.Text = "Assurance :";
            // 
            // txtAssurance
            // 
            txtAssurance.Location = new System.Drawing.Point(40, 330);
            txtAssurance.Name = "txtAssurance";
            txtAssurance.Size = new System.Drawing.Size(220, 31);
            txtAssurance.TabIndex = 11;
            // 
            // lblEntretien
            // 
            lblEntretien.AutoSize = true;
            lblEntretien.Location = new System.Drawing.Point(320, 302);
            lblEntretien.Name = "lblEntretien";
            lblEntretien.Size = new System.Drawing.Size(89, 25);
            lblEntretien.TabIndex = 12;
            lblEntretien.Text = "Entretien :";
            // 
            // txtEntretien
            // 
            txtEntretien.Location = new System.Drawing.Point(320, 330);
            txtEntretien.Name = "txtEntretien";
            txtEntretien.Size = new System.Drawing.Size(220, 31);
            txtEntretien.TabIndex = 13;
            // 
            // lblPeage
            // 
            lblPeage.AutoSize = true;
            lblPeage.Location = new System.Drawing.Point(40, 377);
            lblPeage.Name = "lblPeage";
            lblPeage.Size = new System.Drawing.Size(67, 25);
            lblPeage.TabIndex = 14;
            lblPeage.Text = "Péage :";
            // 
            // txtPeage
            // 
            txtPeage.Location = new System.Drawing.Point(40, 405);
            txtPeage.Name = "txtPeage";
            txtPeage.Size = new System.Drawing.Size(500, 31);
            txtPeage.TabIndex = 15;
            txtPeage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // lblKilometrage
            // 
            lblKilometrage.AutoSize = true;
            lblKilometrage.Location = new System.Drawing.Point(40, 452);
            lblKilometrage.Name = "lblKilometrage";
            lblKilometrage.Size = new System.Drawing.Size(116, 25);
            lblKilometrage.TabIndex = 16;
            lblKilometrage.Text = "Kilométrage :";
            // 
            // txtKilometrage
            // 
            txtKilometrage.Location = new System.Drawing.Point(40, 480);
            txtKilometrage.Name = "txtKilometrage";
            txtKilometrage.Size = new System.Drawing.Size(500, 31);
            txtKilometrage.TabIndex = 17;
            txtKilometrage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new System.Drawing.Point(40, 527);
            lblDate.Name = "lblDate";
            lblDate.Size = new System.Drawing.Size(58, 25);
            lblDate.TabIndex = 18;
            lblDate.Text = "Date :";
            // 
            // dtDate
            // 
            dtDate.Location = new System.Drawing.Point(40, 555);
            dtDate.Name = "dtDate";
            dtDate.Size = new System.Drawing.Size(500, 31);
            dtDate.TabIndex = 19;
            dtDate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new System.Drawing.Point(40, 605);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new System.Drawing.Size(68, 25);
            lblNotes.TabIndex = 20;
            lblNotes.Text = "Notes :";
            // 
            // txtNotes
            // 
            txtNotes.Location = new System.Drawing.Point(40, 633);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new System.Drawing.Size(500, 80);
            txtNotes.TabIndex = 21;
            txtNotes.Text = "";
            txtNotes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // btnSave
            // 
            btnSave.BackColor = System.Drawing.Color.ForestGreen;
            btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(40, 739);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(200, 45);
            btnSave.TabIndex = 22;
            btnSave.Text = "ENREGISTRER";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += new System.EventHandler(this.btnSave_Click);
            btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = System.Drawing.Color.Firebrick;
            btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.Location = new System.Drawing.Point(340, 739);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(200, 45);
            btnCancel.TabIndex = 23;
            btnCancel.Text = "ANNULER";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            // 
            // btnClose
            // 
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnClose.ForeColor = System.Drawing.Color.Firebrick;
            btnClose.Location = new System.Drawing.Point(550, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(40, 35);
            btnClose.TabIndex = 1;
            btnClose.Text = "X";
            btnClose.Click += new System.EventHandler(this.btnClose_Click);
            btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            // 
            // ConsommationForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(600, 820);
            this.Controls.Add(lblTitre);
            this.Controls.Add(btnClose);
            this.Controls.Add(lblVehicule);
            this.Controls.Add(cbVehicule);
            this.Controls.Add(lblTypeCarburant);
            this.Controls.Add(cbTypeCarburant);
            this.Controls.Add(lblQuantite);
            this.Controls.Add(txtQuantite);
            this.Controls.Add(lblCout);
            this.Controls.Add(txtCout);
            this.Controls.Add(lblAssurance);
            this.Controls.Add(txtAssurance);
            this.Controls.Add(lblEntretien);
            this.Controls.Add(txtEntretien);
            this.Controls.Add(lblPeage);
            this.Controls.Add(txtPeage);
            this.Controls.Add(lblKilometrage);
            this.Controls.Add(txtKilometrage);
            this.Controls.Add(lblDate);
            this.Controls.Add(dtDate);
            this.Controls.Add(lblNotes);
            this.Controls.Add(txtNotes);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
            this.MinimumSize = new System.Drawing.Size(616, 859);
            this.Name = "ConsommationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
