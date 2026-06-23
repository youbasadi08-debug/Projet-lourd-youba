# Diagramme de Gantt — Fleet Manager

**Source** : Cahier des charges Fleet Manager  
**Type** : Projet individuel  
**Langage** : C# (application lourde WinForms) · **SGBD** : MySQL  
**Période officielle** : **03 novembre 2025** → **24 novembre 2025** (22 jours calendaires)

---

## 1. Synthèse des phases (CDC section 8)

| Phase CDC | Durée estimée (CDC) | Description |
|-----------|---------------------|-------------|
| Analyse et conception | 4 heures | Besoins + modèle de données |
| Développement | 2 jours | Modules principaux |
| Tests et validation | 4 heures | Corrections et optimisation |
| Rédaction du rapport | 2 jours | Documentation + soutenance |

Les durées du CDC sont des **charges de travail**. Le calendrier ci-dessous les étale sur la période complète du projet, avec décomposition des modules fonctionnels (section 3 du CDC).

---

## 2. Diagramme de Gantt (Mermaid)

```mermaid
gantt
    title Fleet Manager — Planification (03/11/2025 → 24/11/2025)
    dateFormat YYYY-MM-DD
    axisFormat %d/%m

    section Analyse et conception
    Définition des besoins           :a1, 2025-11-03, 2d
    MCD / MLD et architecture        :a2, after a1, 2d

    section Développement
    Connexion BDD et structure projet :d0, 2025-11-07, 1d
    Module Sécurité (auth, rôles)     :d1, after d0, 3d
    Module Véhicules (CRUD)           :d2, after d1, 3d
    Module Suivi (carburant, km)      :d3, after d2, 3d
    Module Statistiques et rapports   :d4, after d3, 3d
    Interfaces (login, dashboard)     :d5, after d4, 2d

    section Tests et validation
    Tests fonctionnels                :t1, 2025-11-19, 1d
    Corrections et optimisation       :t2, after t1, 1d

    section Rédaction du rapport
    Documentation technique           :r1, 2025-11-21, 1d
    Guide utilisateur et rapport      :r2, after r1, 2d
    Préparation soutenance            :r3, after r2, 1d
```

---

## 3. Calendrier détaillé

| Tâche | Début | Fin | Durée | Phase CDC | Livrable |
|-------|-------|-----|-------|-----------|----------|
| Définition des besoins | 03/11/2025 | 04/11/2025 | 2 j | Analyse | Spécifications fonctionnelles |
| MCD / MLD et architecture | 05/11/2025 | 06/11/2025 | 2 j | Analyse | MCD, MLD, choix WinForms + DAO |
| Connexion BDD MySQL | 07/11/2025 | 07/11/2025 | 1 j | Développement | `DbConnector`, tables SQL |
| Module Sécurité | 08/11/2025 | 10/11/2025 | 3 j | Développement | Login, utilisateurs, rôles Admin/Employé |
| Module Véhicules | 11/11/2025 | 13/11/2025 | 3 j | Développement | CRUD véhicules, fiches |
| Module Suivi | 14/11/2025 | 16/11/2025 | 3 j | Développement | Consommations, kilométrage |
| Module Statistiques | 17/11/2025 | 18/11/2025 | 2 j | Développement | Rapports, graphiques |
| Interfaces principales | 19/11/2025 | 19/11/2025 | 1 j | Développement | Dashboard, navigation |
| Tests fonctionnels | 20/11/2025 | 20/11/2025 | 1 j | Tests | Scénarios de test |
| Corrections et optimisation | 21/11/2025 | 21/11/2025 | 1 j | Tests | Version stable |
| Documentation technique | 22/11/2025 | 22/11/2025 | 1 j | Rapport | Doc technique |
| Rapport projet + guide | 23/11/2025 | 23/11/2025 | 1 j | Rapport | Rapport + guide utilisateur |
| Préparation soutenance | 24/11/2025 | 24/11/2025 | 1 j | Rapport | Diaporama, démo |

---

## 4. Vue chronologique (ASCII)

```
Nov 2025
03 ████ Analyse (besoins)
04 ████ Analyse (besoins)
05 ████ MCD / MLD / architecture
06 ████ MCD / MLD / architecture
07 ██ Connexion BDD
08 ████ Module Sécurité
09 ████ Module Sécurité
10 ████ Module Sécurité
11 ████ Module Véhicules
12 ████ Module Véhicules
13 ████ Module Véhicules
14 ████ Module Suivi
15 ████ Module Suivi
16 ████ Module Suivi
17 ███ Module Statistiques
18 ███ Module Statistiques
19 ██ Interfaces / Dashboard
20 ██ Tests fonctionnels
21 ██ Corrections
22 ██ Documentation
23 ██ Rapport + guide
24 ██ Soutenance
```

---

## 5. Jalons (milestones)

| Date | Jalon |
|------|--------|
| **06/11/2025** | Conception terminée (MCD/MLD validés) |
| **10/11/2025** | Authentification et sécurité opérationnelle |
| **13/11/2025** | Module Véhicules terminé |
| **16/11/2025** | Module Suivi terminé |
| **19/11/2025** | Application fonctionnelle complète |
| **21/11/2025** | Version testée et validée |
| **24/11/2025** | **Livraison finale** (rapport + soutenance) |

---

## 6. Correspondance modules CDC ↔ tâches Gantt

| Module CDC (section 3) | Tâches du Gantt |
|------------------------|-----------------|
| Module Véhicules | Module Véhicules (CRUD) |
| Module Suivi | Module Suivi (carburant, km) |
| Module Statistiques | Module Statistiques et rapports |
| Module Sécurité | Module Sécurité + connexion |
| Écrans UI (section 7) | Interfaces + Dashboard |

---

## 7. Charge de travail vs calendrier

| Phase CDC | Charge CDC | Jours calendaires alloués |
|-----------|------------|---------------------------|
| Analyse et conception | 4 h | 4 jours (03–06) |
| Développement | 2 j | 13 jours (07–19) |
| Tests et validation | 4 h | 2 jours (20–21) |
| Rédaction du rapport | 2 j | 3 jours (22–24) |

La charge réelle du développement (application complète) justifie une allocation calendaire plus large que les « 2 jours » mentionnés dans le CDC, tout en respectant la date de fin **24/11/2025**.

---

*Diagramme de Gantt généré à partir du cahier des charges Fleet Manager (CDC_Fleet_Manager).*
