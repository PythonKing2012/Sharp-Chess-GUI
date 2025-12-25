using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Chess2D
{
    public partial class Game1
    {
        void DrawPromotionUI()
        {
            if (promotingPawnSquare == null) return;

            var pos = promotingPawnSquare.Value;
            int scaledTileSize = (int)(TileSize * boardScale);
            int y = 0;

            foreach (PieceType type in new[]
                     { PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight })
            {
                _spriteBatch.Draw(pixel,
                    new Rectangle(boardOffsetX + pos.X * scaledTileSize, boardOffsetY + y * scaledTileSize, scaledTileSize, scaledTileSize),
                    Color.DarkGray);

                string key = (board[pos.X, pos.Y].Color == PieceColor.White ? "w" : "b") +
                             (type == PieceType.Queen ? "q" :
                              type == PieceType.Rook ? "r" :
                              type == PieceType.Bishop ? "b" : "n");

                _spriteBatch.Draw(pieceTextures[key],
                    new Rectangle(boardOffsetX + pos.X * scaledTileSize, boardOffsetY + y * scaledTileSize, scaledTileSize, scaledTileSize),
                    Color.White);

                y++;
            }
        }

        void DrawGameStatus()
        {
            if (gameStatus == "") return;

            chessClock.Stop();

            var whiteKing = FindKing(PieceColor.White);
            var blackKing = FindKing(PieceColor.Black);
            int scaledTileSize = (int)(TileSize * boardScale);

            if (gameStatus == "Stalemate" || gameStatus == "Draw by Fifty-Move Rule" || gameStatus == "Draw by Threefold Repetition" || gameStatus == "Draw by Insufficient Material" || gameStatus == "Draw on time")
            {
                // Both kings gray for draw conditions
                if (whiteKing.X != -1)
                    _spriteBatch.Draw(pixel,
                        new Rectangle(boardOffsetX + whiteKing.X * scaledTileSize, boardOffsetY + whiteKing.Y * scaledTileSize, scaledTileSize, scaledTileSize),
                        Color.Gray * 0.7f);

                if (blackKing.X != -1)
                    _spriteBatch.Draw(pixel,
                        new Rectangle(boardOffsetX + blackKing.X * scaledTileSize, boardOffsetY + blackKing.Y * scaledTileSize, scaledTileSize, scaledTileSize),
                        Color.Gray * 0.7f);
            }
            else if (gameStatus == "Checkmate" || gameStatus == "White wins on time" || gameStatus == "Black wins on time")
            {
                // Determine who won based on whose turn it is (the player who just moved won)
                PieceColor losingColor = currentTurn; // The player whose turn it is has lost

                if (gameStatus == "White wins on time")
                {
                    losingColor = PieceColor.Black;
                }
                else if (gameStatus == "Black wins on time")
                {
                    losingColor = PieceColor.White;
                }

                PieceColor winningColor = losingColor == PieceColor.White ? PieceColor.Black : PieceColor.White;

                var losingKing = FindKing(losingColor);
                var winningKing = FindKing(winningColor);

                // Losing king square is dark red
                if (losingKing.X != -1)
                    _spriteBatch.Draw(pixel,
                        new Rectangle(boardOffsetX + losingKing.X * scaledTileSize, boardOffsetY + losingKing.Y * scaledTileSize, scaledTileSize, scaledTileSize),
                        Color.DarkRed * 0.7f);

                // Winning king square is dark green
                if (winningKing.X != -1)
                    _spriteBatch.Draw(pixel,
                        new Rectangle(boardOffsetX + winningKing.X * scaledTileSize, boardOffsetY + winningKing.Y * scaledTileSize, scaledTileSize, scaledTileSize),
                        Color.DarkGreen * 0.7f);
            }
        }
    }
}