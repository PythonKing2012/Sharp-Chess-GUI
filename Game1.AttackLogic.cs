using Microsoft.Xna.Framework;

namespace Chess2D
{
    public partial class Game1
    {
        bool IsKingInCheck(PieceColor color)
        {
            Point kingPos = FindKing(color);
            return IsSquareUnderAttack(kingPos, color);
        }

        bool IsSquareUnderAttack(Point square, PieceColor defendingColor)
        {
            PieceColor attackingColor = defendingColor == PieceColor.White ? PieceColor.Black : PieceColor.White;

            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                {
                    var piece = board[x, y];
                    if (piece.Type == PieceType.None || piece.Color != attackingColor)
                        continue;

                    if (CanPieceAttack(new Point(x, y), square))
                        return true;
                }

            return false;
        }

        bool CanPieceAttack(Point from, Point to)
        {
            var piece = board[from.X, from.Y];
            if (piece.Type == PieceType.None) return false;

            int dx = to.X - from.X;
            int dy = to.Y - from.Y;

            return piece.Type switch
            {
                PieceType.Pawn => CanPawnAttack(from, to, piece.Color),
                PieceType.Knight => (System.Math.Abs(dx) == 2 && System.Math.Abs(dy) == 1) ||
                                    (System.Math.Abs(dx) == 1 && System.Math.Abs(dy) == 2),
                PieceType.Bishop => System.Math.Abs(dx) == System.Math.Abs(dy) && dx != 0 && IsPathClear(from, to),
                PieceType.Rook => (dx == 0 || dy == 0) && (dx != 0 || dy != 0) && IsPathClear(from, to),
                PieceType.Queen => (((dx == 0 || dy == 0) && (dx != 0 || dy != 0)) ||
                                    (System.Math.Abs(dx) == System.Math.Abs(dy) && dx != 0)) && IsPathClear(from, to),
                PieceType.King => System.Math.Abs(dx) <= 1 && System.Math.Abs(dy) <= 1 && (dx != 0 || dy != 0),
                _ => false
            };
        }

        bool CanPawnAttack(Point from, Point to, PieceColor color)
        {
            int dy = to.Y - from.Y;
            int dx = to.X - from.X;
            int direction = color == PieceColor.White ? -1 : 1;

            return System.Math.Abs(dx) == 1 && dy == direction;
        }

        Point FindKing(PieceColor color)
        {
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    if (board[x, y].Type == PieceType.King && board[x, y].Color == color)
                        return new Point(x, y);

            return new Point(-1, -1);
        }

        bool HasLegalMoves(PieceColor color)
        {
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    if (board[x, y].Color == color)
                        for (int tx = 0; tx < 8; tx++)
                            for (int ty = 0; ty < 8; ty++)
                                if (IsValidMove(new Point(x, y), new Point(tx, ty)))
                                    return true;
            return false;
        }

        bool IsStalemate(PieceColor color)
        {
            return !IsKingInCheck(color) && !HasLegalMoves(color);
        }
    }
}