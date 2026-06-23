namespace FleetManager.Models
{
    public static class Session
    {
        // L'utilisateur connecté (null si personne)
        public static UtilisateurModel UtilisateurConnecte { get; set; }

        // True si l'utilisateur est admin (comparaison insensible)
        public static bool IsAdmin =>
            UtilisateurConnecte != null &&
            !string.IsNullOrEmpty(UtilisateurConnecte.Role) &&
            UtilisateurConnecte.Role.Trim().ToLower() == "admin";
    }
}
