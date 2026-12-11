# Dama — jeu de dames marocain (Unity 6, C#)

Projet 16 du document « Projets Unity » (ENSAM Casablanca, 2026–2027).

**Binôme :** Tawba Gasmi — Khaoula Benzinab  
**Encadrant :** A. El Ghayoubi

Deux joueurs sur la même machine, ou un joueur contre l'ordinateur (minimax alpha-bêta).

## Installation

1. Ouvrir le projet dans **Unity 6** (modèle Universal 3D). Les paquets *Input System*, *uGUI* et *Test Framework* sont déjà inclus dans ce modèle.
2. Si Unity demande d'activer le nouveau système d'entrées et de redémarrer, accepter.
3. Menu **Dama > Construire la scène**. La scène `Assets/Dama/Scenes/Dama.unity` est créée, reliée et ajoutée aux Build Profiles.
4. Appuyer sur **Play**.

## Commandes

| Action | Commande |
|---|---|
| Choisir une pièce | Clic gauche sur une pièce éclairée |
| Jouer | Clic gauche sur une case verte |
| Annuler le dernier coup | Bouton « Annuler », touche **U** ou **Ctrl+Z** |
| Nouvelle partie | Bouton « Nouvelle partie » ou touche **N** |
| Jouer contre l'ordinateur | Case « Jouer contre l'ordinateur (Noirs) » |
| Tester la cadence d'images | **F1** = 30 i/s, **F2** = 144 i/s, **F3** = sans limite |

## Comment jouer

- Les Blancs commencent. Chaque joueur a 20 pions sur un plateau de 10 × 10, sur les cases foncées.
- Un pion avance d'une case en diagonale. Il prend en sautant par-dessus une pièce adverse voisine, en avant ou en arrière.
- **La prise est obligatoire**, et il faut prendre **le plus grand nombre de pièces possible**. Une rafle (prise multiple) continue tant qu'une prise est possible.
- Les pièces prises ne sont retirées qu'à la fin de la rafle : on ne peut pas sauter deux fois la même pièce.
- Un pion qui **termine** son coup sur la dernière rangée devient **dame** (couronne dorée).
- La dame est **volante** : elle se déplace et prend sur toute la diagonale, et peut s'arrêter sur n'importe quelle case libre derrière la pièce prise. Elle ne saute jamais deux pièces collées.
- Un joueur **perd** s'il n'a plus de pièce ou plus de coup légal.
- **Nulle** après 30 demi-coups de dames sans prise ni mouvement de pion.

Toutes ces règles se règlent dans l'asset `Assets/Dama/Data/RegleMarocaine.asset` (menu **Dama > Ouvrir le jeu de règles**) : taille 8 ou 10, prise en arrière, dame volante, prise obligatoire, prise maximale, promotion en pleine rafle, limite de nulle. Si les règles fixées en classe sont différentes, il suffit de changer les cases à cocher, sans toucher au code.

## Architecture

```
Assets/Dama/
  Scripts/Model/   (assembly Dama.Model, C# pur, aucune référence à Unity)
    Board, Piece, Square, Move, PieceColor, RuleSet
    MoveGenerator   coups légaux, prises multiples par recherche récursive
    MoveApplier     joue / annule un coup sur un plateau
    Game            tours, promotion, victoire, nulle, événements
    MoveHistory     pile d'annulation, liste des coups
    AIPlayer        minimax alpha-bêta (dame = 3 pions + avancement)
  Scripts/View/    (MonoBehaviours : affichage et clics seulement)
    GameController       crée la partie depuis le RuleSetAsset
    RuleSetAsset         ScriptableObject des règles
    BoardView            plateau et pièces par boucles imbriquées, animations par coroutine
    SquareView, PieceView
    SquareClick          rayon depuis la souris → événement SquareClicked
    SelectionController  joueur humain : sélection, cases éclairées
    AiController         ordinateur, calcul sur un autre thread
    HudView              interface, mise à jour par événements
    KeyboardShortcuts, FrameRateSwitcher, BoardCamera, Require
  Editor/DamaSceneBuilder   menu Dama > Construire la scène
  Tests/EditMode/           25 tests NUnit (Window > General > Test Runner)
```

Le modèle ignore Unity ; la vue écoute les événements `MoveApplied`, `MoveUndone`, `TurnChanged`, `GameEnded`, `GameReset`. Chaque champ de l'Inspector est vérifié dans `Awake` avec un message qui nomme l'objet et le champ.

## Tests automatiques

**Window > General > Test Runner > EditMode > Run All.** Les 25 tests couvrent : position de départ, prise obligatoire, prises double et triple, prise maximale, prise en arrière, dame volante, promotion, annulation, victoire sans coup légal, nulle, notation et 10 parties ordinateur contre ordinateur où chaque coup est vérifié.

## Bogues connus et limites

- Si deux rafles différentes de la même pièce arrivent sur la même case en prenant des pièces différentes (cas très rare avec la dame volante), le clic choisit la première ; il n'y a pas encore de choix du chemin.
- Pas de nulle par répétition de position.
- L'ordinateur joue toujours les Noirs ; la profondeur se règle sur le composant AiController (1 à 6, 5 par défaut).
- Interface en texte UI classique (pas TextMeshPro) pour éviter l'import des ressources TMP.
- Dans l'éditeur, en mode **Play Maximized**, les boutons de l'interface ne réagissent pas aux clics (bogue connu de l'éditeur Unity, UUM-8308, classé « Won't Fix »). Les raccourcis U et N marchent toujours. Le problème n'existe pas en mode Play Focused ni dans le jeu compilé (Build).
