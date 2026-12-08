# Plan de Pilotage & Gouvernance — AuditStream

## 1. Organisation de l'équipe et Matrice RACI

Le projet est piloté selon une organisation agile inspirée de Scrum, adaptée à une équipe restreinte avec une répartition claire des responsabilités.

### Rôles identifiés
* **Product Owner / Sponsor métier (PO)** : Définit la vision produit, priorise le backlog selon la valeur métier et valide les critères d'acceptation.
* **Lead Développeur / Architecte (Lead Dev)** : Porte les choix d'architecture Clean Architecture, garantit la qualité logicielle, la sécurité et la pipeline CI/CD.
* **Développeur Fullstack / UI (Dev)** : Implémente les cas d'usage applicatifs, les parseurs streaming et l'interface utilisateur WPF/MVVM.
* **Référent Qualité / Tests (QA)** : Rédige les scénarios de tests unitaires et d'intégration, vérifie la couverture de code et valide la non-régression avant la livraison.

### Matrice RACI des livrables

> **Légende :** **R** = *Responsible* (Réalise) | **A** = *Accountable* (Approuve / Décide) | **C** = *Consulted* (Consulté) | **I** = *Informed* (Informé)

| Livrable / Activité | Product Owner | Lead Dev | Dev | QA |
| :--- | :---: | :---: | :---: | :---: |
| Cadrage fonctionnel & Backlog produit | **A / R** | **C** | **I** | **I** |
| Architecture technique & ADR (`ARCHITECTURE.md`) | **I** | **A / R** | **C** | **I** |
| Pipeline CI/CD & règles de merge GitFlow | **I** | **A / R** | **C** | **C** |
| Modélisation du Domaine (`AuditStream.Domain`) | **C** | **A** | **R** | **I** |
| Parseurs Streaming CSV/XML & Sécurité | **I** | **A** | **R** | **C** |
| Interface utilisateur & Ergonomie | **A** | **C** | **R** | **C** |
| Tests automatisés & Couverture de code | **I** | **A** | **C** | **R** |
| Recette fonctionnelle & Release `v1.0.0` | **A** | **R** | **I** | **R** |

---

## 2. Inclusion et Adaptation des postes de travail

Afin de garantir l'équité d'accès et l'efficacité de chaque membre de l'équipe, des mesures d'aménagement organisationnel et technique sont intégrées dès le lancement du projet :

| Profil / Besoin spécifique | Aménagement organisationnel | Aménagement technique & outillage |
| :--- | :--- | :--- |
| **Déficience visuelle légère / Fatigue oculaire** | Limitation des créneaux de revue de code continue à 45 min avec pauses visuelles ; documentation structurée en Markdown sans surcharge visuelle. | Thèmes sombres à fort contraste dans Visual Studio et GitHub ; zoom typographique >= 125 % ; UI de l'application conçue avec contrastes élevés (ratio WCAG AA) et navigation clavier complète. |
| **Trouble musculo-squelettique (TMS) / Mobilité réduite** | Télétravail flexible et rituels asynchrones privilégiés via GitHub Issues/Projects pour éviter les déplacements contraignants. | Poste ergonomique (clavier mécanique split, souris verticale, écran réglable) ; raccourcis clavier complets dans l'IDE et dans l'interface desktop AuditStream. |
| **Troubles de l'attention (TDAH) / Surcharge cognitive** | Découpage strict des User Stories en tâches atomiques (< 1 journée) avec critères d'acceptation explicites ; rituels courts (Daily de 15 min max). | Tableaux Kanban visuels limitant le *Work In Progress* (WIP max 3 tickets en cours) ; feedback immédiat automatisé par les tests unitaires et la CI. |

---

## 3. Rituels Agiles et Suivi de l'avancement

### Cadence des rituels
* **Sprint Planning (début de semaine — 30 min)** : Sélection des User Stories depuis le backlog priorisé vers la colonne *Ready* du tableau GitHub Projects.
* **Point d'avancement quotidien / asynchrone (10 min)** : Mise à jour de l'avancement des tickets (*In progress*, *In review*), identification immédiate des blocages techniques.
* **Revue & Rétrospective de fin d'itération (30 min)** : Démonstration des fonctionnalités mergées sur `develop`, vérification de la couverture de tests et ajustement des pratiques (ex. : affinage des conventions de nommage BDD et des règles de branche).

### Indicateurs de pilotage (KPI)
* **Vélocité & Complétion :** Ratio User Stories terminées (*Done*) vs engagées par itération.
* **Qualité continue :** 100 % des Pull Requests validées par la pipeline GitHub Actions (`dotnet build` + `dotnet test` sans erreur).
* **Couverture de code :** Suivi automatique via Coverlet sur les couches `Domain` et `Application` (objectif >= 80 %).
* **Dette technique & Sécurité :** Zéro alerte critique sur les dépendances NuGet et respect strict des règles OWASP identifiées dans le cadrage.

---

## 4. Plan de Gestion des Risques & Escalade

| Risque identifié | Probabilité | Impact | Mesure préventive | Plan d'action en cas de survenance |
| :--- | :---: | :---: | :--- | :--- |
| **Saturation mémoire sur gros fichiers (> 500 Mo)** | Moyenne | Élevé | Interdiction de `File.ReadAllLines` ; usage exclusif de `StreamReader` / `XmlReader` et `IAsyncEnumerable<T>`. | Profilage mémoire via Visual Studio Diagnostic Tools et réduction de la taille des tampons de lecture. |
| **Injection de formules CSV à l'export** | Moyenne | Élevé | Échappement systématique des préfixes interprétables par les tableurs lors de l'export et tests unitaires dédiés. | Blocage de la release par la CI et patch correctif prioritaire sur branche `fix/*`. |
| **Dérive du périmètre fonctionnel (*Scope Creep*)** | Moyenne | Moyen | Priorisation stricte MoSCoW ; toute demande hors périmètre v1 est placée en backlog v2. | Arbitrage immédiat avec le Product Owner lors du point hebdomadaire. |
| **Régression lors d'une évolution métier** | Faible | Élevé | Suite de tests unitaires automatisés sur chaque PR et protection de la branche `develop`. | Rollback via `git revert` du commit de merge incriminé et ajout d'un test de non-régression. |