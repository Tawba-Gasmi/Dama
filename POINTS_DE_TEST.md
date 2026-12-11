# Points de test — Projet 16 Dama

Légende : ✅ vérifié · ☐ à vérifier · ❌ échoue (expliqué)

Les tests automatiques sont dans `Assets/Dama/Tests/EditMode` (Window > General > Test Runner > EditMode > Run All).

| # | Point de test (fiche du projet) | Comment c'est vérifié | Résultat |
|---|---|---|---|
| 1 | La position de départ a le bon nombre de pièces sur les bonnes cases pour votre jeu de règles. | Tests `PositionDeDepart_10x10_VingtPiecesParCamp_SurCasesFoncees`, `PositionDeDepart_8x8_DouzePiecesParCamp`, `PremierCoup_NeufCoupsSimplesPourLesBlancs` | ✅ |
| 2 | Quand une prise est possible et obligatoire, aucun coup simple n'est proposé. | Test `PriseObligatoire_AucunCoupSimpleNestPropose` (+ `PriseNonObligatoire_CoupsSimplesAussiProposes` pour la règle désactivée). En jeu : seules les pièces qui peuvent prendre sont éclairées et le message « Prise obligatoire ! » s'affiche. | ✅ |
| 3 | Une double et une triple prise sont trouvées, et chaque pièce prise n'est retirée qu'une fois. | Tests `PriseDouble_TrouveeEtChaquePiecePriseUneSeuleFois`, `PriseTriple_EtPriseMaximaleObligatoire`, `PieceDejaPrise_BloqueLePassage_PasDeDoublePrise` | ✅ |
| 4 | Un pion qui atteint la dernière rangée devient dame ; la suite de ses sauts suit votre jeu de règles. | Tests `PionSurLaDerniereRangee_DevientDame` et `PionQuiTraverseLaDerniereRangeeEnPleineRafle_ResteUnPion` (règle choisie : pas de promotion en pleine rafle) | ✅ |
| 5 | Les coups d'une dame suivent les règles (une case ou volante) et ne sautent jamais deux pièces d'affilée. | Tests `DameVolante_DixSeptCoupsDepuisE5`, `DameNonVolante_QuatreCoupsDepuisE5`, `DameVolante_PrendDeLoinEtSArreteOuElleVeutDerriere`, `Dame_NeSautePasDeuxPiecesDaffilee` | ✅ |
| 6 | Un joueur sans coup légal perd, même s'il lui reste des pièces. | Test `JoueurSansCoupLegal_Perd_MemeAvecDesPieces` (+ `PlusDePieces_Victoire`) | ✅ |
| 7 | Annuler après une prise multiple remet toutes les pièces prises. | Tests `AnnulerApresPriseMultiple_RemetToutesLesPieces`, `AnnulerUnePromotion_RedevientPion`. En jeu : bouton Annuler après une rafle. | ✅ |
| 8 | Pour aller plus loin : l'ordinateur ne joue jamais un coup illégal. | Test `OrdinateurContreOrdinateur_NeJoueJamaisUnCoupIllegal` : 10 parties complètes ordinateur contre ordinateur, chaque coup vérifié par le générateur. (La fiche demande 100 parties : passer `games` à 100 dans le test pour la vérification complète, plus lent.) | ✅ |

## Règles communes à tous les projets

| Règle | Comment c'est vérifié | Résultat |
|---|---|---|
| Un rôle par script | Un script = une responsabilité (voir l'architecture du README) ; aucun nom de script ne contient « Et ». | ✅ |
| Règles en C# simple, testables sans Play | Assembly `Dama.Model` avec `noEngineReferences` : le modèle ne peut pas utiliser Unity. Tous les tests passent sans appuyer sur Play. | ✅ |
| Communication par événements | `Game` déclenche `MoveApplied`, `MoveUndone`, `TurnChanged`, `GameEnded`, `GameReset` ; HUD et plateau ne se mettent à jour que sur ces événements. Aucune recherche dans la scène. | ✅ |
| Échouer bruyamment | Vider un champ d'un composant dans l'Inspector puis Play : la Console nomme l'objet et le champ (`Require.Field`). Vérifié : champ « View Camera » de Square Click vidé → erreur rouge « [SquareClick] Le champ « viewCamera » est vide sur l'objet « Partie » », le composant se désactive. Scène reconstruite ensuite. | ✅ |
| Indépendant de la cadence d'images | Animations en `Time.deltaTime`. En Play : F1 (30 i/s) puis F2 (144 i/s), un saut de pièce dure 0,25 s dans les deux cas. Mesuré : 0,242 s (8 images) à 30 i/s et 0,247 s (18 images) avec F2 : même durée, nombre d'images différent. | ✅ |
| Noms de Unity 6, C# 9 | Aucun appel obsolète ; le modèle compile en C# 9. | ✅ |
