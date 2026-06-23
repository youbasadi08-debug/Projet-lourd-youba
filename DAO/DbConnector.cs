using MySqlConnector;
using System;
using System.Windows.Forms;

namespace FleetManager.Data
{
    public static class DbConnector
    {
        // ATTENTION : Changez "Pwd=" si vous utilisez un mot de passe pour root MySQL.
        private static string ConnectionString => "Server=mysql-youb.alwaysdata.net;Database=youb_youba;Uid=youb;Pwd=Thafath24112024!;";

        public static MySqlConnection GetOpenConnection()
        {
            MySqlConnection cnx = null;
            try
            {
                cnx = new MySqlConnection(ConnectionString);
                cnx.Open();
                return cnx;
            }
            catch (MySqlException e)
            {
                // Message d'erreur clair si la connexion échoue
                MessageBox.Show($"Erreur de connexion à la base de données: {e.Message}. Vérifiez MySQL et la chaîne de connexion.", "Erreur BDD",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}