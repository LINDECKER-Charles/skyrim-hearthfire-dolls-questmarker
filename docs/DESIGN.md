# Décisions de conception

Ce qui a été décidé, par qui et pourquoi. Une entrée ajoutée ne se réécrit pas : une décision qui change en reçoit une
nouvelle.

## Demandé par le mainteneur (2027-01-01)

- Faire pour les poupées ce que Skyshards Quest Markers et Ducky Quest Markers font pour les éclats et les canards :
  **des quêtes affichables au journal**.
- **Regrouper les poupées par catégorie**, trois ou quatre par quête.
- **Trouver n'importe quelle poupée d'un groupe débloque la quête entière de ce groupe.**
- Un MCM pour **choisir ce qui s'affiche**, et pour **désactiver ou réactiver les marqueurs et les quêtes**.
- Reprendre les standards des mods précédents.

## Choix de réalisation

Faits pendant le développement pour répondre à ces demandes. Ils n'ont pas été arbitrés par le mainteneur et restent
ouverts.

| Choix | Raison |
|---|---|
| Les poupées sont celles d'Additional Hearthfire Dolls | C'est le mod de poupées à collectionner installé dans la liste du mainteneur. La demande ne nomme pas le mod. |
| 11 thèmes : 8 quêtes de 4, 3 quêtes de 3 | 41 poupées. Les thèmes suivent ce que les poupées représentent. Les 9 gardes se rangent par région. |
| Trois modes par quête : à la découverte, toujours, jamais | Le premier est la demande. Les deux autres servent à qui veut tout voir, ou ne plus voir une quête. |
| Une quête débloquée devient active | Sinon ses marqueurs ne se voient pas tant que le joueur n'ouvre pas le journal. Réglable. |
| La page Poupées cache le lieu tant que la quête est inconnue | La première poupée d'un groupe doit se trouver sans aide : c'est elle qui débloque. |
| Un groupe complet avant que sa quête ait été affichée n'en lance aucune | Sur une partie avancée, le journal annoncerait d'un coup plusieurs quêtes terminées. Le menu les compte comme terminées. |
| Cocher une poupée à la main | Une poupée rangée avant l'installation ne laisse aucune trace lisible par un script. |
| La détection se fait sur l'objet, pas sur la poupée posée | Une poupée déplacée par un autre mod, ou sortie d'un coffre, compte aussi. |
| Le marqueur part d'un ancrage du jeu, puis passe sur la poupée | Les poupées sont des références temporaires d'un plugin léger : le jeu peut ne pas les connaître avant d'avoir chargé leur cellule. |
| Les noms des poupées sont écrits dans nos textes | Une quête doit nommer une poupée que le jeu n'a pas encore en mémoire. Contrepartie : en dehors de l'anglais et du français, ils restent en anglais. |
| Aucun enregistrement d'Additional Hearthfire Dolls remplacé | Compatible avec son patch et ses traductions. C'est aussi la limite la plus sûre de ses permissions. |
| SKSE et SkyUI obligatoires | Le choix des quêtes et des marqueurs est le cœur du mod. |
| Aides du menu tenues en deux lignes | La zone d'aide de SkyUI fait 630 px de large. |
| Quatre lieux annoncés « près de » | Le jeu n'a pas de lieu utilisable pour l'endroit exact. |

Les lieux, les ancrages et l'ordre des poupées sont dans les propriétés d'un script, donc figés dans les sauvegardes à partir
de la première version publiée.

## Alternatives écartées

- **Forcer les alias sur les poupées dans le plugin** : lien vers une référence temporaire, qui peut être vide au lancement de
  la quête. Le marqueur manquerait.
- **Remplacer les cellules pour rendre les poupées persistantes** : il faudrait toucher à des enregistrements du mod
  d'origine, avec un conflit à chaque autre patch.
- **Ajouter un script aux poupées** : même défaut.
- **Une quête par châtellerie** : plus simple à suivre sur la carte, mais la demande parle de catégories.

## Essais en jeu

Aucun à ce jour. La liste à dérouler est dans [nexus/README.md](nexus/README.md). Les contrôles de `docs/verification.md`
portent sur les fichiers.

## Essai de la 0.1.0 et demandes du mainteneur (2027-01-02)

Le mainteneur a essayé la 0.1.0 dans sa partie et a relevé deux points :

- Le menu n'a pas le style des deux autres mods de la série : un sélecteur à trois modes par quête, au lieu d'une case. Il
  demande de **cocher ou décocher les quêtes** que l'on veut avoir, de **pouvoir désactiver le système de quêtes**, et
  d'**aligner ce mod** sur les autres.
- **Les poupées déposées au château de Skystone ne sont pas comptées.** Elles doivent l'être.

La demande d'origine reste : la première poupée trouvée d'un groupe débloque sa quête.

### Choix de réalisation de la 0.2.0

Non arbitrés par le mainteneur.

| Choix | Raison |
|---|---|
| Comportement repris de Way Stones Quest Markers | Le plus proche des deux : une case par quête, un interrupteur général, un déblocage à la première trouvaille qui se désactive, tout afficher, tout masquer, oublier mes choix. Remplace les trois modes de la 0.1.0. |
| Un choix fait à la main l'emporte sur les trouvailles, jusqu'à « Oublier mes choix » | Une quête décochée ne doit pas revenir à la trouvaille suivante. |
| La page Marqueurs et « Suivre les nouvelles quêtes » restent | Les deux autres mods ne les ont pas. Mais couper les marqueurs fait partie de la demande d'origine, et ce sont déjà des cases. |
| Les lieux d'un groupe se cachent de nouveau quand sa quête est décochée | Une seule règle pour la page Poupées, celle de Way Stones. |
| Une poupée décochée à la main le reste jusqu'à ce qu'on la ramasse | Sinon le château la recompterait à chaque chargement. |
| Le coffre du château est lu sans dépendance : ni master, ni propriété | Better Skystone Castle est facultatif. |

Le coffre corrige une raison donnée plus haut : une poupée rangée avant l'installation laisse une trace quand elle est
exposée dans Better Skystone Castle. Rangée ailleurs, elle se coche toujours à la main.

La 0.2.0 n'a pas encore été essayée en jeu.
