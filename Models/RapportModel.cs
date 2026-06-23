namespace FleetManager.Models
{
    public class RapportModel
    {
        public int Id { get; set; }
        public DateTime DateRapport { get; set; }
        public string Resultat { get; set; }
        public int IdConsommation { get; set; }
    }
}
