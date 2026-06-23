# Documentation technique — Fleet Manager (WinFormsApp5)

## 1. Présentation

**Fleet Manager** est une application de bureau Windows pour la gestion d'une flotte de véhicules : parc automobile, consommations (carburant et coûts associés), rapports et utilisateurs.

| Élément | Valeur |
|--------|--------|
| Nom du projet | WinFormsApp5 |
| Namespace principal | `FleetManager` |
| Type d'application | Windows Forms (WinExe) |
| Framework | .NET 8.0 (`net8.0-windows`) |
| Base de données | MySQL (hébergée, accès distant) |
| Distribution | Installateur Inno Setup (exécutable sur le bureau) |

---

## 2. Stack technique

### 2.1 Langages et runtime

- **C#** avec nullable reference types activés
- **.NET 8** pour Windows Desktop

### 2.2 Bibliothèques externes

| Package | Version | Usage |
|---------|---------|--------|
| `MySqlConnector` | 2.4.0 | Connexion et requêtes MySQL |
| `Guna.UI2.WinForms` | 2.0.4.7 | Composants UI (selon formulaires) |
| `WinForms.DataVisualization` | 1.10.0 | Graphiques dans les rapports |

### 2.3 Outils de développement et déploiement

- Visual Studio 2022 / Cursor
- Inno Setup (création de l'installateur pour le bureau)
- Publication possible via profil `FolderProfile` (`Properties/PublishProfiles/`)

---

## 3. Architecture logicielle

L'application suit une architecture en couches simple, proche du pattern **MVC** :

```
┌─────────────────────────────────────────┐
│              Views (WinForms)           │  Interface utilisateur
├─────────────────────────────────────────┤
│         Models + Session                │  Données métier / session
├─────────────────────────────────────────┤
│              DAO                        │  Accès données (SQL)
├─────────────────────────────────────────┤
│         DbConnector                     │  Connexion MySQL
├─────────────────────────────────────────┤
│         Base MySQL                      │  Persistance
└─────────────────────────────────────────┘
```

### 3.1 Point d'entrée

Fichier : `Program.cs`

- Configure WinForms (`EnableVisualStyles`)
- Lance `LoginForm` au démarrage
- Après authentification réussie → `DashboardForm`

### 3.2 Couche Modèles (`Models/`)

| Fichier | Description |
|---------|-------------|
| `VehiculeModel.cs` | Véhicule (immatriculation, marque, modèle, kilométrage, date d'achat, énergie) |
| `ConsommationModel.cs` | Consommation (carburant, coûts, kilométrage, assurance, entretien, péage) |
| `UtilisateurModel.cs` | Utilisateur (nom, prénom, identifiant, mot de passe, rôle) |
| `RapportModel.cs` | Rapport lié à une consommation |
| `Session.cs` | Utilisateur connecté et vérification du rôle Admin |
| `FlotteVehicules.cs` | Logique métier complémentaire sur la flotte |

### 3.3 Couche DAO (`DAO/`)

Chaque DAO encapsule les requêtes SQL pour une entité :

| DAO | Table(s) principale(s) | Opérations |
|-----|------------------------|------------|
| `VehiculeDAO` | `vehicule` | Add, Update, Delete, GetAll, recherche |
| `ConsommationDAO` | `consommation` | Add, GetAll, GetById, GetLastConsommationIdByVehiculeId |
| `UtilisateurDAO` | `utilisateurs` | Add, Authenticate, GetAll, Update, Delete |
| `RapportDAO` | `rapport` | Add, GetByVehicule, GetByVehiculeAndDate |

Connexion centralisée : `DAO/DbConnector.cs` (namespace `FleetManager.Data`).

> **Sécurité** : la chaîne de connexion est définie en dur dans `DbConnector.cs`. En production, préférer un fichier de configuration ou des variables d'environnement, sans exposer les identifiants dans le code source.

### 3.4 Couche Vues (`Views/`)

| Formulaire | Rôle |
|------------|------|
| `LoginForm` | Authentification |
| `DashboardForm` | Menu principal / navigation |
| `VehiculeList` | Liste et recherche des véhicules |
| `VehiculeForm` | Ajout / modification d'un véhicule |
| `ConsommationList` | Liste des consommations |
| `ConsommationForm` | Saisie d'une consommation |
| `RapportListeView` | Consultation des rapports par véhicule et période |
| `RapportDetailView` | Création d'un nouveau rapport |
| `RapportGrapheView` | Visualisation graphique d'un rapport |
| `UtilisateurList` | Gestion des utilisateurs (Admin) |

Les fichiers `*.Designer.cs` contiennent la définition des contrôles UI ; les fichiers `*.cs` associés contiennent la logique.

---

## 4. Structure du projet

```
WinFormsApp5/
├── Program.cs                 # Point d'entrée
├── WinFormsApp5.csproj        # Configuration du projet
├── DAO/                       # Accès données
├── Models/                    # Modèles métier
├── Views/                     # Formulaires WinForms
├── Properties/                # Profils de publication
├── bin/                       # Exécutables compilés
│   ├── Debug/net8.0-windows/
│   └── Release/net8.0-windows/
└── obj/                       # Fichiers temporaires de build
```

---

## 5. Schéma de la base de données

Base MySQL hébergée (connexion distante via `DbConnector`).

### 5.1 Table `vehicule`

| Colonne | Type (logique) | Description |
|---------|----------------|-------------|
| `id` | INT | Clé primaire |
| `immatriculation` | VARCHAR | Numéro d'immatriculation |
| `marque` | VARCHAR | Marque |
| `modele` | VARCHAR | Modèle |
| `kilometrage` | INT | Kilométrage actuel |
| `date_de_achat` | DATE | Date d'achat |

### 5.2 Table `consommation`

| Colonne | Type (logique) | Description |
|---------|----------------|-------------|
| `id` | INT | Clé primaire |
| `date_control` | DATETIME | Date de la consommation |
| `quantite_carburant` | DECIMAL | Quantité en litres |
| `cout` | DECIMAL | Coût du carburant |
| `id_vehicule` | INT | Référence véhicule |
| `kilometrage_relever` | INT | Kilométrage relevé |
| `type_carburant` | VARCHAR | Essence, Diesel, GPL, etc. |
| `notes` | TEXT | Commentaires |
| `assurance` | DECIMAL | Coût assurance (optionnel en BDD) |
| `entretien` | DECIMAL | Coût entretien (optionnel en BDD) |
| `peage` | DECIMAL | Coût péage (optionnel en BDD) |

Migration pour les colonnes supplémentaires :

```sql
ALTER TABLE consommation
    ADD COLUMN assurance DECIMAL(10,2) NOT NULL DEFAULT 0,
    ADD COLUMN entretien DECIMAL(10,2) NOT NULL DEFAULT 0,
    ADD COLUMN peage DECIMAL(10,2) NOT NULL DEFAULT 0;
```

Le DAO détecte automatiquement la présence de ces colonnes et s'adapte si elles n'existent pas encore.

### 5.3 Table `utilisateurs`

| Colonne | Description |
|---------|-------------|
| `id` | Clé primaire |
| `nom` | Nom |
| `prenom` | Prénom |
| `username` | Identifiant de connexion |
| `mot_de_passe` | Mot de passe hashé (SHA-256) |
| `role` | `Admin` ou `Employe` |

### 5.4 Table `rapport`

| Colonne | Description |
|---------|-------------|
| `id` | Clé primaire |
| `date_rapport` | Date du rapport |
| `resultat` | Texte / résultat du rapport |
| `id_consommation` | Lien vers une consommation |

---

## 6. Sécurité et gestion des rôles

### 6.1 Authentification

- Formulaire : `LoginForm`
- Méthode : `UtilisateurDAO.Authenticate(username, password)`
- Le mot de passe est hashé en **SHA-256** avant comparaison en base
- En cas de succès : `Session.UtilisateurConnecte` est rempli

### 6.2 Rôles

Définis dans `Session.cs` :

| Rôle | Droits |
|------|--------|
| **Admin** | Tous les modules + gestion utilisateurs + modification/suppression véhicules |
| **Employe** | Consommations, rapports, consultation véhicules (modification/suppression limitées) |

Règles appliquées dans :

- `DashboardForm.ApplyRoleRules()` — masque « Gestion Utilisateurs » si non Admin
- `VehiculeList.ApplyRoleRules()` — désactive modifier/supprimer pour non Admin

---

## 7. Flux fonctionnels principaux

### 7.1 Connexion

```
LoginForm → UtilisateurDAO.Authenticate → Session.UtilisateurConnecte → DashboardForm
```

### 7.2 Ajout d'une consommation

```
ConsommationForm → validation champs → ConsommationModel → ConsommationDAO.Add → MySQL
```

Champs saisis : véhicule, type carburant, quantité, coût, assurance, entretien, péage, kilométrage, date, notes.

### 7.3 Création d'un rapport

```
RapportDetailView → sélection véhicule → dernière consommation du véhicule → RapportDAO.Add
```

### 7.4 Consultation des rapports

```
RapportListeView → filtre par véhicule + dates → RapportDAO.GetByVehiculeAndDate
Double-clic → RapportGrapheView (graphique)
```

---

## 8. Compilation et exécution

### 8.1 En développement

```powershell
cd WinFormsApp5
dotnet build -c Release
.\bin\Release\net8.0-windows\WinFormsApp5.exe
```

### 8.2 Prérequis machine

- Windows 10 ou supérieur
- Runtime .NET 8 Desktop (inclus si publish self-contained)
- Accès réseau à la base MySQL distante
- Connexion Internet si la BDD est hébergée en ligne

---

## 9. Déploiement (Inno Setup)

L'application distribuée sur le bureau est générée via Inno Setup, pas directement depuis Visual Studio.

**Workflow de mise à jour :**

1. Modifier le code source
2. `dotnet build -c Release`
3. Compiler l'installateur Inno Setup (script `.iss`)
4. Lancer le nouvel installateur → remplace l'ancienne version

Points importants pour Inno Setup :

- Conserver le même `AppId` entre versions
- Utiliser `Flags: ignoreversion` pour remplacer les fichiers
- Pointer `Source` vers `bin\Release\net8.0-windows\`

Les données MySQL ne sont pas effacées lors d'une mise à jour de l'application.

---

## 10. Gestion des erreurs

- Erreurs SQL : affichées via `MessageBox` dans les DAO
- Connexion BDD : message explicite si `GetOpenConnection()` échoue
- Validation formulaires : contrôles avant appel DAO (champs obligatoires, formats numériques)

---

## 11. Évolutions récentes documentées

Voir `NOTE_CHANGEMENTS_CONSOMMATION.md` pour :

- Ajout des champs assurance, entretien, péage
- Adaptation du DAO (compatibilité ancienne/nouvelle structure BDD)
- Renommage des en-têtes du tableau consommations (libellés utilisateur dans `ConsommationList`)

---

## 12. Maintenance et bonnes pratiques

1. **Ne pas committer** les mots de passe dans `DbConnector.cs` (utiliser configuration externe).
2. **Tester** via `bin\Release\` avant chaque build Inno Setup.
3. **Fermer l'application** avant rebuild (évite le verrouillage de `WinFormsApp5.exe`).
4. **Sauvegarder la base MySQL** avant migrations SQL.
5. **Incémenter** `AppVersion` dans Inno Setup pour tracer les versions installées.

---

## 13. Contacts et support technique

| Sujet | Action |
|-------|--------|
| Erreur de connexion BDD | Vérifier serveur MySQL, identifiants, réseau |
| Colonne manquante | Exécuter migration SQL correspondante |
| Build échoué (fichier verrouillé) | Fermer l'application en cours d'exécution |
| Mise à jour bureau | Rebuild + nouvel installateur Inno Setup |

---

*Document généré pour le projet Fleet Manager (WinFormsApp5). Dernière révision : juin 2025.*
