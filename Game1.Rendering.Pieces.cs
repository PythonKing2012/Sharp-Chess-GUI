using Microsoft.Xna.Framework;

using Microsoft.Xna.Framework.Graphics;



namespace Chess2D

{

    public partial class Game1

    {

        void DrawPieces()

        {

            int scaledTileSize = (int)(TileSize * boardScale);

            for (int x = 0; x < 8; x++)

                for (int y = 0; y < 8; y++)

                {

                    var p = board[x, y];

                    if (p.Type == PieceType.None) continue;



                    if (animatingPiece != null && lastMoveTo != null &&

                        lastMoveTo.Value.X == x && lastMoveTo.Value.Y == y)

                        continue;



                    if (animatingRook != null)

                    {

                        int rx = (int)(rookAnimationTarget.X - boardOffsetX) / scaledTileSize;

                        int ry = (int)(rookAnimationTarget.Y - boardOffsetY) / scaledTileSize;

                        if (x == rx && y == ry)

                            continue;

                    }



                    string key = (p.Color == PieceColor.White ? "w" : "b") + p.Type switch

                    {

                        PieceType.Pawn => "p",

                        PieceType.Knight => "n",

                        PieceType.Bishop => "b",

                        PieceType.Rook => "r",

                        PieceType.Queen => "q",

                        PieceType.King => "k",

                        _ => ""

                    };



                    _spriteBatch.Draw(pieceTextures[key],

                        new Rectangle(boardOffsetX + x * scaledTileSize, boardOffsetY + y * scaledTileSize, scaledTileSize, scaledTileSize),

                        Color.White);

                }



            double ease = 1 - System.Math.Pow(1 - animationProgress, 3);



            if (animatingPiece != null && lastMoveTo != null)

            {

                var p = board[lastMoveTo.Value.X, lastMoveTo.Value.Y];

                Vector2 pos = Vector2.Lerp(animationStart, animationTarget, (float)ease);

                string key = (p.Color == PieceColor.White ? "w" : "b") +

                             (p.Type == PieceType.Pawn ? "p" :

                              p.Type == PieceType.Knight ? "n" :

                              p.Type == PieceType.Bishop ? "b" :

                              p.Type == PieceType.Rook ? "r" :

                              p.Type == PieceType.Queen ? "q" : "k");



                _spriteBatch.Draw(pieceTextures[key],

                    new Rectangle((int)pos.X, (int)pos.Y, scaledTileSize, scaledTileSize),

                    Color.White);

            }



            if (animatingRook != null)

            {

                var rook = board[(int)(rookAnimationTarget.X - boardOffsetX) / scaledTileSize, (int)(rookAnimationTarget.Y - boardOffsetY) / scaledTileSize];

                Vector2 pos = Vector2.Lerp(rookAnimationStart, rookAnimationTarget, (float)ease);

                string key = (rook.Color == PieceColor.White ? "w" : "b") + "r";



                _spriteBatch.Draw(pieceTextures[key],

                    new Rectangle((int)pos.X, (int)pos.Y, scaledTileSize, scaledTileSize),

                    Color.White);

            }

        }

    }

}