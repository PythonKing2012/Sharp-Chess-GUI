using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Chess2D
{
    public partial class Game1
    {
        public class Clock
        {
            private TimeSpan whiteTime;
            private TimeSpan blackTime;
            private TimeSpan whiteIncrement;
            private TimeSpan blackIncrement;
            private bool clockRunning = false;
            private bool whiteToMove = true;

            private SpriteFont font;
            private Texture2D pixel;
            private int padding = 10;

            // Thresholds
            private readonly TimeSpan warningTime = TimeSpan.FromSeconds(5);
            private readonly TimeSpan criticalTime = TimeSpan.FromSeconds(1);

            public Clock(SpriteFont font, GraphicsDevice graphics, TimeSpan whiteInitial, TimeSpan blackInitial,
                         TimeSpan whiteIncrement, TimeSpan blackIncrement)
            {
                this.font = font;
                this.whiteTime = whiteInitial;
                this.blackTime = blackInitial;
                this.whiteIncrement = whiteIncrement;
                this.blackIncrement = blackIncrement;

                pixel = new Texture2D(graphics, 1, 1);
                pixel.SetData(new[] { Color.White });
            }

            public TimeSpan WhiteTime() { return whiteTime; }
            public TimeSpan BlackTime() { return blackTime; }

            public void StartIfNeeded()
            {
                if (!clockRunning)
                    clockRunning = true;
            }

            public void Stop()
            {
                if (clockRunning)
                    clockRunning = false;
            }

            public void Switch()
            {
                if (whiteToMove)
                    whiteTime += whiteIncrement;
                else
                    blackTime += blackIncrement;

                whiteToMove = !whiteToMove;
            }

            public void Update(GameTime gameTime)
            {
                if (!clockRunning) return;

                var delta = gameTime.ElapsedGameTime;

                if (whiteToMove)
                    whiteTime -= delta;
                else
                    blackTime -= delta;

                if (whiteTime < TimeSpan.Zero) whiteTime = TimeSpan.Zero;
                if (blackTime < TimeSpan.Zero) blackTime = TimeSpan.Zero;
            }

            private string FormatTime(TimeSpan t)
            {
                if (t <= TimeSpan.Zero)
                    return "0.0"; // Show 0.0 when time is zero

                if (t <= criticalTime)
                    return $"{t.Seconds:0}.{t.Milliseconds:000}"; // Show milliseconds to 3 decimal places

                return $"{(int)t.TotalMinutes:00}:{t.Seconds:00}";
            }

            private Color GetTimeColor(TimeSpan t, Color color)
            {
                if (t <= warningTime)
                    return Color.Red;
                return color;
            }

            public void Draw(SpriteBatch spriteBatch, Vector2 whitePos, Vector2 blackPos)
            {
                string whiteText = $"White: {FormatTime(whiteTime)}";
                string blackText = $"Black: {FormatTime(blackTime)}";

                Vector2 whiteSize = font.MeasureString(whiteText);
                Vector2 blackSize = font.MeasureString(blackText);

                Color whiteBoxColor = new Color(215, 215, 217);
                Color blackBoxColor = new Color(15, 15, 25);

                // WHITE clock box
                Rectangle whiteRect = new Rectangle((int)whitePos.X - padding, (int)whitePos.Y - padding,
                                                    (int)whiteSize.X + 2 * padding, (int)whiteSize.Y + 2 * padding);
                spriteBatch.Draw(pixel, whiteRect, whiteBoxColor);
                spriteBatch.DrawString(font, whiteText, whitePos, GetTimeColor(whiteTime, blackBoxColor));

                // BLACK clock box
                Rectangle blackRect = new Rectangle((int)blackPos.X - padding, (int)blackPos.Y - padding,
                                                    (int)blackSize.X + 2 * padding, (int)blackSize.Y + 2 * padding);
                spriteBatch.Draw(pixel, blackRect, blackBoxColor);
                spriteBatch.DrawString(font, blackText, blackPos, GetTimeColor(blackTime, whiteBoxColor));
            }

            public string WhiteTimeString => FormatTime(whiteTime);
            public string BlackTimeString => FormatTime(blackTime);

            public void Reset(TimeSpan whiteInitial, TimeSpan blackInitial)
            {
                whiteTime = whiteInitial;
                blackTime = blackInitial;
                clockRunning = false;
                whiteToMove = true;
            }
        }
    }
}