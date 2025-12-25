using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Chess2D
{
    public partial class Game1 : Game
    {
        GraphicsDeviceManager _graphics;
        SpriteBatch _spriteBatch;

        // Offset for board positioning (middle-left and center)
        int boardOffsetX;
        int boardOffsetY;

        // Customizable board appearance
        float boardXOffset = 0.2125f;  // 0 = left edge, 0.5 = center, 1 = right edge
        float boardYOffset = 0.425f;   // 0 = top edge, 0.5 = center, 1 = bottom edge
        float boardScale = 0.75f;      // 1.0 = normal size, 0.5 = half size, 2.0 = double size

        // ------------------ CLOCK ------------------
        private Clock chessClock;
        private SpriteFont clockFont;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            Window.AllowUserResizing = true;
        }

        private void CheckForTimeout()
        {
            if (!string.IsNullOrEmpty(gameStatus))
                return; // already game over

            if (chessClock.WhiteTime() <= TimeSpan.Zero)
            {
                if (HasSufficientMaterial(PieceColor.Black))
                    gameStatus = "Black wins on time";
                else
                    gameStatus = "Draw on time";

                chessClock.Stop();
            }
            else if (chessClock.BlackTime() <= TimeSpan.Zero)
            {
                if (HasSufficientMaterial(PieceColor.White))
                    gameStatus = "White wins on time";
                else
                    gameStatus = "Draw on time";

                chessClock.Stop();
            }
        }

        protected override void Initialize()
        {
            var form = (System.Windows.Forms.Form)System.Windows.Forms.Form.FromHandle(Window.Handle);
            form.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            SetupBoard();
            base.Initialize();
        }

        protected override void BeginRun()
        {
            var form = (System.Windows.Forms.Form)System.Windows.Forms.Form.FromHandle(Window.Handle);
            form.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            var workingArea = System.Windows.Forms.Screen.FromControl(form).WorkingArea;
            _graphics.PreferredBackBufferWidth = workingArea.Width;
            _graphics.PreferredBackBufferHeight = workingArea.Height;
            _graphics.IsFullScreen = false;
            _graphics.ApplyChanges();

            base.BeginRun();
        }

        private void UpdateBoardOffset()
        {
            int boardWidth = (int)(8 * TileSize * boardScale);
            int boardHeight = (int)(8 * TileSize * boardScale);
            boardOffsetX = (int)(GraphicsDevice.Viewport.Width * boardXOffset) - (boardWidth / 2);
            boardOffsetY = (int)(GraphicsDevice.Viewport.Height * boardYOffset) - (boardHeight / 2);
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            LoadTextures();

            LoadAnalysisIcons();

            // Load the font for the clock
            clockFont = Content.Load<SpriteFont>("ClockFont");

            // Initialize the clock (10 min per player)
            chessClock = new Clock(
                clockFont,
                GraphicsDevice,
                TimeSpan.FromMinutes(10),  // White initial
                TimeSpan.FromMinutes(10),   // Black initial
                TimeSpan.FromSeconds(1),   // White increment
                TimeSpan.FromSeconds(1)    // Black increment
            );
        }

        protected override void Update(GameTime gameTime)
        {
            UpdateBoardOffset();
            HandleInputAndAnimation(gameTime);

            // Update the chess clock
            chessClock.Update(gameTime);

            CheckForTimeout();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(5, 5, 10)); // dark gray-blue background

            _spriteBatch.Begin();

            DrawBoard();
            DrawLastMove();
            DrawLegalMoves();
            DrawCheck();
            DrawGameStatus();
            DrawPieces();
            DrawAnalysisIcons();
            DrawPromotionUI();

            // Draw the clocks
            string whiteText = chessClock.WhiteTimeString;
            string blackText = chessClock.BlackTimeString;
            Vector2 whiteSize = clockFont.MeasureString(whiteText);
            Vector2 blackSize = clockFont.MeasureString(blackText);

            // Total height of both clocks plus padding between
            int paddingBetween = 40;
            float totalHeight = whiteSize.Y + blackSize.Y + paddingBetween;

            // Center vertically next to the board
            float clocksX = boardOffsetX + 8 * TileSize * boardScale + 20; // to the right of the board
            float clocksY = boardOffsetY + (8 * TileSize * boardScale - totalHeight) / 2;

            // Set positions
            Vector2 blackPos = new Vector2(clocksX, clocksY); // black clock on top
            Vector2 whitePos = new Vector2(clocksX, clocksY + blackSize.Y + paddingBetween); // white clock below

            chessClock.Draw(_spriteBatch, whitePos, blackPos);

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        // ------------------ HELPER STRUCT ------------------
        internal record struct NewStruct(int Item1, int Item2, int Item3)
        {
            public static implicit operator (int, int, int)(NewStruct value)
            {
                return (value.Item1, value.Item2, value.Item3);
            }

            public static implicit operator NewStruct((int, int, int) value)
            {
                return new NewStruct(value.Item1, value.Item2, value.Item3);
            }
        }
    }
}