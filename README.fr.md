<p align="center"><img src="docs/images/banner.png" alt="Hearthfire Dolls Quest Markers : quêtes de journal et marqueurs pour les 41 poupées d'Additional Hearthfire Dolls" width="100%"></p>

# <img src="docs/images/logo.png" alt="" width="48" align="top"> Hearthfire Dolls Quest Markers

[English](README.md) | **Français**

[![License: GPL-3.0-or-later](https://img.shields.io/badge/license-GPL--3.0--or--later-blue.svg)](LICENSE)

Des quêtes de journal pour [Additional Hearthfire Dolls](https://www.nexusmods.com/skyrimspecialedition/mods/46930) de
Kelretu, pour Skyrim Special Edition. Ses 41 poupées sont réparties en 11 quêtes de 3 ou 4 poupées, par thème. Trouvez
n'importe laquelle : la quête de son groupe entre au journal, avec un marqueur de carte et de boussole sur chaque poupée
restante.

> **Version 0.2.0, pas encore essayée en jeu.** Ses fichiers sont contrôlés, son comportement en partie ne l'est pas.
> Gardez une sauvegarde d'avant l'installation. La version 1.0.0 suivra ces essais.

## Fonctions

- 11 quêtes, chacune débloquée par la première poupée trouvée dans son groupe.
- Un objectif et un marqueur par poupée. Ramasser la poupée règle les deux.
- Une case par quête : cochée, la quête est là tout de suite ; décochée, elle est masquée. Le déblocage par la première
  poupée se désactive.
- Les marqueurs se coupent pour une quête ou pour toutes. Le journal dit toujours où est chaque poupée.
- Un interrupteur sort toutes les quêtes de poupées du journal. Vos poupées restent comptées.
- Une page liste les 41 poupées : on y coche celles trouvées avant d'installer ce mod.

<p align="center"><img src="docs/images/dolls-by-quest.png" alt="Les 11 quêtes et leurs poupées" width="100%"></p>

## Prérequis

- Skyrim Special Edition ou Anniversary Edition.
- [Additional Hearthfire Dolls](https://www.nexusmods.com/skyrimspecialedition/mods/46930).
- [SKSE64](https://www.nexusmods.com/skyrimspecialedition/mods/30379) et
  [SkyUI](https://www.nexusmods.com/skyrimspecialedition/mods/12604).

Le plugin est léger (drapeau ESL) : il ne prend pas de place de plugin ordinaire.

## Installation

1. Installer Additional Hearthfire Dolls, puis l'archive de la
   [dernière version](https://github.com/LINDECKER-Charles/skyrim-hearthfire-dolls-questmarker/releases/latest), avec MO2 ou
   Vortex.
2. Activer `HearthfireDollsQuestMarkers.esp` et le charger **après** `AdditionalHearthfireDolls.esp`, son master. LOOT le
   range ainsi.
3. En jeu, trouver une poupée. Sa quête apparaît un instant plus tard.

Le mod s'ajoute à une partie en cours. Les poupées que vous portez sont comptées aussitôt, comme celles exposées dans
[Better Skystone Castle](https://github.com/LINDECKER-Charles/Skyrim-Better-Skystone-Castle). Celles déjà rangées
ailleurs ne le sont pas : cochez-les dans la page **Poupées** du menu. Un groupe déjà complet est *Terminé* dans le menu et
n'ajoute rien au journal.

## Le menu

Dans le menu de configuration des mods, **Hearthfire Dolls Quest Markers**. Les changements s'appliquent à la fermeture du
menu et sont gardés dans la sauvegarde.

| Page Quêtes | Effet |
|---|---|
| Quêtes dans le journal | Actif par défaut. Décoché : les quêtes de poupées quittent le journal, avec leurs marqueurs. Vos choix sont gardés. |
| Débloquer à la première trouvée | Actif par défaut. La première poupée trouvée d'un groupe lance sa quête. Décoché : seules les quêtes que vous cochez s'affichent. |
| Suivre les nouvelles quêtes | Actif par défaut. Une quête qui apparaît devient active : ses marqueurs se voient aussitôt. |
| Afficher toutes les quêtes, Masquer toutes les quêtes | Coche ou décoche les 11 quêtes. |
| Oublier mes choix | Les quêtes cochées ou décochées à la main suivent de nouveau vos trouvailles. |
| Quêtes affichées | Une case par quête. Cochée, la quête se débloque tout de suite ; décochée, elle est masquée, quoi que vous trouviez ensuite. Une quête finie indique *Terminée*. |

| Page Marqueurs | Effet |
|---|---|
| Marqueurs sur carte et boussole | Actif par défaut. Décoché : plus aucun marqueur, les quêtes restent au journal. |
| Marqueurs de chaque quête | La même chose, quête par quête. |

La page **Poupées** liste les 41 poupées par quête. Une poupée indique *Trouvée*, ou le lieu où elle attend, ou *???* tant
que sa quête n'est pas débloquée. Sélectionnez-en une pour la marquer trouvée ou non trouvée. Marquée non trouvée, elle le
reste jusqu'à ce que vous la ramassiez de nouveau.

<p align="center"><img src="docs/images/illustration-mcm-quests.png" alt="La page Quêtes du menu, en anglais" width="49%"> <img src="docs/images/illustration-journal.png" alt="Une quête de poupées dans le journal, en anglais" width="49%"></p>

## Langues

Les textes du mod, noms des poupées compris, sont en anglais et en français. Les autres langues du jeu reçoivent les textes
anglais, sauf les noms des lieux, qui viennent du jeu. Pour en ajouter une : [CONTRIBUTING](.github/CONTRIBUTING.md).

## Compatibilité

- **Additional Hearthfire Dolls n'est pas modifié** : aucun de ses enregistrements, ni aucun de ceux du jeu, n'est remplacé.
  Son patch d'effets passifs et ses traductions conviennent, tant qu'ils gardent ses FormID.
- **Mods qui déplacent une poupée** : le marqueur suit la poupée une fois sa zone chargée. Avant cela, il peut montrer
  l'ancien endroit.
- **Mods qui ajoutent d'autres poupées** : elles n'ont pas de quête ici et ne changent rien.
- **[Better Skystone Castle](https://github.com/LINDECKER-Charles/Skyrim-Better-Skystone-Castle)** (facultatif) : les poupées
  exposées dans sa salle des collections sont comptées à chaque chargement.

## Limites

- Le jeu ne connaît la position exacte d'une poupée qu'une fois la zone chargée. Avant cela, le marqueur se tient sur un
  point fixe proche. Il passe sur la poupée à votre arrivée.
- Certaines poupées appartiennent à quelqu'un : les prendre est un vol, comme dans le mod d'origine.
- La boussole montre au plus 16 marqueurs de quête à la fois, limite du moteur. La carte les montre tous.
- Une quête terminée ne se rouvre pas depuis le menu.
- Comme pour tout mod à scripts, désinstaller en cours de partie est déconseillé.

## Désinstallation

Décocher *Quêtes dans le journal*, fermer le menu, attendre quelques secondes et sauvegarder : rien d'inachevé ne reste au
journal. Retirer ensuite le mod. Vos poupées restent à vous.

## En cas de problème

1. Le menu dit qu'il compte les poupées : le fermer et revenir quelques secondes plus tard.
2. Une quête n'a pas de marqueur : vérifier la page *Marqueurs*, puis ouvrir le journal et vérifier que la quête est active.
3. Le menu n'apparaît pas : SkyUI ou SKSE ne tourne pas.
4. Sinon, [ouvrir un ticket](https://github.com/LINDECKER-Charles/skyrim-hearthfire-dolls-questmarker/issues/new/choose) avec
   les lignes de votre journal Papyrus qui contiennent `HFDQM`.

## Fonctionnement

Le plugin ajoute 13 quêtes, un message et une liste, générés par un programme C# bâti sur
[Mutagen](https://github.com/Mutagen-Modding/Mutagen) à partir de [`data/dolls.csv`](data/dolls.csv) et de
[`data/texts/`](data/texts), puis contrôlés contre la version installée d'Additional Hearthfire Dolls avant d'être publiés
dans `dist/`. Les quatre scripts Papyrus sont dans [`src/Papyrus`](src/Papyrus). Détails :
[docs/TECHNICAL.md](docs/TECHNICAL.md) (en anglais).

## Licence et crédits

[GPL-3.0-or-later](LICENSE) pour ce dépôt. Additional Hearthfire Dolls est l'œuvre de Kelretu ; aucun de ses fichiers n'est
ici. Les images montrent du contenu de Skyrim et de ce mod : il reste à ses auteurs, voir
[docs/images/CREDITS.md](docs/images/CREDITS.md).
