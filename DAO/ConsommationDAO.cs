using FleetManager.Models;
using FleetManager.Data;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace FleetManager.DAO
{
    public class ConsommationDAO
    {

        // --- MÉTHODE AJOUTÉE : RÉCUPÉRER L'ID DE LA DERNIÈRE CONSOMMATION PAR ID VÉHICULE ---
        public int GetLastConsommationIdByVehiculeId(int idVehicule)
        {
            int lastId = 0;
            string query = @"
                SELECT id 
                FROM consommation 
                WHERE id_vehicule = @idVehicule 
                ORDER BY date_control DESC, id DESC 
                LIMIT 1";

            try
            {
                using (var cnx = DbConnector.GetOpenConnection())
                {
                    if (cnx == null) return 0;
                    using (var cmd = new MySqlCommand(query, cnx))
                    {
                        cmd.Parameters.AddWithValue("@idVehicule", idVehicule);

                        // ExecuteScalar est idéal pour récupérer une seule valeur (ici, l'ID)
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            lastId = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Afficher l'erreur sans bloquer (retourne 0)
                MessageBox.Show($"Erreur ConsommationDAO.GetLastConsommationIdByVehiculeId : {ex.Message}");
            }
            return lastId;
        }
        // ---------------------------------------------------------------------------------


        public bool Add(ConsommationModel c)
        {
            try
            {
                using (var cnx = DbConnector.GetOpenConnection())
                {
                    if (cnx == null) return false;
                    bool hasExtraCosts = TableHasColumn(cnx, "consommation", "assurance")
                        && TableHasColumn(cnx, "consommation", "entretien")
                        && TableHasColumn(cnx, "consommation", "peage");
                    var cmd = hasExtraCosts
                        ? new MySqlCommand(@"
                            INSERT INTO consommation 
                            (date_control, quantite_carburant, cout, id_vehicule, kilometrage_relever, type_carburant, notes, assurance, entretien, peage) 
                            VALUES (@date, @qte, @cout, @veh, @km, @type, @notes, @assurance, @entretien, @peage)", cnx)
                        : new MySqlCommand(@"
                            INSERT INTO consommation
                            (date_control, quantite_carburant, cout, id_vehicule, kilometrage_relever, type_carburant, notes)
                            VALUES (@date, @qte, @cout, @veh, @km, @type, @notes)", cnx);

                    cmd.Parameters.AddWithValue("@date", c.DateControl);
                    cmd.Parameters.AddWithValue("@qte", c.QuantiteCarburant);
                    cmd.Parameters.AddWithValue("@cout", c.Cout);
                    cmd.Parameters.AddWithValue("@veh", c.IdVehicule);
                    cmd.Parameters.AddWithValue("@km", c.KilometrageRelever);
                    cmd.Parameters.AddWithValue("@type", c.TypeCarburant);
                    cmd.Parameters.AddWithValue("@notes", c.Notes);
                    if (hasExtraCosts)
                    {
                        cmd.Parameters.AddWithValue("@assurance", c.Assurance);
                        cmd.Parameters.AddWithValue("@entretien", c.Entretien);
                        cmd.Parameters.AddWithValue("@peage", c.Peage);
                    }

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur ConsommationDAO.Add : {ex.Message}");
                return false;
            }
        }

        public List<ConsommationModel> GetAll()
        {
            List<ConsommationModel> list = new List<ConsommationModel>();
            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return list;
                try
                {
                    var cmd = new MySqlCommand(@"
                        SELECT c.*, v.kilometrage AS km_initial 
                        FROM consommation c
                        JOIN vehicule v ON c.id_vehicule = v.id", cnx);

                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new ConsommationModel
                        {
                            Id = reader.GetInt32("id"),
                            DateControl = Convert.ToDateTime(reader["date_control"]),
                            QuantiteCarburant = Convert.ToDecimal(reader["quantite_carburant"]),
                            Cout = Convert.ToDecimal(reader["cout"]),
                            IdVehicule = reader.GetInt32("id_vehicule"),
                            KilometrageInitial = Convert.ToInt32(reader["km_initial"]),
                            KilometrageRelever = Convert.ToInt32(reader["kilometrage_relever"]),
                            TypeCarburant = reader["type_carburant"].ToString(),
                            Notes = reader["notes"].ToString(),
                            Assurance = HasColumn(reader, "assurance") && reader["assurance"] != DBNull.Value ? Convert.ToDecimal(reader["assurance"]) : 0m,
                            Entretien = HasColumn(reader, "entretien") && reader["entretien"] != DBNull.Value ? Convert.ToDecimal(reader["entretien"]) : 0m,
                            Peage = HasColumn(reader, "peage") && reader["peage"] != DBNull.Value ? Convert.ToDecimal(reader["peage"]) : 0m
                        });
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur ConsommationDAO.GetAll : {ex.Message}");
                }
            }
            return list;
        }

        public ConsommationModel GetById(int id)
        {
            using (var cnx = DbConnector.GetOpenConnection())
            {
                if (cnx == null) return null;
                try
                {
                    var cmd = new MySqlCommand(@"
                        SELECT c.*, v.kilometrage AS km_initial
                        FROM consommation c
                        JOIN vehicule v ON c.id_vehicule = v.id
                        WHERE c.id = @id", cnx);
                    cmd.Parameters.AddWithValue("@id", id);
                    var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        var cons = new ConsommationModel
                        {
                            Id = reader.GetInt32("id"),
                            DateControl = Convert.ToDateTime(reader["date_control"]),
                            QuantiteCarburant = Convert.ToDecimal(reader["quantite_carburant"]),
                            Cout = Convert.ToDecimal(reader["cout"]),
                            IdVehicule = reader.GetInt32("id_vehicule"),
                            KilometrageInitial = Convert.ToInt32(reader["km_initial"]),
                            KilometrageRelever = Convert.ToInt32(reader["kilometrage_relever"]),
                            TypeCarburant = reader["type_carburant"].ToString(),
                            Notes = reader["notes"].ToString(),
                            Assurance = HasColumn(reader, "assurance") && reader["assurance"] != DBNull.Value ? Convert.ToDecimal(reader["assurance"]) : 0m,
                            Entretien = HasColumn(reader, "entretien") && reader["entretien"] != DBNull.Value ? Convert.ToDecimal(reader["entretien"]) : 0m,
                            Peage = HasColumn(reader, "peage") && reader["peage"] != DBNull.Value ? Convert.ToDecimal(reader["peage"]) : 0m
                        };
                        reader.Close();
                        return cons;
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur ConsommationDAO.GetById : {ex.Message}");
                }

            }
            return null;
        }

        private static bool HasColumn(IDataRecord reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (string.Equals(reader.GetName(i), columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static bool TableHasColumn(MySqlConnection cnx, string tableName, string columnName)
        {
            using (var cmd = new MySqlCommand($"SHOW COLUMNS FROM `{tableName}` LIKE @columnName", cnx))
            {
                cmd.Parameters.AddWithValue("@columnName", columnName);
                return cmd.ExecuteScalar() != null;
            }
        }

    }
}