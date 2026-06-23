using System;
using System.Collections.Generic;
using System.Linq;

namespace FleetManager.Models
{
    public class FlotteVehicules
    {
        // Utilise VehiculeModel (nom cohérent avec ton projet)
        public List<VehiculeModel> Vehicules { get; set; } = new List<VehiculeModel>();

        // Ajout d'un véhicule (protection null)
        public void Ajouter(VehiculeModel v)
        {
            if (v == null) return;
            Vehicules.Add(v);
        }

        // Suppression par immatriculation (insensible à la casse)
        public bool Supprimer(string immatriculation)
        {
            if (string.IsNullOrWhiteSpace(immatriculation)) return false;

            var v = Vehicules.FirstOrDefault(x =>
                !string.IsNullOrWhiteSpace(x.Immatriculation) &&
                string.Equals(x.Immatriculation.Trim(), immatriculation.Trim(), StringComparison.OrdinalIgnoreCase)
            );

            if (v != null)
            {
                Vehicules.Remove(v);
                return true;
            }
            return false;
        }

        // Recherche par immatriculation (contient, insensible à la casse)
        public VehiculeModel RechercherParImmatriculation(string immat)
        {
            if (string.IsNullOrWhiteSpace(immat)) return null;

            return Vehicules.FirstOrDefault(x =>
                !string.IsNullOrWhiteSpace(x.Immatriculation) &&
                x.Immatriculation.IndexOf(immat.Trim(), StringComparison.OrdinalIgnoreCase) >= 0
            );
        }

        // Recherche par marque (retourne toute la liste si filtre vide)
        public List<VehiculeModel> RechercherParMarque(string marque)
        {
            if (string.IsNullOrWhiteSpace(marque)) return new List<VehiculeModel>(Vehicules);

            return Vehicules
                .Where(v => !string.IsNullOrWhiteSpace(v.Marque) &&
                            v.Marque.IndexOf(marque.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        // Recherche par énergie (retourne toute la liste si filtre vide)
        public List<VehiculeModel> RechercherParEnergie(string energie)
        {
            if (string.IsNullOrWhiteSpace(energie)) return new List<VehiculeModel>(Vehicules);

            return Vehicules
                .Where(v => !string.IsNullOrWhiteSpace(v.Energie) &&
                            v.Energie.IndexOf(energie.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        // Recherche par kilométrage max (si kmMax < 0 retourne toute la liste)
        public List<VehiculeModel> RechercherParKilometrageMax(int kmMax)
        {
            if (kmMax < 0) return new List<VehiculeModel>(Vehicules);

            return Vehicules
                .Where(v => v.Kilometrage <= kmMax)
                .ToList();
        }

        // Méthode utile : recherche multi-critères (null ou vide = ignoré)
        public List<VehiculeModel> RechercheMultiple(string immat, string marque, string energie, int? kmMax)
        {
            IEnumerable<VehiculeModel> query = Vehicules;

            if (!string.IsNullOrWhiteSpace(immat))
            {
                string t = immat.Trim();
                query = query.Where(v => !string.IsNullOrWhiteSpace(v.Immatriculation) &&
                                         v.Immatriculation.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (!string.IsNullOrWhiteSpace(marque))
            {
                string t = marque.Trim();
                query = query.Where(v => !string.IsNullOrWhiteSpace(v.Marque) &&
                                         v.Marque.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (!string.IsNullOrWhiteSpace(energie))
            {
                string t = energie.Trim();
                query = query.Where(v => !string.IsNullOrWhiteSpace(v.Energie) &&
                                         v.Energie.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (kmMax.HasValue && kmMax.Value >= 0)
            {
                int max = kmMax.Value;
                query = query.Where(v => v.Kilometrage <= max);
            }

            return query.ToList();
        }
    }
}
