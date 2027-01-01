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
