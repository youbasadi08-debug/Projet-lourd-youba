using MySqlConnector;
using FleetManager.Models;
using System.Security.Cryptography;
using System.Text;
using System;
using FleetManager.Data;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FleetManager.DAO
{
    public class UtilisateurDAO
    {
        // Hash du mot de passe
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // --- AJOUTER UTILISATEUR ---
        public bool AddUtilisateur(UtilisateurModel user)
        {
            string hashedPassword = HashPassword(user.MotDePasse);
            string query = "INSERT INTO utilisateurs (nom, prenom, username, mot_de_passe, role) " +
                           "VALUES (@Nom, @Prenom, @Username, @MotDePasseHash, @Role)";

            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return false;
                try
                {
                    using (var cmd = new MySqlCommand(query, cnx))
                    {
                        cmd.Parameters.AddWithValue("@Nom", user.Nom);
                        cmd.Parameters.AddWithValue("@Prenom", user.Prenom);
                        cmd.Parameters.AddWithValue("@Username", user.Username);
                        cmd.Parameters.AddWithValue("@MotDePasseHash", hashedPassword);
                        cmd.Parameters.AddWithValue("@Role", user.Role);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erreur SQL lors de l'ajout : {ex.Message}", "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // --- AUTHENTIFICATION ---
        public UtilisateurModel Authenticate(string username, string password)
        {
            string hashedPassword = HashPassword(password);
            string query = "SELECT id, nom, prenom, role FROM utilisateurs WHERE username=@Username AND mot_de_passe=@PasswordHash";

            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return null;
                using (var cmd = new MySqlCommand(query, cnx))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UtilisateurModel
                            {
                                Id = reader.GetInt32("id"),
                                Nom = reader.GetString("nom"),
                                Prenom = reader.GetString("prenom"),
                                Role = reader.GetString("role")
                            };
                        }
                    }
                }
            }
            return null;
        }

        // --- LISTER TOUS LES UTILISATEURS ---
        public List<UtilisateurModel> GetAllUtilisateurs()
        {
            var utilisateurs = new List<UtilisateurModel>();
            string query = "SELECT id, nom, prenom, username, role FROM utilisateurs";

            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return utilisateurs;
                try
                {
                    using (var cmd = new MySqlCommand(query, cnx))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            utilisateurs.Add(new UtilisateurModel
                            {
                                Id = reader.GetInt32("id"),
                                Nom = reader.GetString("nom"),
                                Prenom = reader.GetString("prenom"),
                                Username = reader.GetString("username"),
                                Role = reader.GetString("role")
                            });
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erreur SQL lors du chargement des utilisateurs : {ex.Message}", "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return utilisateurs;
        }

        // --- RÉCUPÉRER UN UTILISATEUR PAR ID ---
        public UtilisateurModel GetUtilisateurById(int id)
        {
            UtilisateurModel user = null;
            string query = "SELECT id, nom, prenom, username, role FROM utilisateurs WHERE id=@Id";

            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return null;
                try
                {
                    using (var cmd = new MySqlCommand(query, cnx))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new UtilisateurModel
                                {
                                    Id = reader.GetInt32("id"),
                                    Nom = reader.GetString("nom"),
                                    Prenom = reader.GetString("prenom"),
                                    Username = reader.GetString("username"),
                                    Role = reader.GetString("role")
                                };
                            }
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erreur SQL lors de la récupération de l'utilisateur : {ex.Message}", "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return user;
        }

        // --- MODIFIER UN UTILISATEUR ---
        public bool UpdateUtilisateur(UtilisateurModel user)
        {
            string query = "UPDATE utilisateurs SET nom=@Nom, prenom=@Prenom, username=@Username, role=@Role" +
                           (string.IsNullOrEmpty(user.MotDePasse) ? "" : ", mot_de_passe=@MotDePasseHash") +
                           " WHERE id=@Id";

            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return false;
                try
                {
                    using (var cmd = new MySqlCommand(query, cnx))
                    {
                        cmd.Parameters.AddWithValue("@Id", user.Id);
                        cmd.Parameters.AddWithValue("@Nom", user.Nom);
                        cmd.Parameters.AddWithValue("@Prenom", user.Prenom);
                        cmd.Parameters.AddWithValue("@Username", user.Username);
                        cmd.Parameters.AddWithValue("@Role", user.Role);

                        if (!string.IsNullOrEmpty(user.MotDePasse))
                            cmd.Parameters.AddWithValue("@MotDePasseHash", HashPassword(user.MotDePasse));

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erreur SQL lors de la modification : {ex.Message}", "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // --- SUPPRIMER UN UTILISATEUR ---
        public bool DeleteUtilisateur(int id)
        {
            string query = "DELETE FROM utilisateurs WHERE id=@Id";

            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return false;
                try
                {
                    using (var cmd = new MySqlCommand(query, cnx))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erreur SQL lors de la suppression : {ex.Message}", "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }
    }
}
