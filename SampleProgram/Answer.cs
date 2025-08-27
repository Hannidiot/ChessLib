using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using ChessLib;

namespace SampleProgram
{

    public class ComplexGame
    {
        private IBoard board;
        private IPlayer player;

        public ComplexGame()
        {
            var setupStrategy = new CollectionSetupStrategy(new List<Tuple<Position, IPiece>>()
            {
                new Tuple<Position, IPiece>(new Position(0,1), new KnightPiece()),
                new Tuple<Position, IPiece>(new Position(0,2), new BishopPiece()),
                new Tuple<Position, IPiece>(new Position(0,3), new QueenPiece())
            });
            board = new Board(setupStrategy);
            player = new DummyPlayer();
        }

        public void Setup()
        {
            board.Setup();
        }

        public void Play(int moves)
        {
            var round = 0;
            while (round++ < moves)
            {
                Console.WriteLine();
                Console.WriteLine(Misc.SectionLine);
                Console.WriteLine($"Round {round} starts");

                var piece = player.Choose(board);

                player.Move(board, piece);
                
                Console.WriteLine($"Round {round} ends");
                Console.WriteLine(board);
                Console.WriteLine(Misc.SectionLine);
            }
        }
    }

    #region enum
    public enum PieceType 
    {
        Knight = 0,
        Bishop = 1,
        Queen = 2
    }
    #endregion

    #region static
    public static class Misc
    {
        public const string SectionLine = "========================================";
    }
    #endregion

    #region interfaces
    public interface IBoard : IEnumerable<ITile>
    {
        void Setup();
        int Size { get; }
        ITile[][] Tiles { get; }
        ITile this[int y, int x] { get; }
        ITile this[Position pos] { get; }
        List<IPiece> Pieces { get; }
    }

    public interface ISetupStrategy
    {
        void Setup(IBoard board);
    }

    public interface ITile
    {
        IPiece Piece { get; set; }
        Position Position { get; }
    }

    public interface IPiece
    {
        PieceType PieceType { get; }
        IPieceMove PieceMove { get; }
        Position Position { get; set; }
    }

    public interface IPieceMove
    {
        IEnumerable<Position> ValidMovesFor(IBoard board, Position pos);
    }

    public interface IPlayer
    {
        IPiece Choose(IBoard board);
        void Move(IBoard board, IPiece piece);
    }
    #endregion

    #region implementations

    public class Board : IBoard
    {
        public ITile[][] Tiles { get; private set; }
        public int Size { get; }
        protected ISetupStrategy SetupStrategy { get; set; }
        public List<IPiece> Pieces { get; }

        public Board(ISetupStrategy setupStrategy, int size = 8)
        {
            Size = size;
            SetupStrategy = setupStrategy;
            Pieces = new();
            InitTiles();

            Console.WriteLine(Misc.SectionLine);
            Console.WriteLine("Board Initilization completes");
            Console.WriteLine(this);
            Console.WriteLine(Misc.SectionLine);
        }

        public void Setup()
        {
            SetupStrategy.Setup(this);

            Console.WriteLine();
            Console.WriteLine(Misc.SectionLine);
            Console.WriteLine("Setup completes");
            Console.WriteLine(this);
            Console.WriteLine(Misc.SectionLine);
        }

        public ITile this[int y, int x] => Tiles[y][x];
        public ITile this[Position pos] => Tiles[pos.Y][pos.X];

        private void InitTiles()
        {
            Tiles = new ITile[Size][];
            for (int i = 0; i < Size; i++)
            {
                Tiles[i] = new ITile[Size];
            }
            for (var i = 0 ; i < Tiles.Length; i++)
            {
                for (int j = 0; j < Tiles[i].Length; j++)
                    Tiles[i][j] = new Tile(new Position(j, i));
            }
        }

        public IEnumerator<ITile> GetEnumerator()
        {
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Tiles[y].Length; x++)
                {
                    yield return Tiles[y][x];
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            builder.Append("-- Current Board State:");
            foreach (var piece in Pieces)
            {
                builder.Append($"\n---- Piece[{piece.PieceType}], Position: ({piece.Position})");
            }
            if (!Pieces.Any())
            {
                builder.Append("\n---- No piece");
            }

            return builder.ToString();
        }
    }

