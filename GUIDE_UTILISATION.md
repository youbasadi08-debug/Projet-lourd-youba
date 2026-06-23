# Guide d'utilisation — Fleet Manager

## 1. Introduction

**Fleet Manager** est une application de gestion de flotte automobile. Elle permet de :

- Gérer les **véhicules** de l'entreprise
- Enregistrer les **consommations** (carburant, assurance, entretien, péage)
- Consulter et créer des **rapports**
- Gérer les **utilisateurs** (réservé aux administrateurs)

L'application est installée sur votre ordinateur (icône sur le bureau) et se connecte à une base de données en ligne pour stocker les informations.

---

## 2. Prérequis

Avant d'utiliser l'application, assurez-vous que :

- Votre ordinateur est sous **Windows 10** ou plus récent
- Vous avez une **connexion Internet** active (la base de données est distante)
- Un administrateur vous a fourni un **identifiant** et un **mot de passe**

---

## 3. Lancer l'application

1. Double-cliquez sur l'icône **Fleet Manager** sur le bureau (ou dans le menu Démarrer).
2. La fenêtre de **connexion** s'affiche.

Pour fermer complètement l'application, fermez le tableau de bord (la session se termine).

---

## 4. Connexion

![Écran de connexion]

| Champ | Description |
|-------|-------------|
| Nom d'utilisateur | Votre identifiant (ex. : `bouya`) |
| Mot de passe | Votre mot de passe personnel |

1. Saisissez votre identifiant et mot de passe.
2. Cliquez sur **Connexion**.

**En cas d'échec** : le message « Nom d'utilisateur ou mot de passe incorrect » s'affiche. Vérifiez vos identifiants ou contactez un administrateur.

**En cas de succès** : vous accédez au **tableau de bord** avec un message de bienvenue (votre prénom et votre rôle).

---

## 5. Tableau de bord

Le tableau de bord est le menu principal. Il affiche :

- Un bandeau de bienvenue : `Bienvenue, [Prénom] ([Rôle])`
- Un menu latéral avec les rubriques suivantes :

| Bouton | Description |
|--------|-------------|
| **Gestion Consommations** | Voir la liste des consommations |
| **Gestion Vehicules** | Voir et gérer les véhicules |
| **Ajouter Consommation** | Saisir une nouvelle consommation |
| **Nouveau Rapport** | Créer un rapport |
| **Rapports** | Consulter les rapports existants |
| **Gestion Utilisateurs** | Gérer les comptes (visible uniquement pour **Admin**) |

> **Note** : si vous êtes **Employé**, le bouton « Gestion Utilisateurs » n'apparaît pas.

---

## 6. Gestion des véhicules

**Accès** : Tableau de bord → **Gestion Vehicules**

### 6.1 Consulter la liste

Le tableau affiche tous les véhicules enregistrés (immatriculation, marque, modèle, kilométrage, etc.).

### 6.2 Rechercher un véhicule

- **Recherche rapide** : tapez dans le champ « Recherche » (immatriculation, marque ou modèle).
- **Recherche avancée** : utilisez les champs Marque, Énergie, Km max et le bouton **Rechercher**.

### 6.3 Ajouter un véhicule

1. Cliquez sur **AJOUTER**.
2. Remplissez le formulaire :
   - Immatriculation
   - Marque
   - Modèle
   - Kilométrage
   - Date d'achat
3. Cliquez sur **VALIDER**.

### 6.4 Modifier ou supprimer un véhicule

1. Sélectionnez une ligne dans le tableau.
2. Cliquez sur **MODIFIER** ou **SUPPRIMER**.

> **Restriction** : seuls les utilisateurs **Admin** peuvent modifier ou supprimer un véhicule. Les employés peuvent consulter la liste.

### 6.5 Fermer

Cliquez sur **FERMER** pour retourner au tableau de bord.

---

## 7. Gestion des consommations

**Accès** : Tableau de bord → **Gestion Consommations**

### 7.1 Consulter la liste

Le tableau affiche les consommations avec des libellés simples :

| Colonne affichée | Contenu |
|------------------|---------|
| Numero | Numéro de la consommation |
| Date | Date de la consommation |
| Quantite | Litres de carburant |
| Cout carburant | Montant du carburant |
| Vehicule | Identifiant du véhicule |
| Km initial | Kilométrage initial du véhicule |
| Km releve | Kilométrage relevé lors de la saisie |
| Carburant | Type (Essence, Diesel, GPL, etc.) |
| Note | Commentaire libre |
| Assurance | Coût assurance |
| Entretien | Coût entretien |
| Peage | Coût péage |

### 7.2 Ajouter une consommation depuis la liste

Cliquez sur **+ Ajouter** (en haut à droite) ou utilisez le menu **Ajouter Consommation** du tableau de bord.

### 7.3 Fermer

Cliquez sur **Fermer** pour retourner au tableau de bord.

---

## 8. Ajouter une consommation

**Accès** : Tableau de bord → **Ajouter Consommation**

### 8.1 Champs à remplir

| Champ | Obligatoire | Description |
|-------|-------------|-------------|
| Véhicule | Oui | Sélectionnez le véhicule dans la liste |
| Type de carburant | Oui | Essence, Diesel, GPL, Électrique, E85 |
| Quantité (L) | Oui | Nombre de litres |
| Coût (€) | Oui | Montant du carburant |
| Assurance | Oui | Montant assurance (0 si aucun) |
| Entretien | Oui | Montant entretien (0 si aucun) |
| Péage | Oui | Montant péage (0 si aucun) |
| Kilométrage | Oui | Kilométrage relevé |
| Date | Oui | Date de la consommation |
| Notes | Non | Commentaire libre |

