using System.Linq;
using Dama.Model;
using NUnit.Framework;
using static Dama.Tests.TestBoards;

namespace Dama.Tests
{
    public class MoveGeneratorTests
    {
        private RuleSet _rules;

        [SetUp]
        public void SetUp() => _rules = RuleSet.Moroccan();

        [Test]
        public void PositionDeDepart_10x10_VingtPiecesParCamp_SurCasesFoncees()
        {
            Board board = Board.CreateInitial(_rules);

            Assert.AreEqual(20, board.Count(PieceColor.White));
            Assert.AreEqual(20, board.Count(PieceColor.Black));
            Assert.IsTrue(board.SquaresOf(PieceColor.White).All(s => Board.IsPlayable(s) && s.Row <= 3));
            Assert.IsTrue(board.SquaresOf(PieceColor.Black).All(s => Board.IsPlayable(s) && s.Row >= 6));
        }

        [Test]
        public void PositionDeDepart_8x8_DouzePiecesParCamp()
        {
            _rules.BoardSize = 8;
            _rules.RowsOfPieces = 3;
            Board board = Board.CreateInitial(_rules);

            Assert.AreEqual(12, board.Count(PieceColor.White));
            Assert.AreEqual(12, board.Count(PieceColor.Black));
        }

        [Test]
        public void PremierCoup_NeufCoupsSimplesPourLesBlancs()
        {
            var moves = MoveGenerator.GetLegalMoves(Board.CreateInitial(_rules), PieceColor.White, _rules);
            Assert.AreEqual(9, moves.Count);
            Assert.IsTrue(moves.All(m => !m.IsCapture));
        }

        [Test]
        public void PriseObligatoire_AucunCoupSimpleNestPropose()
        {
            Board board = Empty().W("c3").W("g3").B("d4");

            var moves = MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules);

            Assert.AreEqual(1, moves.Count);
            Assert.AreEqual("c3xe5", moves[0].ToString());
        }

        [Test]
        public void PriseNonObligatoire_CoupsSimplesAussiProposes()
        {
            _rules.MandatoryCapture = false;
            Board board = Empty().W("c3").B("d4");

            var moves = MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules);

            Assert.IsTrue(moves.Any(m => m.IsCapture));
            Assert.IsTrue(moves.Any(m => !m.IsCapture));
        }

        [Test]
        public void PriseDouble_TrouveeEtChaquePiecePriseUneSeuleFois()
        {
            Board board = Empty().W("c3").B("d4").B("f6");

            var moves = MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules);

            Assert.AreEqual(1, moves.Count);
            Assert.AreEqual("c3xe5xg7", moves[0].ToString());
            Assert.AreEqual(2, moves[0].Captured.Distinct().Count());
        }

        [Test]
        public void PriseTriple_EtPriseMaximaleObligatoire()
        {
            // c1 → e3 → c5 → e7 (trois prises, avec un saut en arrière) ; g1xi3 ne prend qu'une pièce.
            Board board = Empty().W("c1").W("g1").B("d2").B("d4").B("d6").B("h2");

            var moves = MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules);

            Assert.AreEqual(1, moves.Count);
            Assert.AreEqual("c1xe3xc5xe7", moves[0].ToString());
            Assert.AreEqual(3, moves[0].Captured.Distinct().Count());
        }

        [Test]
        public void SansPriseMaximale_LesDeuxPrisesSontProposees()
        {
            _rules.MaximumCapture = false;
            Board board = Empty().W("c1").W("g1").B("d2").B("d4").B("d6").B("h2");

            var moves = MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules);

            Assert.AreEqual(2, moves.Count);
        }

        [Test]
        public void PriseEnArriere_SelonLeJeuDeRegles()
        {
            Board board = Empty().W("e5").B("d4");

            _rules.MenCaptureBackward = true;
            Assert.IsTrue(MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules).Any(m => m.IsCapture));

            _rules.MenCaptureBackward = false;
            Assert.IsFalse(MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules).Any(m => m.IsCapture));
        }

        [Test]
        public void DameVolante_DixSeptCoupsDepuisE5()
        {
            Board board = Empty().WK("e5");
            Assert.AreEqual(17, MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules).Count);
        }

        [Test]
        public void DameNonVolante_QuatreCoupsDepuisE5()
        {
            _rules.FlyingKings = false;
            Board board = Empty().WK("e5");
            Assert.AreEqual(4, MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules).Count);
        }

        [Test]
        public void DameVolante_PrendDeLoinEtSArreteOuElleVeutDerriere()
        {
            Board board = Empty().WK("a1").B("d4");

            var moves = MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules);

            // Arrivées possibles : e5, f6, g7, h8, i9, j10.
            Assert.AreEqual(6, moves.Count);
            Assert.IsTrue(moves.All(m => m.Captured.Single() == Sq("d4")));
        }

        [Test]
        public void Dame_NeSautePasDeuxPiecesDaffilee()
        {
            Board board = Empty().WK("a1").B("c3").B("d4");

            var moves = MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules);

            Assert.IsFalse(moves.Any(m => m.IsCapture));
            Assert.AreEqual(1, moves.Count); // seulement a1-b2
        }

        [Test]
        public void PieceDejaPrise_BloqueLePassage_PasDeDoublePrise()
        {
            // La dame prend d4 ; la pièce prise reste sur le plateau jusqu'à la fin du coup.
            Board board = Empty().WK("a1").B("d4").B("f4").B("f2");
            var moves = MoveGenerator.GetLegalMoves(board, PieceColor.White, _rules);

            foreach (Move m in moves)
                Assert.AreEqual(m.Captured.Count, m.Captured.Distinct().Count(), $"Pièce prise deux fois dans {m}");
        }
    }
}
