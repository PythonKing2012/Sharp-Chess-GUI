using Microsoft.Xna.Framework;

using Microsoft.Xna.Framework.Graphics;

using Microsoft.Xna.Framework.Input;

using System.Collections.Generic;



namespace Chess2D

{

    public partial class Game1

    {

        void LoadTextures()

        {

            pixel = new Texture2D(GraphicsDevice, 1, 1);

            pixel.SetData(new[] { Color.White });



            pieceTextures = new Dictionary<string, Texture2D>

            {

                ["wp"] = Content.Load<Texture2D>("wp"),

                ["wr"] = Content.Load<Texture2D>("wr"),

                ["wn"] = Content.Load<Texture2D>("wn"),

                ["wb"] = Content.Load<Texture2D>("wb"),

                ["wq"] = Content.Load<Texture2D>("wq"),

                ["wk"] = Content.Load<Texture2D>("wk"),

                ["bp"] = Content.Load<Texture2D>("bp"),

                ["br"] = Content.Load<Texture2D>("br"),

                ["bn"] = Content.Load<Texture2D>("bn"),

                ["bb"] = Content.Load<Texture2D>("bb"),

                ["bq"] = Content.Load<Texture2D>("bq"),

                ["bk"] = Content.Load<Texture2D>("bk"),

            };

        }



        void HandleInputAndAnimation(GameTime gameTime)

        {
            int scaledTileSize = (int)(TileSize * boardScale);

            if (Keyboard.GetState().IsKeyDown(Keys.Escape))

                Exit();



            if (animatingPiece != null || animatingRook != null)

            {

                animationProgress += gameTime.ElapsedGameTime.TotalSeconds / animationDuration;

                if (animationProgress >= 1.0)

                {

                    animatingPiece = null;

                    animatingRook = null;

                    animationProgress = 0;

                }

            }



            var mouse = Mouse.GetState();



            if (previousMouseState == ButtonState.Pressed && mouse.LeftButton == ButtonState.Released)

            {

                int x = (mouse.X - boardOffsetX) / scaledTileSize;

                int y = (mouse.Y - boardOffsetY) / scaledTileSize;



                // Don't allow moves if game has ended in a draw

                if (gameStatus != "")

                {

                    if (selectedSquare != null)

                        selectedSquare = null;

                    previousMouseState = mouse.LeftButton;

                    return;

                }



                if (x >= 0 && x < 8 && y >= 0 && y < 8)

                {

                    if (promotingPawnSquare != null)

                    {

                        PieceType promoteTo = y switch

                        {

                            0 => PieceType.Queen,

                            1 => PieceType.Rook,

                            2 => PieceType.Bishop,

                            _ => PieceType.Knight

                        };



                        board[promotingPawnSquare.Value.X, promotingPawnSquare.Value.Y] =

                            new Piece { Type = promoteTo, Color = board[promotingPawnSquare.Value.X, promotingPawnSquare.Value.Y].Color };



                        promotingPawnSquare = null;

                        currentTurn = currentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;

                        selectedSquare = null;

                    }

                    else if (selectedSquare == null)

                    {

                        if (board[x, y].Type != PieceType.None && board[x, y].Color == currentTurn)

                            selectedSquare = new Point(x, y);

                    }

                    else

                    {

                        if (IsValidMove(selectedSquare.Value, new Point(x, y)))

                        {

                            animatingPiece = selectedSquare.Value;

                            animationStart = new Vector2(boardOffsetX + selectedSquare.Value.X * scaledTileSize, boardOffsetY + selectedSquare.Value.Y * scaledTileSize);

                            animationTarget = new Vector2(boardOffsetX + x * scaledTileSize, boardOffsetY + y * scaledTileSize);

                            animationProgress = 0;



                            MovePiece(selectedSquare.Value, new Point(x, y));

                            lastMoveFrom = selectedSquare;

                            lastMoveTo = new Point(x, y);



                            if (board[x, y].Type == PieceType.Pawn && (y == 0 || y == 7))

                                promotingPawnSquare = new Point(x, y);

                            else

                            {

                                currentTurn = currentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;



                                // Check for checkmate or stalemate after turn switch

                                if (IsKingInCheck(currentTurn) && !HasLegalMoves(currentTurn))

                                    gameStatus = "Checkmate";

                                else if (IsStalemate(currentTurn))

                                    gameStatus = "Stalemate";

                            }



                            selectedSquare = null;

                        }

                        else selectedSquare = null;

                    }

                }

            }



            previousMouseState = mouse.LeftButton;

        }

    }

}