# Modélisation des données — Fleet Manager

**Projet** : Fleet Manager  
**Méthode** : Merise (MCD → MLD → MPD)  
**SGBD cible** : MySQL  

Ce document présente le **MCD** (Modèle Conceptuel de Données), le **MLD** (Modèle Logique de Données) et le **MPD** (Modèle Physique de Données), basés sur le schéma conceptuel du projet et alignés avec l’application C# développée.

---

## 1. MCD — Modèle Conceptuel de Données

### 1.1 Entités

| Entité | Identifiant | Attributs |
|--------|-------------|-----------|
| **UTILISATEUR** | `id_utilisateur` | mot_de_passe, nom_complet, role, date_creation |
| **VEHICULE** | `id_vehicule` | immatriculation, modele, type_carburant, date_dernier_service, date_creation |
| **SUIVI** | `id_suivi` | date, litres, prix_par_litre, cout_total, kilometrage |
| **RAPPORT** | `id_rapport` | date, type, note |

> **Correspondance schéma papier** : l’entité `suivis` du diagramme est nommée **SUIVI** ici ; `id_fuel_log` → `id_suivi` ; `id_maintenance` → `id_rapport`.

### 1.2 Associations

| Association | Entités liées | Cardinalités | Description |
|-------------|---------------|--------------|-------------|
| **ENREGISTRER** | UTILISATEUR ↔ VEHICULE | (0,N) — (1,N) | Un utilisateur peut enregistrer plusieurs véhicules ; un véhicule est enregistré par au moins un utilisateur |
| **CALCULER** | VEHICULE ↔ SUIVI | (0,N) — (1,1) | Un véhicule peut avoir plusieurs suivis ; chaque suivi concerne exactement un véhicule |
| **GENERER** | SUIVI ↔ RAPPORT | (0,N) — (1,N) | Un suivi peut générer plusieurs rapports ; un rapport est basé sur au moins un suivi |

### 1.3 Diagramme MCD (Mermaid)

```mermaid
erDiagram
    UTILISATEUR {
        int id_utilisateur PK
        string mot_de_passe
        string nom_complet
        string role
        date date_creation
    }

    VEHICULE {
        int id_vehicule PK
        string immatriculation
        string modele
        string type_carburant
        date date_dernier_service
        date date_creation
    }

    SUIVI {
        int id_suivi PK
        date date
        decimal litres
        decimal prix_par_litre
        decimal cout_total
        int kilometrage
    }

    RAPPORT {
        int id_rapport PK
        date date
        string type
        string note
    }

    UTILISATEUR ||--o{ ENREGISTRER : "enregistre"
    VEHICULE ||--|{ ENREGISTRER : "est enregistre par"
    VEHICULE ||--o{ SUIVI : "a des suivis"
    SUIVI }o--|| VEHICULE : "concerne"
    SUIVI ||--o{ GENERER : "genere"
    RAPPORT }|--|{ GENERER : "est base sur"
```

### 1.4 Schéma MCD (notation Merise — texte)

```
┌────────────── UTILISATEUR ──────────────┐
│ #id_utilisateur                         │
│ mot_de_passe                            │
│ nom_complet                             │
│ role                                    │
│ date_creation                           │
└─────────────────────────────────────────┘
         │ 0,N                    1,N │
         └──────── ENREGISTRER ───────┘
                    │
         ┌──────────┴──────────┐
         │ 0,N              1,N  │
┌──────── VEHICULE ─────────────┐
│ #id_vehicule                  │
│ immatriculation               │
│ modele                        │
│ type_carburant                │
│ date_dernier_service          │
│ date_creation                 │
└───────────────────────────────┘
         │ 0,N                    1,1 │
         └──────── CALCULER ──────────┘
                    │
┌──────── SUIVI ──────────────────┐
│ #id_suivi                       │
│ date                            │
│ litres                          │
│ prix_par_litre                  │
│ cout_total                      │
│ kilometrage                     │
└─────────────────────────────────┘
         │ 0,N                    1,N │
         └──────── GENERER ─────────┘
                    │
┌──────── RAPPORT ────────────────┐
│ #id_rapport                     │
│ date                            │
│ type                            │
│ note                            │
└─────────────────────────────────┘
```

---

## 2. MLD — Modèle Logique de Données

### 2.1 Règles de transformation Merise

