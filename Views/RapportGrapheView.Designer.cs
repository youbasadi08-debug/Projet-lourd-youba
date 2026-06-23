namespace FleetManager.Views
{
    partial class RapportGraphView
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Panel mainCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartData;
        private System.Windows.Forms.Button btnQuitter;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            this.sidePanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.mainCard = new System.Windows.Forms.Panel();
            this.chartData = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnQuitter = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.chartData)).BeginInit();
            this.SuspendLayout();

            // ------------------------------------------------------------------
            // ➤ SIDE PANEL (Shadow floating style)
            // ------------------------------------------------------------------
            this.sidePanel.BackColor = System.Drawing.Color.White;
            this.sidePanel.Location = new System.Drawing.Point(25, 40);
            this.sidePanel.Size = new System.Drawing.Size(210, 420);
            this.sidePanel.Padding = new System.Windows.Forms.Padding(10);

            // Simule une ombre portée
            this.sidePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Title
            this.lblTitle.Text = "Données\nConsommation";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.lblTitle.AutoSize = false;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Height = 90;

            this.sidePanel.Controls.Add(this.lblTitle);

            // ------------------------------------------------------------------
            // ➤ MAIN CARD (Floating panel with shadow)
            // ------------------------------------------------------------------
            this.mainCard.BackColor = System.Drawing.Color.White;
            this.mainCard.Location = new System.Drawing.Point(260, 40);
            this.mainCard.Size = new System.Drawing.Size(520, 420);
            this.mainCard.Padding = new System.Windows.Forms.Padding(20);

            this.mainCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // ------------------------------------------------------------------
            // ➤ CHART (Horizontal Bars)
            // ------------------------------------------------------------------
            this.chartData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartData.BackColor = System.Drawing.Color.White;

            // Pas de ChartArea ici → il sera généré dans ton .cs
            this.chartData.Name = "chartData";
            this.chartData.TabIndex = 0;

            this.mainCard.Controls.Add(this.chartData);

            // ------------------------------------------------------------------
            // ➤ BUTTON QUITTER (Floating style)
            // ------------------------------------------------------------------
            this.btnQuitter.Text = "Fermer";
            this.btnQuitter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnQuitter.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.btnQuitter.ForeColor = System.Drawing.Color.White;
            this.btnQuitter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitter.FlatAppearance.BorderSize = 0;
            this.btnQuitter.Size = new System.Drawing.Size(120, 40);
            this.btnQuitter.Location = new System.Drawing.Point(660, 470);
            

            // ------------------------------------------------------------------
            // ➤ FORM
            // ------------------------------------------------------------------
            this.ClientSize = new System.Drawing.Size(820, 530);

            // Dégradé léger (simple couleur)
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 250);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            this.Controls.Add(this.sidePanel);
            this.Controls.Add(this.mainCard);
            this.Controls.Add(this.btnQuitter);

            ((System.ComponentModel.ISupportInitialize)(this.chartData)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
