using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Chess2D
{
    public partial class Game1
    {
        const int TileSize = 80;

        Texture2D pixel;
        Dictionary<string, Texture2D> pieceTextures;

        Point? selectedSquare;
        Point? lastMoveFrom;
        Point? lastMoveTo;
        Point? enPassantSquare;
        Point? promotingPawnSquare;
        Point? animatingPiece;
        Point? animatingRook;

        Vector2 animationStart = Vector2.Zero;
        Vector2 animationTarget = Vector2.Zero;
        Vector2 rookAnimationStart = Vector2.Zero;
        Vector2 rookAnimationTarget = Vector2.Zero;

        double animationProgress = 0;
        double animationDuration = 0.3;

        ButtonState previousMouseState = ButtonState.Released;
        PieceColor currentTurn = PieceColor.White;

        HashSet<Point> whiteKingMoved = new();
        HashSet<Point> whiteRooksMoved = new();
        HashSet<Point> blackKingMoved = new();
        HashSet<Point> blackRooksMoved = new();

        Piece[,] board = new Piece[8, 8];

        // Draw detection fields
        int halfmoveClock = 0; // Fifty-move rule: increments on each move, resets on captures/pawn moves
        List<string> moveHistory = new(); // For threefold repetition detection
        string gameStatus = ""; // "Stalemate", "Draw by Fifty-Move Rule", "Draw by Threefold Repetition", or ""

        enum PieceType { None, Pawn, Knight, Bishop, Rook, Queen, King }
        enum PieceColor { White, Black }

        struct Piece
        {
            public PieceType Type;
            public PieceColor Color;
        }
    }
}