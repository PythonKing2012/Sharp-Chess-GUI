using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Chess2D
{
    public partial class Game1
    {
        List<Point> GetLegalMoves(Point from)
        {
            var moves = new List<Point>();

            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    if (IsValidMove(from, new Point(x, y)))
                        moves.Add(new Point(x, y));

            return moves;
        }

        void DrawBoard()
        {
            int scaledTileSize = (int)(TileSize * boardScale);
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                {
                    bool light = (x + y) % 2 == 0;
                    Color color = light ? Color.Bisque : Color.SaddleBrown;

                    _spriteBatch.Draw(pixel,
                        new Rectangle(boardOffsetX + x * scaledTileSize, boardOffsetY + y * scaledTileSize, scaledTileSize, scaledTileSize),
                        color);
                }
        }

        void DrawLastMove()
        {
            if (lastMoveFrom != null && lastMoveTo != null)
            {
                int scaledTileSize = (int)(TileSize * boardScale);
                _spriteBatch.Draw(pixel,
                    new Rectangle(boardOffsetX + lastMoveFrom.Value.X * scaledTileSize, boardOffsetY + lastMoveFrom.Value.Y * scaledTileSize, scaledTileSize, scaledTileSize),
                    Color.LimeGreen * 0.3f);

                _spriteBatch.Draw(pixel,
                    new Rectangle(boardOffsetX + lastMoveTo.Value.X * scaledTileSize, boardOffsetY + lastMoveTo.Value.Y * scaledTileSize, scaledTileSize, scaledTileSize),
                    Color.LimeGreen * 0.3f);
            }
        }

        void DrawLegalMoves()
        {
            if (selectedSquare != null && promotingPawnSquare == null)
            {
                int scaledTileSize = (int)(TileSize * boardScale);
                foreach (var move in GetLegalMoves(selectedSquare.Value))
                {
                    int cx = boardOffsetX + move.X * scaledTileSize + scaledTileSize / 2;
                    int cy = boardOffsetY + move.Y * scaledTileSize + scaledTileSize / 2;
                    DrawFilledCircle(cx, cy, scaledTileSize / 5, Color.Gray * 0.7f);
                }

                _spriteBatch.Draw(pixel,
                    new Rectangle(boardOffsetX + selectedSquare.Value.X * scaledTileSize, boardOffsetY + selectedSquare.Value.Y * scaledTileSize, scaledTileSize, scaledTileSize),
                    Color.Yellow * 0.4f);
            }
        }

        void DrawFilledCircle(int cx, int cy, int r, Color color)
        {
            for (int x = -r; x <= r; x++)
                for (int y = -r; y <= r; y++)
                    if (x * x + y * y <= r * r)
                        _spriteBatch.Draw(pixel, new Rectangle(cx + x, cy + y, 1, 1), color);
        }

        void DrawCheck()
        {
            var whiteKing = FindKing(PieceColor.White);
            var blackKing = FindKing(PieceColor.Black);
            int scaledTileSize = (int)(TileSize * boardScale);

            if (whiteKing.X != -1 && IsKingInCheck(PieceColor.White))
                _spriteBatch.Draw(pixel,
                    new Rectangle(boardOffsetX + whiteKing.X * scaledTileSize, boardOffsetY + whiteKing.Y * scaledTileSize, scaledTileSize, scaledTileSize),
                    Color.Red * 0.5f);

            if (blackKing.X != -1 && IsKingInCheck(PieceColor.Black))
                _spriteBatch.Draw(pixel,
                    new Rectangle(boardOffsetX + blackKing.X * scaledTileSize, boardOffsetY + blackKing.Y * scaledTileSize, scaledTileSize, scaledTileSize),
                    Color.Red * 0.5f);
        }
    }
}