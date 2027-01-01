# Publication sur Nexus Mods

Aucune page n'existe encore. Ce dossier tient ce qui va dans chaque champ du formulaire.

| Fichier | Champ Nexus |
|---|---|
| `summary.txt` | *Brief overview* (350 caractères au plus) |
| `description.bbcode` | *Description*, éditeur en BBCode |
| `file-description.txt` | Description du fichier (255 caractères au plus) |
| `requirements.md` | Prérequis, catégorie, tags |
| `permissions.md` | *Permissions & credits* |
| `../../.github/CHANGELOG.md` | *Changelogs* |
| `../images/nexus-cover.jpg`, `nexus-header.jpg` | Couverture et bandeau |
| `../images/dolls-by-quest.png`, `dolls-map.png`, `illustration-*.png` | Galerie |

Les images de la description se chargent depuis la branche `main` : ne pas les renommer une fois la page en ligne. Les
`illustration-*.png` sont des maquettes, pas des captures : le dire en légende, et les remplacer par des captures prises en
jeu.

## Avant la première publication

La 0.1.0 n'est publiée que sur GitHub. La page Nexus attend la 1.0.0.

1. Essai en jeu, liste ci-dessous, et corrections éventuelles.
2. Passer `ModInfo.Version` et `HFDQM_Tracker.Version()` à `1.0.0`, puis `build`.
3. Dater une section `1.0.0` dans `.github/CHANGELOG.md`, retirer l'avertissement des deux README, puis fusionner dans
   `main` : la CI publie la release GitHub `v1.0.0` et son archive.
4. Créer la page, y déposer l'archive **de cette release**, et remplir la déclaration de contenu du formulaire, exacte et
   complète. Publier.
5. Reporter l'adresse de la page et les identifiants dans `release/nexus.json`, poser le secret `NEXUS_API_KEY` dans
   l'environnement `nexus-mods`, puis la variable `NEXUS_PUBLISH=true` : les versions suivantes partent seules.

## Essai en jeu

Pour aller vite, en console : `help "doll" 4 misc` donne les FormID des poupées, `player.additem <FormID> 1` en ajoute une.

- [ ] Partie sans poupée : le message d'accueil s'affiche, le menu s'ouvre, les trois pages sont remplies, tous les lieux sont
  en `???`.
- [ ] Ramasser une poupée : sa quête entre au journal, active, avec un objectif par poupée du groupe. Celui de la poupée
  ramassée est coché, les autres ont un marqueur.
- [ ] Aller à une autre poupée du groupe : le marqueur est sur elle, puis disparaît quand on la ramasse.
- [ ] Une poupée en intérieur : le marqueur mène à la porte, puis à la poupée.
- [ ] La poupée de Griffenoire : la carte montre une entrée à la surface.
- [ ] Trouver la dernière poupée du groupe : la quête passe dans les terminées, sans marqueur restant.
- [ ] Mode *Jamais*, puis *À la découverte* : la quête quitte le journal, revient, garde les poupées trouvées.
- [ ] Mode *Toujours* sur un groupe inconnu : la quête arrive sans poupée trouvée.
- [ ] *Quêtes dans le journal* décoché, puis recoché : mêmes quêtes qu'avant.
- [ ] Marqueurs coupés pour une quête, puis pour toutes, puis remis : le journal garde les objectifs.
- [ ] *Afficher toutes les quêtes* : la file de messages à l'écran reste supportable.
- [ ] Page Poupées : cocher une poupée d'une quête affichée, fermer le menu, la décocher, fermer le menu. Son objectif se
  coche, puis revient avec son marqueur.
- [ ] *Suivre les nouvelles quêtes* décoché, aucune quête active : une quête de poupées qui apparaît reste inactive.
- [ ] Ramasser une poupée d'un groupe affiché, les 11 quêtes étant visibles : le marqueur disparaît en quelques secondes.
- [ ] Poser une poupée trouvée, la reprendre, la ranger dans un coffre : rien ne change.
- [ ] Sauvegarder pendant qu'une quête s'affiche, recharger : rien en double, rien de perdu.
- [ ] Sauvegarde qui a déjà des poupées dans l'inventaire : elles sont comptées en quelques secondes.
- [ ] Nouvelle partie : le message d'accueil attend la fin de l'introduction.
- [ ] Jeu en français : textes, accents, noms des lieux.