| Règle | Application |
|-------|-------------|
| Entité → Table | Chaque entité devient une table |
| Association 1,N / 0,N — 1,1 | Clé étrangère côté « N » ou « 1 » unique |
| Association N — N | Table d’association avec clés des deux entités |

### 2.2 Tables logiques

#### Table `utilisateur`

| Attribut | Type logique | Clé |
|----------|--------------|-----|
| id_utilisateur | Entier | **PK** |
| mot_de_passe | Texte | |
| nom_complet | Texte | |
| role | Texte | |
| date_creation | Date | |

#### Table `vehicule`

| Attribut | Type logique | Clé |
|----------|--------------|-----|
| id_vehicule | Entier | **PK** |
| immatriculation | Texte | |
| modele | Texte | |
| type_carburant | Texte | |
| date_dernier_service | Date | |
| date_creation | Date | |

#### Table `enregistrer` (association UTILISATEUR — VEHICULE, N—N)

| Attribut | Type logique | Clé |
|----------|--------------|-----|
| id_utilisateur | Entier | **PK**, **FK** → utilisateur |
| id_vehicule | Entier | **PK**, **FK** → vehicule |
| date_enregistrement | Date | |

#### Table `suivi` (entité + FK CALCULER)

| Attribut | Type logique | Clé |
|----------|--------------|-----|
| id_suivi | Entier | **PK** |
| id_vehicule | Entier | **FK** → vehicule |
| date | Date | |
| litres | Décimal | |
| prix_par_litre | Décimal | |
| cout_total | Décimal | |
| kilometrage | Entier | |

#### Table `rapport`

| Attribut | Type logique | Clé |
|----------|--------------|-----|
| id_rapport | Entier | **PK** |
| date | Date | |
| type | Texte | |
| note | Texte | |

#### Table `generer` (association SUIVI — RAPPORT, N—N)

| Attribut | Type logique | Clé |
|----------|--------------|-----|
| id_suivi | Entier | **PK**, **FK** → suivi |
| id_rapport | Entier | **PK**, **FK** → rapport |

### 2.3 Diagramme MLD (Mermaid)

```mermaid
erDiagram
    utilisateur ||--o{ enregistrer : ""
    vehicule ||--o{ enregistrer : ""
    vehicule ||--o{ suivi : ""
    suivi ||--o{ generer : ""
    rapport ||--o{ generer : ""

    utilisateur {
        int id_utilisateur PK
        varchar mot_de_passe
        varchar nom_complet
        varchar role
        date date_creation
    }

    vehicule {
        int id_vehicule PK
        varchar immatriculation
        varchar modele
        varchar type_carburant
        date date_dernier_service
        date date_creation
    }

    enregistrer {
        int id_utilisateur PK_FK
        int id_vehicule PK_FK
        date date_enregistrement
    }

    suivi {
        int id_suivi PK
        int id_vehicule FK
        date date
        decimal litres
        decimal prix_par_litre
        decimal cout_total
        int kilometrage
    }

    rapport {
        int id_rapport PK
        date date
        varchar type
        text note
    }

    generer {
        int id_suivi PK_FK
        int id_rapport PK_FK
    }
```

---

## 3. MPD — Modèle Physique de Données (MySQL)

### 3.1 Script SQL — modèle Merise complet

