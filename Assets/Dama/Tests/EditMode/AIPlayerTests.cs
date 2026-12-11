using System.Linq;
using Dama.Model;
using NUnit.Framework;
using static Dama.Tests.TestBoards;

namespace Dama.Tests
{
    public class AIPlayerTests
    {
        [Test]
        public void Ordinateur_PrefereGagnerDuMateriel()
        {
            var rules = RuleSet.Moroccan();
            rules.MandatoryCapture = false;
            Board board = Empty().W("c3").B("d4").B("j10");

            Move move = new AIPlayer(rules, depth: 2).ChooseMove(board, PieceColor.White);

            Assert.IsTrue(move.IsCapture);
        }

        [Test]
        public void OrdinateurContreOrdinateur_NeJoueJamaisUnCoupIllegal()
        {
            var rules = RuleSet.Moroccan();
            const int games = 10;
            const int maxPlies = 300;

            for (int g = 0; g < games; g++)
            {
                var game = new Game(rules);
                var white = new AIPlayer(rules, depth: 2, seed: g);
                var black = new AIPlayer(rules, depth: 2, seed: 1000 + g);

                for (int ply = 0; ply < maxPlies && !game.IsOver; ply++)
                {
                    AIPlayer ai = game.CurrentPlayer == PieceColor.White ? white : black;
                    Move move = ai.ChooseMove(game.Board, game.CurrentPlayer);

                    Assert.IsNotNull(move);
                    Assert.IsTrue(game.LegalMoves.Any(m => m.SameAs(move)), $"Partie {g}, demi-coup {ply} : coup illégal {move}");
                    Assert.IsTrue(game.TryApply(move));
                }
            }
        }
    }
}