    public class CollectionSetupStrategy : ISetupStrategy
    {
        private List<Tuple<Position, IPiece>> initialPositions;

        public CollectionSetupStrategy(List<Tuple<Position, IPiece>> initialPositions)
        {
            this.initialPositions = initialPositions;
        }

        public void Setup(IBoard board)
        {
            if (initialPositions == null) return;
            foreach (var item in initialPositions)
            {
                var pos = item.Item1;
                var piece = item.Item2;
                piece.Position = pos;
                board[pos].Piece = piece;
                board.Pieces.Add(piece);
            }
        }
    }

    public class DummyPlayer : IPlayer
    {
        private readonly Random _rnd = new();
        public IPiece Choose(IBoard board)
        {
            var pieces = board.Pieces;
            var chosen = pieces[_rnd.Next(pieces.Count)];
            Console.WriteLine($"-- Player chooses piece {chosen.PieceType} - Position ({chosen.Position})");
            return chosen;
        }

        public void Move(IBoard board, IPiece piece)
        {
            var validMoves = piece.PieceMove.ValidMovesFor(board, piece.Position);
            var randomMove = validMoves.ElementAt(_rnd.Next(validMoves.Count()));
            board[randomMove].Piece = piece;
            board[piece.Position].Piece = null;
            Console.WriteLine($"-- Player moves piece {piece.PieceType} from ({piece.Position}) to ({randomMove})");
            piece.Position = randomMove;
        }
    }

    public class Tile : ITile
    {
        public IPiece Piece { get; set; }
        public Position Position { get; set; }

        public Tile(IPiece piece, Position position)
        {
            Piece = piece;
            Position = position;
        }

        public Tile(Position position)
        {
            Piece = null;
            Position = position;
        }
    }

    public class KnightMove : ChessLib.KnightMove, IPieceMove
    {
        public IEnumerable<Position> ValidMovesFor(IBoard board, Position pos)
        {
            // Adapt to current coordination system
            foreach (var position in base.ValidMovesFor(new Position(pos.X + 1, pos.Y + 1)))
            {
                var newPos = new Position(position.X - 1, position.Y - 1);
                if (board[newPos].Piece != null) continue;
                yield return newPos;
            }
        }
    }

    public class BishopMove : IPieceMove
    {
        public IEnumerable<Position> ValidMovesFor(IBoard board, Position pos)
        {
            foreach (var tile in board)
            {
                var tilePos = tile.Position;
                if (tilePos.Equals(pos) || tile.Piece != null) continue;

                if (Math.Abs(tilePos.X - pos.X) == Math.Abs(tilePos.Y - pos.Y))
                    yield return tilePos;
            }
        }
    }

    public class QueenMove : IPieceMove
    {
        public IEnumerable<Position> ValidMovesFor(IBoard board, Position pos)
        {
            foreach (var tile in board)
            {
                var tilePos = tile.Position;
                if (tilePos.Equals(pos) || tile.Piece != null) continue;

                if(tilePos.X == pos.X || tilePos.Y == pos.Y)
                {
                    yield return tilePos;
                }
                else if (Math.Abs(tilePos.X - pos.X) == Math.Abs(tilePos.Y - pos.Y))
                {
                    yield return tilePos;
                }
            }
        }
    }

    public class KnightPiece : IPiece
    {
        public PieceType PieceType => PieceType.Knight;
        public IPieceMove PieceMove { get; private set; }
        public Position Position { get; set; }

        public KnightPiece()
        {
            PieceMove = new KnightMove();
        }
    }

    public class BishopPiece : IPiece
    {
        public PieceType PieceType => PieceType.Bishop;
        public IPieceMove PieceMove { get; private set; }
        public Position Position { get; set; }

        public BishopPiece()
        {
            PieceMove = new BishopMove();
        }
    }

    public class QueenPiece : IPiece
    {
        public PieceType PieceType => PieceType.Queen;
        public IPieceMove PieceMove { get; private set; }
        public Position Position { get; set; }

        public QueenPiece()
        {
            PieceMove = new QueenMove();
        }
    }

    #endregion
}
