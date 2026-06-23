namespace FleetManager.Views
{
    partial class ConsommationList
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridView dataGridConsommations;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.topPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.dataGridConsommations = new System.Windows.Forms.DataGridView();

            this.topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridConsommations)).BeginInit();
            this.SuspendLayout();

            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.topPanel.Controls.Add(this.lblTitle);
            this.topPanel.Controls.Add(this.btnAdd);
            this.topPanel.Controls.Add(this.btnClose);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Height = 70;
            this.topPanel.Name = "topPanel";

            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Size = new System.Drawing.Size(400, 40);
            this.lblTitle.Text = "Liste des consommations";

            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(484, 20);
            this.btnAdd.Size = new System.Drawing.Size(120, 35);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "+ Ajouter";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(200, 40, 40);
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(616, 20);
            this.btnClose.Size = new System.Drawing.Size(120, 35);
            this.btnClose.Name = "btnClose";
            this.btnClose.Text = "Fermer";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // 
            // dataGridConsommations
            // 
            this.dataGridConsommations.AllowUserToAddRows = false;
            this.dataGridConsommations.AllowUserToDeleteRows = false;
            this.dataGridConsommations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridConsommations.BackgroundColor = System.Drawing.Color.White;
            this.dataGridConsommations.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridConsommations.Location = new System.Drawing.Point(20, 90);
            this.dataGridConsommations.Name = "dataGridConsommations";
            this.dataGridConsommations.ReadOnly = true;
            this.dataGridConsommations.RowHeadersVisible = false;
            this.dataGridConsommations.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridConsommations.Size = new System.Drawing.Size(716, 390);
            this.dataGridConsommations.TabIndex = 10;
            this.dataGridConsommations.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;

            // 
            // ConsommationList
            // 
            this.ClientSize = new System.Drawing.Size(760, 500);
            this.Controls.Add(this.dataGridConsommations);
            this.Controls.Add(this.topPanel);
            this.MinimumSize = new System.Drawing.Size(776, 539);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "ConsommationList";
            this.Text = "Gestion des consommations";

            this.topPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridConsommations)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
