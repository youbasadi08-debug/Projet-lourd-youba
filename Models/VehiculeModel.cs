namespace FleetManager.Models
{
    public class VehiculeModel
    {
        public int Id { get; set; }
        public string Immatriculation { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public int Kilometrage { get; set; }
        public DateTime DateAchat { get; set; }
        public string Energie { get; set; }
    }
}
