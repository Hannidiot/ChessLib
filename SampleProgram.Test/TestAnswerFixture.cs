namespace SampleProgram.Test
{
    using ChessLib;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Moq;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestClass]
    public class TestAnswerFixture
    {
        private Mock<IBoard> _mockBoard;

        [TestInitialize]
        public void Setup()
        {
            _mockBoard = new Mock<IBoard>();
        }

        #region KnightMove
        [TestMethod]
        [DataRow(3, 3, 8)]
        [DataRow(0, 0, 2)]
        public void TestKnightMove(int x, int y, int expected)
        {
            var pos = new Position(x, y);
            _mockBoard.Setup(x => x[It.IsAny<Position>()]).Returns((Position pos) => new Tile(pos));
            var knightMove = new SampleProgram.KnightMove();

            var validMoves = knightMove.ValidMovesFor(_mockBoard.Object, pos).ToArray();

            Assert.AreEqual(validMoves.Count(), expected);
        }

        [TestMethod]
        public void TestKnightMove_FieldOccupied()
        {
            var pos = new Position(3, 3);
            _mockBoard.Setup(x => x[It.IsAny<Position>()]).Returns((Position pos) => new Tile(pos));
            _mockBoard.Setup(x => x[new Position(2, 5)]).Returns((Position pos) => new Tile(new KnightPiece(), pos));
            var knightMove = new SampleProgram.KnightMove();

            var validMoves = knightMove.ValidMovesFor(_mockBoard.Object, pos).ToArray();

            Assert.AreEqual(validMoves.Count(), 7);
        }
        #endregion

        #region BishopMove
        [TestMethod]
        [DataRow(3, 3, 13)]
        [DataRow(0, 0, 7)]
        [DataRow(1, 1, 9)]
        public void TestBishopMove(int x, int y, int expected)
        {
            var pos = new Position(x, y);
            var board = new Board(new CollectionSetupStrategy(null));
            var bishopMove = new SampleProgram.BishopMove();

            board.Setup();
            var validMoves = bishopMove.ValidMovesFor(board, pos).ToArray();

            Assert.AreEqual(validMoves.Count(), expected);
        }

        [TestMethod]
        public void TestBishopMove_FieldOccupied()
        {
            var pos = new Position(0, 0);
            var board = new Board(new CollectionSetupStrategy(new() { new Tuple<Position, IPiece>(new Position(1, 1), new KnightPiece()) }));
            var bishopMove = new SampleProgram.BishopMove();

            board.Setup();
            var validMoves = bishopMove.ValidMovesFor(board, pos).ToArray();

            Assert.AreEqual(validMoves.Count(), 6);
        }
        #endregion

        #region QueenMove
        [TestMethod]
        [DataRow(3, 3, 27)]
        [DataRow(0, 0, 21)]
        [DataRow(1, 1, 23)]
        public void TestQueenMove(int x, int y, int expected)
        {
            var pos = new Position(x, y);
            var board = new Board(new CollectionSetupStrategy(null));
            var queenMove = new SampleProgram.QueenMove();

            board.Setup();
            var validMoves = queenMove.ValidMovesFor(board, pos).ToArray();

            Assert.AreEqual(validMoves.Count(), expected);
        }

        [TestMethod]
        public void TestQueenMove_FieldOccupied()
        {
            var pos = new Position(0, 0);
            var board = new Board(new CollectionSetupStrategy(
                new()
                {
                    new Tuple<Position, IPiece>(new Position(1, 1), new KnightPiece()),
                    new Tuple<Position, IPiece>(new Position(0, 1), new KnightPiece()),
                    new Tuple<Position, IPiece>(new Position(1, 0), new KnightPiece())
                }
            ));
            var queenMove = new SampleProgram.QueenMove();

            board.Setup();
            var validMoves = queenMove.ValidMovesFor(board, pos).ToArray();

            Assert.AreEqual(validMoves.Count(), 18);
        }
        #endregion

        #region CollectionSetupStrategy
        [TestMethod]
        public void TestCollectionSetupStrategy()
        {
            var pieceList = new List<IPiece>();
            _mockBoard.SetupGet(x => x.Pieces).Returns(pieceList);
            _mockBoard.Setup(x => x[It.IsAny<Position>()]).Returns((Position pos) => new Tile(pos));
            var setupStrategy = new CollectionSetupStrategy(new List<Tuple<Position, IPiece>>()
            {
                new Tuple<Position, IPiece>(new Position(0,1), new KnightPiece()),
                new Tuple<Position, IPiece>(new Position(0,2), new BishopPiece()),
                new Tuple<Position, IPiece>(new Position(0,3), new QueenPiece())
            });

            setupStrategy.Setup(_mockBoard.Object);

            Assert.AreEqual(pieceList.Count, 3);
        }
        #endregion

        #region Board
        [TestMethod]
        public void TestBoardEnumerator()
        {
            var board = new Board(new CollectionSetupStrategy(new()), size: 2);
            Position[] expected =
            {
                new(0, 0),
                new(1, 0),
                new(0, 1),
                new(1, 1),
            };

            int i = 0;
            foreach (var tile in board)
            {
                Assert.IsTrue(tile.Position.Equals(expected[i]));
                i++;
            }
        }

        [TestMethod]
        public void TestBoardInit()
        {
            var mockStrategy = new Mock<ISetupStrategy>();
            var board = new Board(mockStrategy.Object, size: 8);

            Assert.AreEqual(board.Pieces.Count, 0);
            foreach (var tile in board)
            {
                Assert.IsNull(tile.Piece);
            }
        }

        [TestMethod]
        public void TestBoardSetup()
        {
            var mockStrategy = new Mock<ISetupStrategy>();
            var board = new Board(mockStrategy.Object);

            board.Setup();

            mockStrategy.Verify(x => x.Setup(board), Times.Once);
        }
        #endregion
    }
}
