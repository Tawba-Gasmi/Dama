using System;
using Dama.Model;
using UnityEngine;

namespace Dama.View
{
    /// <summary>
    /// Fait le lien entre Unity et le modèle : crée la partie à partir du RuleSetAsset et la met
    /// à disposition des autres scripts. Il s'exécute avant eux (DefaultExecutionOrder).
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class GameController : MonoBehaviour
    {
        [SerializeField] private RuleSetAsset rules;
        [Tooltip("Facultatif : l'adversaire ordinateur, pour annuler aussi son coup.")]
        [SerializeField] private AiController ai;

        public Game Game { get; private set; }

        private void Awake()
        {
            if (!Require.Field(this, rules, nameof(rules)))
            {
                enabled = false;
                return;
            }
            Game = new Game(rules.ToRuleSet());
        }

        public void NewGame() => Game?.NewGame();

        /// <summary>
        /// Annule le dernier coup. Contre l'ordinateur, annule jusqu'à revenir au tour du joueur humain.
        /// </summary>
        public void Undo()
        {
            if (Game == null || !Game.Undo()) return;
            if (ai != null && ai.IsActiveFor(Game.CurrentPlayer) && Game.History.Count > 0)
                Game.Undo();
        }
    }
}
