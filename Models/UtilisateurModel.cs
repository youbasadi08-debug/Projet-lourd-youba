namespace FleetManager.Models
{
    public class UtilisateurModel
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Username { get; set; }
        public string MotDePasse { get; set; } // uniquement utilisé pour l'ajout/modification
        public string Role { get; set; } = "Utilisateur"; // Valeur par défaut
    }
}