```sql
-- Table UTILISATEUR
CREATE TABLE utilisateur (
    id_utilisateur    INT AUTO_INCREMENT PRIMARY KEY,
    mot_de_passe      VARCHAR(255) NOT NULL,
    nom_complet       VARCHAR(150) NOT NULL,
    role              VARCHAR(50)  NOT NULL DEFAULT 'Employe',
    date_creation     DATE         NOT NULL DEFAULT (CURRENT_DATE)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Table VEHICULE
CREATE TABLE vehicule (
    id_vehicule           INT AUTO_INCREMENT PRIMARY KEY,
    immatriculation       VARCHAR(20)  NOT NULL UNIQUE,
    modele                VARCHAR(100) NOT NULL,
    type_carburant        VARCHAR(50)  NOT NULL,
    date_dernier_service  DATE         NULL,
    date_creation         DATE         NOT NULL DEFAULT (CURRENT_DATE)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Association ENREGISTRER (N—N)
CREATE TABLE enregistrer (
    id_utilisateur    INT NOT NULL,
    id_vehicule       INT NOT NULL,
    date_enregistrement DATE NOT NULL DEFAULT (CURRENT_DATE),
    PRIMARY KEY (id_utilisateur, id_vehicule),
    FOREIGN KEY (id_utilisateur) REFERENCES utilisateur(id_utilisateur),
    FOREIGN KEY (id_vehicule)    REFERENCES vehicule(id_vehicule)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Table SUIVI (avec FK vehicule)
CREATE TABLE suivi (
    id_suivi          INT AUTO_INCREMENT PRIMARY KEY,
    id_vehicule       INT NOT NULL,
    date              DATE         NOT NULL,
    litres            DECIMAL(10,2) NOT NULL,
    prix_par_litre    DECIMAL(10,2) NOT NULL,
    cout_total        DECIMAL(10,2) NOT NULL,
    kilometrage       INT          NOT NULL,
    FOREIGN KEY (id_vehicule) REFERENCES vehicule(id_vehicule)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Table RAPPORT
CREATE TABLE rapport (
    id_rapport    INT AUTO_INCREMENT PRIMARY KEY,
    date          DATE         NOT NULL,
    type          VARCHAR(100) NOT NULL,
    note          TEXT         NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Association GENERER (N—N)
CREATE TABLE generer (
    id_suivi      INT NOT NULL,
    id_rapport    INT NOT NULL,
    PRIMARY KEY (id_suivi, id_rapport),
    FOREIGN KEY (id_suivi)   REFERENCES suivi(id_suivi),
    FOREIGN KEY (id_rapport) REFERENCES rapport(id_rapport)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
```

### 3.2 Script SQL — implémentation réelle Fleet Manager

L’application développée utilise une structure proche du MLD, avec des noms de tables et colonnes adaptés au code C# :

```sql
-- Utilisateurs (équivalent UTILISATEUR)
CREATE TABLE utilisateurs (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    nom           VARCHAR(100) NOT NULL,
    prenom        VARCHAR(100) NOT NULL,
    username      VARCHAR(100) NOT NULL UNIQUE,
    mot_de_passe  VARCHAR(255) NOT NULL,  -- hash SHA-256
    role          VARCHAR(50)  NOT NULL DEFAULT 'Employe'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Véhicules (équivalent VEHICULE)
CREATE TABLE vehicule (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    immatriculation VARCHAR(20)  NOT NULL,
    marque          VARCHAR(100) NOT NULL,
    modele          VARCHAR(100) NOT NULL,
    kilometrage     INT          NOT NULL DEFAULT 0,
    date_de_achat   DATE         NOT NULL,
    energie         VARCHAR(50)  NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Consommations (équivalent SUIVI / suivis)
CREATE TABLE consommation (
    id                  INT AUTO_INCREMENT PRIMARY KEY,
    date_control        DATETIME     NOT NULL,
    quantite_carburant  DECIMAL(10,2) NOT NULL,
    cout                DECIMAL(10,2) NOT NULL,
    id_vehicule         INT          NOT NULL,
    kilometrage_relever INT          NOT NULL,
    type_carburant      VARCHAR(50)  NOT NULL,
    notes               TEXT         NULL,
    assurance           DECIMAL(10,2) NOT NULL DEFAULT 0,
    entretien           DECIMAL(10,2) NOT NULL DEFAULT 0,
    peage               DECIMAL(10,2) NOT NULL DEFAULT 0,
    FOREIGN KEY (id_vehicule) REFERENCES vehicule(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Rapports (lié directement à une consommation)
CREATE TABLE rapport (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    date_rapport    DATETIME     NOT NULL,
    resultat        TEXT         NOT NULL,
    id_consommation INT          NOT NULL,
    FOREIGN KEY (id_consommation) REFERENCES consommation(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
```

### 3.3 Correspondance MCD ↔ MPD implémenté

| Concept MCD | Table MPD (application) | Colonne(s) |
|-------------|-------------------------|------------|
| UTILISATEUR | `utilisateurs` | id, nom, prenom, username, mot_de_passe, role |
| VEHICULE | `vehicule` | id, immatriculation, marque, modele, kilometrage, date_de_achat, energie |
| SUIVI (suivis) | `consommation` | id, date_control, quantite_carburant, cout, id_vehicule, kilometrage_relever, type_carburant, notes, assurance, entretien, peage |
| RAPPORT | `rapport` | id, date_rapport, resultat, id_consommation |
| ENREGISTRER (N—N) | *Non implémenté* | Pas de lien utilisateur ↔ véhicule en base |
| GENERER (N—N) | *Simplifié* | `rapport.id_consommation` → lien 1 consommation / rapport |

