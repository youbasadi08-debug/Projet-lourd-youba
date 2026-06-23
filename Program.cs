using FleetManager.Views;
using System;
using System.Windows.Forms;
using System.Threading.Tasks; // Optionnel mais bonne pratique pour les applis WinForms modernes

namespace FleetManager
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread] // Indique que le thread utilise le modèle Single Threaded Apartment (requis pour WinForms)
        static void Main()
        {
            // Configure l'application WinForms
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Lance le formulaire de connexion (LoginForm) au démarrage
            Application.Run(new LoginForm());
        }
    }
}