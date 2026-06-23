using MySqlConnector;
using FleetManager.Models;
using FleetManager.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FleetManager.DAO
{
    public class RapportDAO
    {
        public RapportDAO() { }

        public List<RapportModel> GetByVehicule(int idVehicule)
        {
            List<RapportModel> list = new List<RapportModel>();

            string query = @"
                SELECT r.* 
                FROM rapport r
                JOIN consommation c ON r.id_consommation = c.id
                WHERE c.id_vehicule = @veh
                ORDER BY r.date_rapport DESC
            ";

            try
            {
                using (var con = DbConnector.GetOpenConnection())
                {
                    if (con == null) return list;

                    var cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@veh", idVehicule);

                    var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new RapportModel
                        {
                            Id = dr.GetInt32("id"),
                            DateRapport = dr.GetDateTime("date_rapport"),
                            Resultat = dr.GetString("resultat"),
                            IdConsommation = dr.GetInt32("id_consommation")
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur GetByVehicule : " + ex.Message);
            }

            return list;
        }

        public List<RapportModel> GetByVehiculeAndDate(int idVehicule, DateTime debut, DateTime fin)
        {
            List<RapportModel> list = new List<RapportModel>();

            string query = @"
                SELECT r.* 
                FROM rapport r
                JOIN consommation c ON r.id_consommation = c.id
                WHERE c.id_vehicule = @veh
                AND c.date_control BETWEEN @d1 AND @d2
                ORDER BY r.date_rapport DESC
            ";

            try
            {
                using (var con = DbConnector.GetOpenConnection())
                {
                    if (con == null) return list;

                    var cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@veh", idVehicule);
                    cmd.Parameters.AddWithValue("@d1", debut);
                    cmd.Parameters.AddWithValue("@d2", fin);

                    var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new RapportModel
                        {
                            Id = dr.GetInt32("id"),
                            DateRapport = dr.GetDateTime("date_rapport"),
                            Resultat = dr.GetString("resultat"),
                            IdConsommation = dr.GetInt32("id_consommation")
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur GetByVehiculeAndDate : " + ex.Message);
            }

            return list;
        }
        public bool Add(RapportModel rapport)
        {
            string query = @"
        INSERT INTO rapport (date_rapport, resultat, id_consommation) 
        VALUES (@date_rapport, @resultat, @id_consommation);
    ";

            try
            {
                using (var con = DbConnector.GetOpenConnection())
                {
                    if (con == null) return false;

                    var cmd = new MySqlCommand(query, con);

                    // Ajout des paramètres
                    cmd.Parameters.AddWithValue("@date_rapport", rapport.DateRapport);
                    cmd.Parameters.AddWithValue("@resultat", rapport.Resultat);
                    cmd.Parameters.AddWithValue("@id_consommation", rapport.IdConsommation);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    // Retourne true si au moins une ligne a été affectée (insérée)
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur Add Rapport : " + ex.Message);
                return false;
            }
        }
    }
}
