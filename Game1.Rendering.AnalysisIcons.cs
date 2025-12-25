using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Chess2D
{
    public partial class Game1
    {
        private Texture2D winnerIcon;
        private Texture2D lostClockBlackIcon;
        private Texture2D lostClockWhiteIcon;
        private Texture2D checkmateBlackIcon;
        private Texture2D checkmateWhiteIcon;
        private Texture2D drawWhiteIcon;
        private Texture2D drawBlackIcon;

        void LoadAnalysisIcons()
        {
            winnerIcon = Content.Load<Texture2D>("winner");
            lostClockBlackIcon = Content.Load<Texture2D>("lost clock black");
            lostClockWhiteIcon = Content.Load<Texture2D>("lost clock white");
            checkmateBlackIcon = Content.Load<Texture2D>("checkmate black");
            checkmateWhiteIcon = Content.Load<Texture2D>("checkmate white");
            drawWhiteIcon = Content.Load<Texture2D>("draw white");
            drawBlackIcon = Content.Load<Texture2D>("draw black");
        }

        void DrawAnalysisIcons()
        {
            if (gameStatus == "Checkmate")
            {
                DrawWinnerIcon();
                DrawCheckmateIcon();
            }
            else if (gameStatus == "White wins on time" || gameStatus == "Black wins on time")
            {
                DrawWinnerIcon();
                DrawLostClockIcon();
            }
            else if (gameStatus == "Stalemate" || gameStatus == "Draw by Fifty-Move Rule" || gameStatus == "Draw by Threefold Repetition" || gameStatus == "Draw by Insufficient Material" || gameStatus == "Draw on time")
            {
                DrawDrawIcons();
            }
        }

        void DrawWinnerIcon()
        {
            // Determine who won (only called for checkmate)
            PieceColor losingColor = currentTurn;
            PieceColor winningColor = losingColor == PieceColor.White ? PieceColor.Black : PieceColor.White;

            var winningKing = FindKing(winningColor);
            int scaledTileSize = (int)(TileSize * boardScale);
            int iconSize = scaledTileSize / 2;

            if (winningKing.X != -1 && winnerIcon != null)
            {
                // Position in top right corner of the square
                double iconX = boardOffsetX + winningKing.X * scaledTileSize + scaledTileSize - (iconSize / 1.5);
                double iconY = boardOffsetY + winningKing.Y * scaledTileSize - (iconSize / 2.5);

                _spriteBatch.Draw(winnerIcon,
                    new Rectangle((int)iconX, (int)iconY, iconSize, iconSize),
                    Color.White);
            }
        }

        void DrawLostClockIcon()
        {
            // Determine who lost on time
            PieceColor losingColor = PieceColor.White;
            Texture2D lostClockIcon = lostClockWhiteIcon;

            if (gameStatus == "White wins on time")
            {
                losingColor = PieceColor.Black;
                lostClockIcon = lostClockBlackIcon;
            }
            else if (gameStatus == "Black wins on time")
            {
                losingColor = PieceColor.White;
                lostClockIcon = lostClockWhiteIcon;
            }

            var losingKing = FindKing(losingColor);
            int scaledTileSize = (int)(TileSize * boardScale);
            int iconSize = scaledTileSize / 2;

            if (losingKing.X != -1 && lostClockIcon != null)
            {
                // Position in top right corner of the square
                double iconX = boardOffsetX + losingKing.X * scaledTileSize + scaledTileSize - (iconSize / 1.5);
                double iconY = boardOffsetY + losingKing.Y * scaledTileSize - (iconSize / 2.5);

                _spriteBatch.Draw(lostClockIcon,
                    new Rectangle((int)iconX, (int)iconY, iconSize, iconSize),
                    Color.White);
            }
        }

        void DrawCheckmateIcon()
        {
            PieceColor losingColor = currentTurn;
            Texture2D checkmateIcon = checkmateWhiteIcon;

            if (losingColor == PieceColor.White)
            {
                checkmateIcon = checkmateWhiteIcon;
            }
            else if (losingColor == PieceColor.Black)
            {
                checkmateIcon = checkmateBlackIcon;
            }

            var losingKing = FindKing(losingColor);
            int scaledTileSize = (int)(TileSize * boardScale);
            int iconSize = scaledTileSize / 2;

            if (losingKing.X != -1 && checkmateIcon != null)
            {
                // Position in top right corner of the square
                double iconX = boardOffsetX + losingKing.X * scaledTileSize + scaledTileSize - (iconSize / 1.5);
                double iconY = boardOffsetY + losingKing.Y * scaledTileSize - (iconSize / 2.5);

                _spriteBatch.Draw(checkmateIcon,
                    new Rectangle((int)iconX, (int)iconY, iconSize, iconSize),
                    Color.White);
            }
        }

        void DrawDrawIcons()
        {
            int scaledTileSize = (int)(TileSize * boardScale);
            int iconSize = scaledTileSize / 2;

            var whiteKing = FindKing(PieceColor.White);
            var blackKing = FindKing(PieceColor.Black);

            if (whiteKing.X != -1 && drawWhiteIcon != null)
            {
                double x = boardOffsetX + whiteKing.X * scaledTileSize + scaledTileSize - (iconSize / 1.5);
                double y = boardOffsetY + whiteKing.Y * scaledTileSize - (iconSize / 2.5);

                _spriteBatch.Draw(
                    drawWhiteIcon,
                    new Rectangle((int)x, (int)y, iconSize, iconSize),
                    Color.White);
            }

            if (blackKing.X != -1 && drawBlackIcon != null)
            {
                double x = boardOffsetX + blackKing.X * scaledTileSize + scaledTileSize - (iconSize / 1.5);
                double y = boardOffsetY + blackKing.Y * scaledTileSize - (iconSize / 2.5);

                _spriteBatch.Draw(
                    drawBlackIcon,
                    new Rectangle((int)x, (int)y, iconSize, iconSize),
                    Color.White);
            }
        }
    }
}