### 8.2 Enregistrer

1. Vérifiez tous les champs.
2. Cliquez sur **ENREGISTRER**.
3. Un message « Consommation enregistrée » confirme le succès.

### 8.3 Annuler la saisie

Cliquez sur **ANNULER** pour effacer les champs sans fermer le formulaire.

### 8.4 Fermer

Cliquez sur **X** (en haut à droite) pour fermer sans enregistrer.

> **Astuce** : vous pouvez utiliser la virgule ou le point pour les montants (ex. : `45,50` ou `45.50`).

---

## 9. Rapports

### 9.1 Consulter les rapports

**Accès** : Tableau de bord → **Rapports**

1. Sélectionnez un **véhicule** dans la liste déroulante.
2. Choisissez une **date de début** et une **date de fin**.
3. Cliquez sur le bouton de filtrage.
4. Les rapports correspondants s'affichent dans le tableau.

**Voir le graphique** : double-cliquez sur une ligne du tableau pour ouvrir la vue graphique du rapport.

Si aucun rapport est trouvé, un message d'information s'affiche.

### 9.2 Créer un nouveau rapport

**Accès** : Tableau de bord → **Nouveau Rapport**

1. Sélectionnez un **véhicule**.
2. Saisissez le **résultat** du rapport (texte descriptif ou conclusion).
3. Enregistrez.

Le rapport est lié automatiquement à la dernière consommation enregistrée pour ce véhicule.

---

## 10. Gestion des utilisateurs (Admin uniquement)

**Accès** : Tableau de bord → **Gestion Utilisateurs**

Visible **uniquement** si votre rôle est **Admin**.

### 10.1 Consulter les utilisateurs

Le tableau liste : nom, prénom, identifiant, rôle.

### 10.2 Ajouter un utilisateur

1. Remplissez : Nom, Prénom, Identifiant, Mot de passe, Rôle.
2. Choisissez le rôle :
   - **Admin** : accès complet
   - **Employe** : accès limité (pas de gestion utilisateurs, pas de modification véhicules)
3. Cliquez sur **Ajouter**.

### 10.3 Modifier un utilisateur

1. Sélectionnez une ligne dans le tableau.
2. Modifiez les champs souhaités.
3. Cliquez sur **Modifier**.

### 10.4 Supprimer un utilisateur

1. Sélectionnez une ligne.
2. Cliquez sur **Supprimer**.
3. Confirmez si demandé.

---

## 11. Rôles et permissions

| Fonctionnalité | Admin | Employé |
|----------------|-------|---------|
| Connexion | Oui | Oui |
| Voir les véhicules | Oui | Oui |
| Ajouter un véhicule | Oui | Oui |
| Modifier / supprimer un véhicule | Oui | Non |
| Gestion consommations | Oui | Oui |
| Ajouter une consommation | Oui | Oui |
| Rapports (voir / créer) | Oui | Oui |
| Gestion utilisateurs | Oui | Non |

---

## 12. Mise à jour de l'application

Si une nouvelle version est disponible :

1. Fermez l'application.
2. Lancez le **nouvel installateur** fourni par votre administrateur.
3. Suivez les étapes d'installation (remplace l'ancienne version).
4. Relancez Fleet Manager depuis le bureau.

Vos données (véhicules, consommations, utilisateurs) restent en base ; seule l'application est mise à jour.

---

## 13. Résolution des problèmes courants

| Problème | Solution |
|----------|----------|
| « Erreur de connexion à la base de données » | Vérifiez votre connexion Internet. Contactez l'administrateur si le problème persiste. |
| « Nom d'utilisateur ou mot de passe incorrect » | Vérifiez identifiant/mot de passe. Demandez une réinitialisation à un Admin. |
| Impossible de modifier un véhicule | Votre rôle est peut-être « Employé ». Seul un Admin peut modifier/supprimer. |
| Bouton « Gestion Utilisateurs » absent | Normal pour un compte Employé. |
| Message lors de l'enregistrement d'une consommation | Vérifiez que tous les champs obligatoires sont remplis et que les montants sont des nombres valides. |
| L'application ne se met pas à jour | Fermez l'app, installez la nouvelle version via Inno Setup, puis relancez. |

---

## 14. Bonnes pratiques d'utilisation

1. **Déconnectez-vous** en fermant le tableau de bord après votre session.
2. **Saisissez le kilométrage** à chaque consommation pour des rapports fiables.
3. **Utilisez des notes** pour préciser le contexte (trajet, mission, etc.).
4. Les **Admin** doivent créer les comptes Employé et ne pas partager leur mot de passe.
5. En cas de doute sur un montant (assurance, entretien, péage), saisissez **0** plutôt que laisser le champ vide.

---

## 15. Résumé des parcours utilisateur

### Parcours Employé typique

```
Connexion → Ajouter Consommation → saisie → Enregistrer
         → Gestion Consommations → vérifier la liste
         → Rapports → filtrer par véhicule et période
```

### Parcours Admin typique

```
Connexion → Gestion Vehicules → ajouter/modifier le parc
         → Gestion Utilisateurs → créer comptes Employé
         → Ajouter Consommation / Rapports → supervision globale
```

---

*Guide d'utilisation Fleet Manager — WinFormsApp5. Dernière révision : juin 2025.*
