using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Chess2D
{
    public partial class Game1
    {
        bool IsValidMove(Point from, Point to)
        {
            if (from == to) return false;

            var piece = board[from.X, from.Y];
            var target = board[to.X, to.Y];

            if (target.Type != PieceType.None && target.Color == piece.Color)
                return false;

            if (target.Type == PieceType.King)
                return false;

            int dx = to.X - from.X;
            int dy = to.Y - from.Y;

            bool isLegalMove = piece.Type switch
            {
                PieceType.Pawn => IsValidPawnMove(from, to, piece.Color),
                PieceType.Knight => IsValidKnightMove(dx, dy),
                PieceType.Bishop => IsValidBishopMove(from, to),
                PieceType.Rook => IsValidRookMove(from, to),
                PieceType.Queen => IsValidQueenMove(from, to),
                PieceType.King => IsValidKingMove(from, to),
                _ => false
            };

            if (!isLegalMove) return false;

            var savedTarget = board[to.X, to.Y];
            var savedEnPassant = enPassantSquare;

            if (piece.Type == PieceType.Pawn && enPassantSquare == to)
            {
                int capturedY = from.Y;
                var savedCaptured = board[to.X, capturedY];
                board[to.X, capturedY] = new Piece();
                board[to.X, to.Y] = piece;
                board[from.X, from.Y] = new Piece();

                bool kingInCheck = IsKingInCheck(piece.Color);

                board[from.X, from.Y] = piece;
                board[to.X, to.Y] = savedTarget;
                board[to.X, capturedY] = savedCaptured;

                return !kingInCheck;
            }

            board[to.X, to.Y] = piece;
            board[from.X, from.Y] = new Piece();

            bool kingInCheckRegular = IsKingInCheck(piece.Color);

            board[from.X, from.Y] = piece;
            board[to.X, to.Y] = savedTarget;
            enPassantSquare = savedEnPassant;

            return !kingInCheckRegular;
        }

        bool IsValidPawnMove(Point from, Point to, PieceColor color)
        {
            int dx = to.X - from.X;
            int dy = to.Y - from.Y;
            int direction = color == PieceColor.White ? -1 : 1;
            int startRow = color == PieceColor.White ? 6 : 1;

            if (dx == 0)
            {
                if (dy == direction && board[to.X, to.Y].Type == PieceType.None)
                    return true;

                if (from.Y == startRow && dy == 2 * direction &&
                    board[to.X, to.Y].Type == PieceType.None &&
                    board[from.X, from.Y + direction].Type == PieceType.None)
                    return true;

                return false;
            }

            if (System.Math.Abs(dx) == 1 && dy == direction && board[to.X, to.Y].Type != PieceType.None)
                return true;

            if (System.Math.Abs(dx) == 1 && dy == direction && enPassantSquare == to)
                return true;

            return false;
        }

        bool IsValidKnightMove(int dx, int dy)
        {
            return (System.Math.Abs(dx) == 2 && System.Math.Abs(dy) == 1) ||
                   (System.Math.Abs(dx) == 1 && System.Math.Abs(dy) == 2);
        }

        bool IsValidBishopMove(Point from, Point to)
        {
            int dx = to.X - from.X;
            int dy = to.Y - from.Y;

            if (System.Math.Abs(dx) != System.Math.Abs(dy) || dx == 0)
                return false;

            return IsPathClear(from, to);
        }

        bool IsValidRookMove(Point from, Point to)
        {
            int dx = to.X - from.X;
            int dy = to.Y - from.Y;

            if ((dx == 0 && dy == 0) || (dx != 0 && dy != 0))
                return false;

            return IsPathClear(from, to);
        }

        bool IsValidQueenMove(Point from, Point to)
        {
            return IsValidRookMove(from, to) || IsValidBishopMove(from, to);
        }

        bool IsValidKingMove(Point from, Point to)
        {
            int dx = to.X - from.X;
            int dy = to.Y - from.Y;

            if (System.Math.Abs(dx) <= 1 && System.Math.Abs(dy) <= 1 && (dx != 0 || dy != 0))
                return IsPathClear(from, to) && !IsSquareUnderAttack(to, board[from.X, from.Y].Color);

            if (dy != 0 || System.Math.Abs(dx) != 2)
                return false;

            var piece = board[from.X, from.Y];
            var movedSet = piece.Color == PieceColor.White ? whiteKingMoved : blackKingMoved;
            var rookMovedSet = piece.Color == PieceColor.White ? whiteRooksMoved : blackRooksMoved;

            if (movedSet.Count > 0)
                return false;

            int rookX = to.X > from.X ? 7 : 0;
            var rook = board[rookX, from.Y];

            if (rook.Type != PieceType.Rook || rook.Color != piece.Color || rookMovedSet.Contains(new Point(rookX, from.Y)))
                return false;

            int direction = to.X > from.X ? 1 : -1;

            if (IsKingInCheck(piece.Color))
                return false;

            for (int x = from.X + direction; x != rookX; x += direction)
            {
                if (board[x, from.Y].Type != PieceType.None)
                    return false;
                if (IsSquareUnderAttack(new Point(x, from.Y), piece.Color))
                    return false;
            }

            return !IsSquareUnderAttack(to, piece.Color);
        }

        bool IsPathClear(Point from, Point to)
        {
            int dx = System.Math.Sign(to.X - from.X);
            int dy = System.Math.Sign(to.Y - from.Y);

            int x = from.X + dx;
            int y = from.Y + dy;

            while (x != to.X || y != to.Y)
            {
                if (board[x, y].Type != PieceType.None)
                    return false;

                x += dx;
                y += dy;
            }

            return true;
        }

        void MovePiece(Point from, Point to)
        {
            var piece = board[from.X, from.Y];
            int scaledTileSize = (int)(TileSize * boardScale);

            // Handle castling
            if (piece.Type == PieceType.King && System.Math.Abs(to.X - from.X) == 2)
            {
                int rookX = to.X > from.X ? 7 : 0;
                int rookNewX = to.X > from.X ? 5 : 3;

                var rook = board[rookX, from.Y];
                board[rookNewX, from.Y] = rook;
                board[rookX, from.Y] = new Piece();

                animatingRook = new Point(rookX, from.Y);
                rookAnimationStart = new Vector2(boardOffsetX + rookX * scaledTileSize, boardOffsetY + from.Y * scaledTileSize);
                rookAnimationTarget = new Vector2(boardOffsetX + rookNewX * scaledTileSize, boardOffsetY + from.Y * scaledTileSize);

                var movedSet = piece.Color == PieceColor.White ? whiteKingMoved : blackKingMoved;
                var rookMovedSet = piece.Color == PieceColor.White ? whiteRooksMoved : blackRooksMoved;
                movedSet.Add(from);
                rookMovedSet.Add(new Point(rookX, from.Y));
            }

            // Track king movement
            if (piece.Type == PieceType.King)
            {
                var movedSet = piece.Color == PieceColor.White ? whiteKingMoved : blackKingMoved;
                movedSet.Add(from);
            }

            // Track rook movement
            if (piece.Type == PieceType.Rook)
            {
                var movedSet = piece.Color == PieceColor.White ? whiteRooksMoved : blackRooksMoved;
                movedSet.Add(from);
            }

            // Handle en passant
            if (piece.Type == PieceType.Pawn && enPassantSquare == to)
            {
                int capturedY = from.Y;
                board[to.X, capturedY] = new Piece();
            }

            // Update en passant square for next move
            enPassantSquare = null;
            if (piece.Type == PieceType.Pawn && System.Math.Abs(to.Y - from.Y) == 2)
            {
                enPassantSquare = new Point(to.X, from.Y + System.Math.Sign(to.Y - from.Y));
            }

            // Move the piece
            board[to.X, to.Y] = piece;
            board[from.X, from.Y] = new Piece();

            // Update halfmove clock and move history for draw detection
            if (piece.Type == PieceType.Pawn || board[to.X, to.Y].Type != PieceType.None)
            {
                halfmoveClock = 0;
            }
            else
            {
                halfmoveClock++;
            }

            // Generate FEN-like position string for threefold repetition
            string positionFen = GetPositionFen();
            moveHistory.Add(positionFen);

            // Check for draws
            if (halfmoveClock >= 100) // 50 moves per side = 100 halfmoves
            {
                gameStatus = "Draw by Fifty-Move Rule";
            }

            if (CountPositionOccurrences(positionFen) >= 3)
            {
                gameStatus = "Draw by Threefold Repetition";
            }

            if (IsDrawByInsufficientMaterial())
            {
                gameStatus = "Draw by Insufficient Material";
            }

            chessClock.StartIfNeeded();
            chessClock.Switch();
        }

        string GetPositionFen()
        {
            // Generate a simplified position string (not full FEN, just for position tracking)
            System.Text.StringBuilder sb = new();
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    var piece = board[x, y];
                    if (piece.Type == PieceType.None)
                        sb.Append('.');
                    else
                        sb.Append((char)((int)piece.Type * 2 + (int)piece.Color));
                }
                sb.Append('/');
            }
            return sb.ToString();
        }

        int CountPositionOccurrences(string position)
        {
            int count = 0;
            foreach (var pos in moveHistory)
                if (pos == position)
                    count++;
            return count;
        }

        bool IsDrawByInsufficientMaterial()
        {
            List<Piece> whitePieces = new List<Piece>();
            List<Piece> blackPieces = new List<Piece>();

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = board[x, y];
                    if (piece.Type == PieceType.None) continue;

                    if (piece.Color == PieceColor.White) whitePieces.Add(piece);
                    else blackPieces.Add(piece);
                }
            }

            // Only kings
            if (whitePieces.Count == 1 && blackPieces.Count == 1)
                return true;

            // King + single minor piece vs King
            if (whitePieces.Count == 2 && blackPieces.Count == 1)
            {
                var minor = whitePieces.Find(p => p.Type != PieceType.King);
                if (minor.Type == PieceType.Bishop || minor.Type == PieceType.Knight)
                    return true;
            }

            if (blackPieces.Count == 2 && whitePieces.Count == 1)
            {
                var minor = blackPieces.Find(p => p.Type != PieceType.King);
                if (minor.Type == PieceType.Bishop || minor.Type == PieceType.Knight)
                    return true;
            }

            // King + bishop vs King + bishop (same color)
            if (whitePieces.Count == 2 && blackPieces.Count == 2)
            {
                var whiteMinor = whitePieces.Find(p => p.Type != PieceType.King);
                var blackMinor = blackPieces.Find(p => p.Type != PieceType.King);

                if (whiteMinor.Type == PieceType.Bishop && blackMinor.Type == PieceType.Bishop)
                {
                    // Optional: check if bishops are on same color squares
                    return true; // draw
                }
            }

            return false;
        }

        bool HasSufficientMaterial(PieceColor color)
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = board[x, y];
                    if (piece.Type == PieceType.None || piece.Color != color) continue;

                    if (piece.Type == PieceType.Pawn || piece.Type == PieceType.Rook || piece.Type == PieceType.Queen)
                        return true; // enough to checkmate

                    // King + bishop/knight is not sufficient if it's alone
                }
            }
            return false;
        }
    }
}