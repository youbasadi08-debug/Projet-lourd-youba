using FleetManager.DAO;
using FleetManager.Models;
using System;
using System.Drawing;
using System.Windows.Forms;
// Namespace requis pour le contrôle Chart
using System.Windows.Forms.DataVisualization.Charting;

namespace FleetManager.Views
{
    public partial class RapportGraphView : Form
    {
        private readonly ConsommationDAO _dao = new ConsommationDAO();
        private ConsommationModel _cons;

        /// <summary>
        /// Initialise la vue graphique pour une consommation spécifique.
        /// </summary>
        /// <param name="idCons">L'ID de l'entrée de consommation à visualiser.</param>
        public RapportGraphView(int idCons)
        {
            InitializeComponent();

            // 1. Récupération des données au chargement
            _cons = _dao.GetById(idCons);

            // 2. Initialisation du graphique
            ConfigureAndLoadChart();
        }

        private void ConfigureAndLoadChart()
        {
            if (_cons == null)
            {
                MessageBox.Show("Impossible de charger les données de consommation.", "Erreur de Données", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Définir le titre du formulaire
            this.Text = $"Rapport Graphique - Conso ID: {_cons.Id} | Véhicule ID: {_cons.IdVehicule}";

            // --- Configuration du contrôle Chart (assurez-vous d'avoir un contrôle 'chartData' dans le designer) ---

            // Nettoyer les anciennes données et zones
            chartData.Series.Clear();
            chartData.ChartAreas.Clear();

            // Créer une zone de graphique
            ChartArea chartArea = new ChartArea("ConsommationMetrics");
            chartData.ChartAreas.Add(chartArea);

            // Créer la série de données (type colonnes/barres)
            Series series = new Series("Mesures")
            {
                ChartType = SeriesChartType.Column,
                IsVisibleInLegend = false,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };

            // Assurez-vous que les axes sont définis correctement
            chartArea.AxisY.Title = "Valeur / Quantité";
            chartArea.AxisX.Title = "Métriques Clés";
            chartArea.AxisY.Minimum = 0;

            // Définition des points de données
            // NOTE: L'échelle de Kilométrage doit être beaucoup plus grande, ce qui rend la comparaison directe 
            // avec le Coût/Quantité trompeuse. Ici, je mets les valeurs brutes.

            series.Points.AddXY("Kilométrage Initial", _cons.KilometrageInitial);
            series.Points[0].Label = $"{_cons.KilometrageInitial} km";
            series.Points[0].Color = Color.LightBlue;

            series.Points.AddXY("Kilométrage Relevé", _cons.KilometrageRelever);
            series.Points[1].Label = $"{_cons.KilometrageRelever} km";
            series.Points[1].Color = Color.DodgerBlue;

            series.Points.AddXY("Carburant Consommé", (double)_cons.QuantiteCarburant);
            series.Points[2].Label = $"{_cons.QuantiteCarburant:N2} L";
            series.Points[2].Color = Color.Orange;

            series.Points.AddXY("Coût Total", (double)_cons.Cout);
            series.Points[3].Label = $"{_cons.Cout:N2} €";
            series.Points[3].Color = Color.Firebrick;

            // Ajout de la série au graphique
            chartData.Series.Add(series);

            // Titre du graphique

        }

        private void chartData_Click(object sender, EventArgs e)
        {

        }

        // Le gestionnaire d'événements Paint n'est plus nécessaire car nous utilisons le contrôle Chart.
        // private void RapportGraphView_Paint(object sender, PaintEventArgs e) { }
    }
}