### 3.4 Diagramme MPD implémenté (Mermaid)

```mermaid
erDiagram
    utilisateurs ||--o{ "" : "gere (logique)"
    vehicule ||--o{ consommation : "a"
    consommation ||--o{ rapport : "genere"

    utilisateurs {
        int id PK
        varchar nom
        varchar prenom
        varchar username UK
        varchar mot_de_passe
        varchar role
    }

    vehicule {
        int id PK
        varchar immatriculation
        varchar marque
        varchar modele
        int kilometrage
        date date_de_achat
        varchar energie
    }

    consommation {
        int id PK
        datetime date_control
        decimal quantite_carburant
        decimal cout
        int id_vehicule FK
        int kilometrage_relever
        varchar type_carburant
        text notes
        decimal assurance
        decimal entretien
        decimal peage
    }

    rapport {
        int id PK
        datetime date_rapport
        text resultat
        int id_consommation FK
    }
```

---

## 4. Synthèse des différences modèle / application

| Élément | Modèle conceptuel (MCD) | Application Fleet Manager |
|---------|-------------------------|---------------------------|
| Utilisateur | `nom_complet` | `nom` + `prenom` + `username` |
| Suivi | `suivis`, `id_fuel_log` | `consommation` |
| Rapport | `id_maintenance`, `type`, `note` | `resultat`, lien `id_consommation` |
| Lien user ↔ véhicule | Association ENREGISTRER (N—N) | Non matérialisé en BDD |
| Lien suivi ↔ rapport | Association GENERER (N—N) | FK directe `id_consommation` (1—N) |
| Champs supplémentaires | — | assurance, entretien, peage |

---

## 5. Dictionnaire de données (MPD — tables principales)

### Table `vehicule`

| Colonne | Type MySQL | Null | Description |
|---------|------------|------|-------------|
| id | INT | NON | Identifiant unique |
| immatriculation | VARCHAR(20) | NON | Plaque d’immatriculation |
| marque | VARCHAR(100) | NON | Marque du véhicule |
| modele | VARCHAR(100) | NON | Modèle |
| kilometrage | INT | NON | Kilométrage actuel |
| date_de_achat | DATE | NON | Date d’achat |
| energie | VARCHAR(50) | OUI | Type d’énergie |

### Table `consommation`

| Colonne | Type MySQL | Null | Description |
|---------|------------|------|-------------|
| id | INT | NON | Identifiant unique |
| date_control | DATETIME | NON | Date de la consommation |
| quantite_carburant | DECIMAL(10,2) | NON | Litres |
| cout | DECIMAL(10,2) | NON | Coût carburant (€) |
| id_vehicule | INT | NON | Référence véhicule |
| kilometrage_relever | INT | NON | Kilométrage relevé |
| type_carburant | VARCHAR(50) | NON | Essence, Diesel, etc. |
| notes | TEXT | OUI | Commentaire |
| assurance | DECIMAL(10,2) | NON | Coût assurance |
| entretien | DECIMAL(10,2) | NON | Coût entretien |
| peage | DECIMAL(10,2) | NON | Coût péage |

### Table `utilisateurs`

| Colonne | Type MySQL | Null | Description |
|---------|------------|------|-------------|
| id | INT | NON | Identifiant unique |
| nom | VARCHAR(100) | NON | Nom |
| prenom | VARCHAR(100) | NON | Prénom |
| username | VARCHAR(100) | NON | Identifiant de connexion |
| mot_de_passe | VARCHAR(255) | NON | Mot de passe hashé |
| role | VARCHAR(50) | NON | Admin ou Employe |

### Table `rapport`

| Colonne | Type MySQL | Null | Description |
|---------|------------|------|-------------|
| id | INT | NON | Identifiant unique |
| date_rapport | DATETIME | NON | Date du rapport |
| resultat | TEXT | NON | Contenu / résultat |
| id_consommation | INT | NON | Consommation liée |

---

*Document MCD / MLD / MPD — Fleet Manager. Dernière révision : juin 2025.*
