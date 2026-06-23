namespace FleetManager.Models
{
    public class ConsommationModel
    {
        public int Id { get; set; }
        public DateTime DateControl { get; set; }
        public decimal QuantiteCarburant { get; set; }
        public decimal Cout { get; set; }
        public int IdVehicule { get; set; }
        public int KilometrageInitial { get; set; }
        public int KilometrageRelever { get; set; }
        public string TypeCarburant { get; set; }
        public string Notes { get; set; }
        public decimal Assurance { get; set; }
        public decimal Entretien { get; set; }
        public decimal Peage { get; set; }
    }
}
