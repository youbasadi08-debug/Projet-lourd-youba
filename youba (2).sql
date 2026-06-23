-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Hôte : 127.0.0.1:3306
-- Généré le : mar. 23 juin 2026 à 03:00
-- Version du serveur : 9.1.0
-- Version de PHP : 8.3.14

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de données : `youba`
--

-- --------------------------------------------------------

--
-- Structure de la table `consommation`
--

DROP TABLE IF EXISTS `consommation`;
CREATE TABLE IF NOT EXISTS `consommation` (
  `id` int NOT NULL AUTO_INCREMENT,
  `date_control` date DEFAULT NULL,
  `quantite_carburant` decimal(10,2) DEFAULT NULL,
  `cout` decimal(10,2) DEFAULT NULL,
  `id_vehicule` int DEFAULT NULL,
  `kilometrage_relever` varchar(255) DEFAULT NULL,
  `type_carburant` varchar(50) DEFAULT NULL,
  `notes` text,
  PRIMARY KEY (`id`),
  KEY `id_vehicule` (`id_vehicule`)
) ENGINE=MyISAM AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `consommation`
--

INSERT INTO `consommation` (`id`, `date_control`, `quantite_carburant`, `cout`, `id_vehicule`, `kilometrage_relever`, `type_carburant`, `notes`) VALUES
(1, '2025-11-17', 15.00, 150.00, 2, '400', 'Essonce', 'test'),
(2, '2025-11-17', 13.00, 130.00, 2, '120', 'Essence', ''),
(3, '2025-11-22', 2.00, 20.00, 2, '0', 'Essence', ''),
(4, '2025-11-20', 400.00, 200.00, 2, '0', 'Essence', ''),
(5, '2025-12-08', 23.00, 323.00, 3, '0', 'Diesel', ''),
(6, '2025-12-08', 443.00, 4334.00, 3, '0', 'Diesel', ''),
(7, '2025-12-08', 343.00, 4343.00, 4, '0', 'Essence', ''),
(8, '2025-12-08', 34.00, 55.00, 4, '0', 'Essence', ''),
(9, '2025-12-08', 333.00, 333.00, 4, '0', 'Essence', '?'),
(10, '2025-12-08', 23.00, 322.00, 4, '0', 'Essence', ''),
(11, '2025-12-08', 343.00, 333.00, 5, '0', 'Essence', ''),
(12, '2025-12-15', 1212.00, 12121212.00, 4, '0', 'Essence', '2121212121212121');

-- --------------------------------------------------------

--
-- Structure de la table `enregester`
--

DROP TABLE IF EXISTS `enregester`;
CREATE TABLE IF NOT EXISTS `enregester` (
  `id_vehicule` int DEFAULT NULL,
  `id_utilisateur` int DEFAULT NULL,
  KEY `id_utilisateur` (`id_utilisateur`),
  KEY `id_vehicule` (`id_vehicule`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- --------------------------------------------------------

--
-- Structure de la table `rapport`
--

DROP TABLE IF EXISTS `rapport`;
CREATE TABLE IF NOT EXISTS `rapport` (
  `id` int NOT NULL AUTO_INCREMENT,
  `date_rapport` date DEFAULT NULL,
  `resultat` text,
  `id_consommation` int DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `id_consommation` (`id_consommation`)
) ENGINE=MyISAM AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `rapport`
--

INSERT INTO `rapport` (`id`, `date_rapport`, `resultat`, `id_consommation`) VALUES
(6, '2025-12-08', '2323232323232323232', 10),
(7, '2025-12-08', 'HSUDGYGDUZ', 11),
(4, '2025-11-24', 'Trajet long', 3),
(5, '2025-12-08', 'GGGGGGGGGGGGGGGGG', 5);

-- --------------------------------------------------------

--
-- Structure de la table `utilisateurs`
--

DROP TABLE IF EXISTS `utilisateurs`;
CREATE TABLE IF NOT EXISTS `utilisateurs` (
  `id` int NOT NULL AUTO_INCREMENT,
  `nom` varchar(100) DEFAULT NULL,
  `prenom` varchar(100) DEFAULT NULL,
  `telephone` varchar(20) DEFAULT NULL,
  `adresse` varchar(255) DEFAULT NULL,
  `username` varchar(255) DEFAULT NULL,
  `mot_de_passe` varchar(255) DEFAULT NULL,
  `role` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `utilisateurs`
--

INSERT INTO `utilisateurs` (`id`, `nom`, `prenom`, `telephone`, `adresse`, `username`, `mot_de_passe`, `role`) VALUES
(11, 'sd', 'bou', NULL, NULL, 's.bouy', '65e84be33532fb784c48129675f9eff3a682b27168c0ea744b2cf58ee02337c5', 'Employe'),
(9, 'sad', 'bouya', NULL, NULL, 's.bouya', 'f2d81a260dea8a100dd517984e53c56a7523d96942a834b9cdc249bd4e8c7aa9', 'Admin');

-- --------------------------------------------------------

--
-- Structure de la table `vehicule`
--

DROP TABLE IF EXISTS `vehicule`;
CREATE TABLE IF NOT EXISTS `vehicule` (
  `id` int NOT NULL AUTO_INCREMENT,
  `immatriculation` varchar(50) DEFAULT NULL,
  `marque` varchar(100) DEFAULT NULL,
  `modele` varchar(100) DEFAULT NULL,
  `kilometrage` int DEFAULT NULL,
  `date_de_achat` date DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `vehicule`
--

INSERT INTO `vehicule` (`id`, `immatriculation`, `marque`, `modele`, `kilometrage`, `date_de_achat`) VALUES
(4, 'AG342GJ', 'AUDI', 'A3', 23456, '2024-12-08'),
(2, '748295893498243', 'BMW', 'voiture', 200, '2025-11-17'),
(5, 'AG44HTT', 'RENAULT', 'MEGANE', 15000, '2025-12-08');
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
