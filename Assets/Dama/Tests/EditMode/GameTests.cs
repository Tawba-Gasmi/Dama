using System.Linq;
using Dama.Model;
using NUnit.Framework;
using static Dama.Tests.TestBoards;

namespace Dama.Tests
{
    public class GameTests
    {
        private RuleSet _rules;

        [SetUp]
        public void SetUp() => _rules = RuleSet.Moroccan();

        [Test]
        public void PionSurLaDerniereRangee_DevientDame()
        {
            var game = new Game(_rules, Empty().W("a9").B("j10").B("h10"), PieceColor.White);

            Assert.IsTrue(game.TryApply(game.FindMove(Sq("a9"), Sq("b10"))));

            Assert.IsTrue(game.Board.Get(Sq("b10")).IsKing);
        }

        [Test]
        public void PionQuiTraverseLaDerniereRangeeEnPleineRafle_ResteUnPion()
        {
            // Règle par défaut : pas de promotion en passant. Le pion touche d10 en pleine rafle,
            // repart en arrière vers f8 et reste un pion.
            _rules.PromoteDuringCapture = false;
            var game = new Game(_rules, Empty().W("b8").B("c9").B("e9").B("j2"), PieceColor.White);

            Move move = game.LegalMoves.Single();
            Assert.AreEqual("b8xd10xf8", move.ToString());
            game.TryApply(move);

            Assert.IsFalse(game.Board.Get(Sq("f8")).IsKing);
        }

        [Test]
        public void CoupIllegal_Refuse()
        {
            var game = new Game(_rules);
            Assert.IsFalse(game.TryApply(Move.Simple(Sq("a1"), Sq("b2"))));
            Assert.AreEqual(PieceColor.White, game.CurrentPlayer);
        }

        [Test]
        public void JoueurSansCoupLegal_Perd_MemeAvecDesPieces()
        {
            // Le pion blanc a1 est bloqué : b2 occupé, c3 occupé, donc ni coup ni prise.
            var game = new Game(_rules, Empty().W("a1").B("b2").B("c3"), PieceColor.White);

            Assert.AreEqual(GameState.BlackWon, game.State);
            Assert.AreEqual(1, game.Board.Count(PieceColor.White));
        }

        [Test]
        public void PlusDePieces_Victoire()
        {
            var game = new Game(_rules, Empty().W("c3").B("d4"), PieceColor.White);
            GameState? ended = null;
            game.GameEnded += s => ended = s;

            game.TryApply(game.LegalMoves.Single());

            Assert.AreEqual(GameState.WhiteWon, game.State);
            Assert.AreEqual(GameState.WhiteWon, ended);
        }

        [Test]
        public void AnnulerApresPriseMultiple_RemetToutesLesPieces()
        {
            Board start = Empty().W("c3").B("d4").B("f6").B("j10");
            string before = start.ToString();
            var game = new Game(_rules, start, PieceColor.White);

            game.TryApply(game.LegalMoves.Single());
            Assert.AreEqual(1, game.Board.Count(PieceColor.Black));

            Assert.IsTrue(game.Undo());

            Assert.AreEqual(before, game.Board.ToString());
            Assert.AreEqual(PieceColor.White, game.CurrentPlayer);
            Assert.AreEqual(0, game.History.Count);
        }

        [Test]
        public void AnnulerUnePromotion_RedevientPion()
        {
            var game = new Game(_rules, Empty().W("a9").B("j10").B("h10"), PieceColor.White);
            game.TryApply(game.FindMove(Sq("a9"), Sq("b10")));

            game.Undo();

            Assert.IsFalse(game.Board.Get(Sq("a9")).IsKing);
        }

        [Test]
        public void Nulle_ApresNCoupsDeDamesSansPrise()
        {
            _rules.DrawAfterKingMovesWithoutCapture = 4;
            var game = new Game(_rules, Empty().WK("a1").BK("b10"), PieceColor.White);

            Assert.IsTrue(game.TryApply(game.FindMove(Sq("a1"), Sq("b2"))));
            Assert.IsTrue(game.TryApply(game.FindMove(Sq("b10"), Sq("a9"))));
            Assert.IsTrue(game.TryApply(game.FindMove(Sq("b2"), Sq("a1"))));
            Assert.AreEqual(GameState.Playing, game.State);
            Assert.IsTrue(game.TryApply(game.FindMove(Sq("a9"), Sq("b10"))));

            Assert.AreEqual(GameState.Draw, game.State);
        }

        [Test]
        public void ListeDesCoups_Numerotee()
        {
            var game = new Game(_rules);
            game.TryApply(game.FindMove(Sq("d4"), Sq("e5")));
            game.TryApply(game.FindMove(Sq("e7"), Sq("f6")));

            Assert.AreEqual("1. d4-e5  e7-f6", game.History.ToNotationLines().Single());
        }
    }
}
