using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FleetManager.Data;
using FleetManager.Models;

namespace FleetManager.DAO
{
    public class VehiculeDAO
    {
        // --- AJOUT ---
        public bool AddVehicule(VehiculeModel v)
        {
            string query = @"INSERT INTO vehicule 
                            (immatriculation, marque, modele, kilometrage, date_de_achat)
                             VALUES (@Immat, @Marque, @Modele, @Km, @DateAchat)";

            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return false;

                try
                {
                    using (var cmd = new MySqlCommand(query, cnx))
                    {
                        cmd.Parameters.AddWithValue("@Immat", v.Immatriculation);
                        cmd.Parameters.AddWithValue("@Marque", v.Marque);
                        cmd.Parameters.AddWithValue("@Modele", v.Modele);
                        cmd.Parameters.AddWithValue("@Km", v.Kilometrage);
                        cmd.Parameters.AddWithValue("@DateAchat", v.DateAchat);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erreur SQL (Ajout véhicule): {ex.Message}",
                                    "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // --- MODIFIER ---
        public bool UpdateVehicule(VehiculeModel v)
        {
            string query = @"UPDATE vehicule SET
                                 immatriculation=@Immat,
                                 marque=@Marque,
                                 modele=@Modele,
                                 kilometrage=@Km,
                                 date_de_achat=@DateAchat
                             WHERE id=@Id";

            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return false;

                try
                {
                    using (var cmd = new MySqlCommand(query, cnx))
                    {
                        cmd.Parameters.AddWithValue("@Immat", v.Immatriculation);
                        cmd.Parameters.AddWithValue("@Marque", v.Marque);
                        cmd.Parameters.AddWithValue("@Modele", v.Modele);
                        cmd.Parameters.AddWithValue("@Km", v.Kilometrage);
                        cmd.Parameters.AddWithValue("@DateAchat", v.DateAchat);
                        cmd.Parameters.AddWithValue("@Id", v.Id);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erreur SQL (Modification véhicule): {ex.Message}",
                                    "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // --- SUPPRIMER (sécurisé par rôle) ---
        public bool DeleteVehicule(int id)
        {
            // Sécurité : n'autoriser que les admins à supprimer
            if (!Session.IsAdmin)
            {
                MessageBox.Show("Vous n'avez pas les droits pour supprimer.", "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string query = "DELETE FROM vehicule WHERE id=@Id";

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
                    MessageBox.Show($"Erreur SQL (Suppression véhicule): {ex.Message}",
                                    "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // --- OBTENIR TOUT ---
        public List<VehiculeModel> GetAll()
        {
            List<VehiculeModel> liste = new List<VehiculeModel>();

            string query = "SELECT * FROM vehicule";

            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return liste;

                try
                {
                    using (var cmd = new MySqlCommand(query, cnx))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new VehiculeModel
                            {
                                Id = reader.GetInt32("id"),
                                Immatriculation = reader["immatriculation"].ToString(),
                                Marque = reader["marque"].ToString(),
                                Modele = reader["modele"].ToString(),
                                Kilometrage = reader["kilometrage"] == DBNull.Value ? 0 : Convert.ToInt32(reader["kilometrage"]),
                                DateAchat = reader["date_de_achat"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["date_de_achat"])
                            });
                        }
                    }   
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erreur SQL (Lecture véhicules): {ex.Message}",
                                    "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return liste;
        }

    }
}
