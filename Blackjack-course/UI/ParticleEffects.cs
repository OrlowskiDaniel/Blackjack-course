using System;
using System.Collections.Generic;
using System.Drawing;

namespace Blackjack_course
{
    // one moving thing of an effect: a snowflake, a coin, an ember...
    public class Particle
    {
        public float X, Y, SpeedX, SpeedY; // pixels, and pixels per second
        public float Age, Life;            // seconds
        public float Phase;                // own random number, so they don't all move the same
        public int Size;
    }

    // moving particles over the felt of a special level.
    // A new effect = a new subclass that says how a particle starts and how it looks
    public abstract class ParticleEffect
    {
        protected static readonly Random Rng = new Random();
        // most of the table lies under the controls, so there have to be more than you will see
        private const float Density = 2.2f;
        private readonly List<Particle> particles = new List<Particle>();
        private Size area;

        protected virtual int Count => 60;

        // a new particle. anywhere = the level starts, so spread them over the whole table
        protected abstract Particle Spawn(Size area, bool anywhere);
        protected abstract void Draw(Graphics g, Particle p);

        protected virtual void Move(Particle p, float seconds)
        {
            p.X += p.SpeedX * seconds;
            p.Y += p.SpeedY * seconds;
        }

        // share = part of the normal number of particles, for levels with more than one effect
        public void Start(Size tableSize, float share)
        {
            area = tableSize;
            particles.Clear();
            for (int i = 0; i < Count * Density * share; i++)
            {
                Particle p = Spawn(area, true);
                p.Age = Between(0, p.Life);
                particles.Add(p);
            }
        }

        public void Step(float seconds)
        {
            for (int i = 0; i < particles.Count; i++)
            {
                Particle p = particles[i];
                p.Age += seconds;
                Move(p, seconds);
                int m = p.Size + 60; // room to start and end outside the table
                if (p.Age > p.Life || p.X < -m || p.X > area.Width + m || p.Y < -m || p.Y > area.Height + m)
                    particles[i] = Spawn(area, false);
            }
        }

        public void Paint(Graphics g)
        {
            foreach (Particle p in particles) Draw(g, p);
        }

        // -- helpers for the effects -----------------------------

        protected static float Between(float low, float high) => low + (float)Rng.NextDouble() * (high - low);

        // goes from -1 to 1 and back, speed = times per second
        protected static float Wave(Particle p, float speed) => (float)Math.Sin((p.Age * speed + p.Phase) * Math.PI * 2);

        // comes in and goes out softly, 0 to 1
        protected static float Fade(Particle p)
        {
            float edge = Math.Min(p.Age, p.Life - p.Age) / Math.Min(1f, p.Life / 3);
            return Math.Max(0f, Math.Min(1f, edge));
        }

        // a block on the 2x pixel grid of the game
        protected static void Block(Graphics g, Color color, float alpha, float x, float y, int w, int h)
        {
            using (var brush = new SolidBrush(Color.FromArgb((int)(255 * alpha), color)))
                g.FillRectangle(brush, (int)(x / 2) * 2, (int)(y / 2) * 2, w, h);
        }
    }

    // sparks that rise from the fire
    public class EmberEffect : ParticleEffect
    {
        protected override Particle Spawn(Size area, bool anywhere) => new Particle
        {
            X = Between(0, area.Width), Y = anywhere ? Between(0, area.Height) : area.Height + 10,
            SpeedY = -Between(50, 130), Life = Between(5, 12), Phase = Between(0, 1), Size = Rng.Next(1, 4) * 2
        };

        protected override void Move(Particle p, float seconds)
        {
            base.Move(p, seconds);
            p.X += Wave(p, 0.4f) * 40 * seconds;
        }

        protected override void Draw(Graphics g, Particle p)
        {
            float glow = 0.6f + 0.4f * Wave(p, 2f);
            Block(g, Pal.Red, 0.35f * Fade(p) * glow, p.X - 2, p.Y - 2, p.Size + 4, p.Size + 4);
            Block(g, p.Phase < 0.3f ? Pal.Gold : Pal.Orange, Fade(p) * glow, p.X, p.Y, p.Size, p.Size);
        }
    }

    // slow banks of fog
    public class FogEffect : ParticleEffect
    {
        private static readonly Color fog = ColorTranslator.FromHtml("#93a6db");
        protected override int Count => 26;

        protected override Particle Spawn(Size area, bool anywhere) => new Particle
        {
            X = Between(-100, area.Width), Y = Between(-20, area.Height), SpeedX = Between(12, 34),
            Life = Between(8, 16), Phase = Between(0, 1), Size = Rng.Next(35, 80) * 2
        };

        // a flat cloud of three layers
        protected override void Draw(Graphics g, Particle p)
        {
            float alpha = 0.13f * Fade(p);
            int h = p.Size / 4;
            Block(g, fog, alpha, p.X, p.Y, p.Size * 2, h);
            Block(g, fog, alpha, p.X + p.Size * 0.3f, p.Y - h / 2, p.Size, h * 2);
            Block(g, fog, alpha, p.X + p.Size * 0.7f, p.Y + h / 3, p.Size, h);
        }
    }

    // spinning gold coins that fall into the pocket of the house
    public class CoinEffect : ParticleEffect
    {
        protected override int Count => 34;

        protected override Particle Spawn(Size area, bool anywhere) => new Particle
        {
            X = Between(0, area.Width), Y = anywhere ? Between(0, area.Height) : -20,
            SpeedY = Between(70, 170), Life = 20, Phase = Between(0, 1), Size = Rng.Next(5, 9) * 2
        };

        protected override void Draw(Graphics g, Particle p)
        {
            int w = Math.Max(2, (int)(p.Size * Math.Abs(Wave(p, 0.6f))) / 2 * 2); // turns around
            float x = p.X - w / 2f;
            Block(g, PixelAssets.Darken(Pal.Gold, 0.5f), 1, x - 2, p.Y + 2, w + 4, p.Size - 4);
            Block(g, PixelAssets.Darken(Pal.Gold, 0.5f), 1, x, p.Y, w, p.Size);
            Block(g, Pal.Gold, 1, x, p.Y + 2, w, p.Size - 4);
            if (w > 6) Block(g, Color.White, 0.7f, x + 2, p.Y + 4, 2, p.Size - 8);
        }
    }

    // grey dust that hangs in the air
    public class DustEffect : ParticleEffect
    {
        protected override int Count => 90;

        protected override Particle Spawn(Size area, bool anywhere) => new Particle
        {
            X = Between(0, area.Width), Y = Between(0, area.Height), SpeedX = Between(-10, 10), SpeedY = Between(-8, 12),
            Life = Between(4, 9), Phase = Between(0, 1), Size = Rng.Next(1, 3) * 2
        };

        protected override void Draw(Graphics g, Particle p) =>
            Block(g, Pal.Cream, 0.5f * Fade(p), p.X, p.Y + Wave(p, 0.2f) * 6, p.Size, p.Size);
    }

    // sand blown over the table
    public class SandEffect : ParticleEffect
    {
        private static readonly Color sand = ColorTranslator.FromHtml("#dcb980");
        protected override int Count => 90;

        protected override Particle Spawn(Size area, bool anywhere) => new Particle
        {
            X = anywhere ? Between(0, area.Width) : -30, Y = Between(0, area.Height),
            SpeedX = Between(180, 480), SpeedY = Between(-10, 30), Life = 12, Phase = Between(0, 1), Size = Rng.Next(2, 13) * 2
        };

        protected override void Draw(Graphics g, Particle p) =>
            Block(g, sand, 0.25f + 0.4f * p.Phase, p.X, p.Y + Wave(p, 0.5f) * 8, p.Size, 2);
    }

    public class SnowEffect : ParticleEffect
    {
        private static readonly Color ice = ColorTranslator.FromHtml("#c8f4f0");
        protected override int Count => 90;

        protected override Particle Spawn(Size area, bool anywhere) => new Particle
        {
            X = Between(0, area.Width), Y = anywhere ? Between(0, area.Height) : -10,
            SpeedY = Between(35, 100), Life = 25, Phase = Between(0, 1), Size = Rng.Next(1, 4) * 2
        };

        protected override void Move(Particle p, float seconds)
        {
            base.Move(p, seconds);
            p.X += Wave(p, 0.25f) * 30 * seconds;
        }

        protected override void Draw(Graphics g, Particle p)
        {
            if (p.Size < 6) { Block(g, ice, 0.75f, p.X, p.Y, p.Size, p.Size); return; }
            // the big ones are small crosses
            Block(g, ice, 0.9f, p.X + 4, p.Y, 2, 10);
            Block(g, ice, 0.9f, p.X, p.Y + 4, 10, 2);
            Block(g, Color.White, 1, p.X + 4, p.Y + 4, 2, 2);
        }
    }

    // gleams on the gold that light up and go out
    public class SparkleEffect : ParticleEffect
    {
        private static readonly Color gleam = ColorTranslator.FromHtml("#ffeaa0");
        protected override int Count => 46;

        protected override Particle Spawn(Size area, bool anywhere) => new Particle
        {
            X = Between(0, area.Width), Y = Between(0, area.Height), Life = Between(0.7f, 2f), Size = Rng.Next(3, 9) * 2
        };

        protected override void Draw(Graphics g, Particle p)
        {
            float light = (float)Math.Sin(Math.PI * Math.Min(1f, p.Age / p.Life));
            int arm = (int)(p.Size * light) / 2 * 2;
            Block(g, gleam, 0.8f * light, p.X - arm, p.Y, arm * 2 + 2, 2);
            Block(g, gleam, 0.8f * light, p.X, p.Y - arm, 2, arm * 2 + 2);
            Block(g, Color.White, light, p.X - 2, p.Y - 2, 6, 6);
        }
    }

    // small cards that tumble down
    public class CardRainEffect : ParticleEffect
    {
        protected override int Count => 30;

        protected override Particle Spawn(Size area, bool anywhere) => new Particle
        {
            X = Between(0, area.Width), Y = anywhere ? Between(0, area.Height) : -40, SpeedX = Between(-25, 25),
            SpeedY = Between(60, 130), Life = 20, Phase = Between(0, 1), Size = 28
        };

        protected override void Draw(Graphics g, Particle p)
        {
            float turn = Wave(p, 0.35f); // shows the face on one side and the back on the other
            int w = Math.Max(2, (int)(20 * Math.Abs(turn)) / 2 * 2);
            float x = p.X - w / 2f;
            Block(g, Pal.Ink, 1, x - 2, p.Y - 2, w + 4, p.Size + 4);
            Block(g, turn > 0 ? Pal.Cream : Pal.Red, 1, x, p.Y, w, p.Size);
            if (w < 12) return;
            if (turn > 0) Block(g, p.Phase < 0.5f ? Pal.Red : Pal.Ink, 1, p.X - 3, p.Y + 10, 6, 8);
            else Block(g, PixelAssets.Darken(Pal.Red, 0.4f), 1, x + 4, p.Y + 4, w - 8, p.Size - 8);
        }
    }

    // air bubbles, and now and then the fin of the shark
    public class SharkEffect : ParticleEffect
    {
        private static readonly Color foam = ColorTranslator.FromHtml("#82bfc0");
        private static readonly Color skin = ColorTranslator.FromHtml("#5d7886");
        private const int FinSize = 44;
        protected override int Count => 56;

        protected override Particle Spawn(Size area, bool anywhere)
        {
            if (Rng.Next(12) == 0)
                return new Particle { X = anywhere ? Between(0, area.Width) : -70, Y = Between(260, area.Height - 260), SpeedX = Between(60, 110), Life = 30, Phase = Between(0, 1), Size = FinSize };
            return new Particle
            {
                X = Between(0, area.Width), Y = anywhere ? Between(0, area.Height) : area.Height + 10,
                SpeedY = -Between(40, 110), Life = 25, Phase = Between(0, 1), Size = Rng.Next(2, 7) * 2
            };
        }

        protected override void Draw(Graphics g, Particle p)
        {
            if (p.Size == FinSize) { DrawFin(g, p); return; }
            float x = p.X + Wave(p, 0.5f) * 6;
            int s = p.Size;
            Block(g, foam, 0.8f, x + 2, p.Y, s - 2, 2);
            Block(g, foam, 0.8f, x + 2, p.Y + s, s - 2, 2);
            Block(g, foam, 0.8f, x, p.Y + 2, 2, s - 2);
            Block(g, foam, 0.8f, x + s, p.Y + 2, 2, s - 2);
            if (s > 6) Block(g, Color.White, 0.9f, x + 4, p.Y + 4, 2, 2);
        }

        // steps of blocks: steep at the front, long at the back, with foam at the bottom
        private static void DrawFin(Graphics g, Particle p)
        {
            float y = p.Y + Wave(p, 0.4f) * 5;
            for (int row = 0; row < FinSize / 4; row++)
            {
                int w = 6 + row * 4;
                Block(g, Pal.Ink, 1, p.X + 38 - row * 3 - 2, y + row * 4, w + 4, 4);
                Block(g, row < 2 ? foam : skin, 1, p.X + 38 - row * 3, y + row * 4, w, 4);
            }
            Block(g, foam, 0.9f, p.X - 8, y + FinSize, 72, 4);
            Block(g, Color.White, 0.8f, p.X + 4 + Wave(p, 1f) * 6, y + FinSize + 4, 36, 2);
        }
    }

    // stars that twinkle, and shooting stars
    public class NightEffect : ParticleEffect
    {
        private static readonly Color star = ColorTranslator.FromHtml("#ffd9a0");
        private const int ShootingSize = 60;
        protected override int Count => 80;

        protected override Particle Spawn(Size area, bool anywhere)
        {
            if (Rng.Next(14) == 0)
                return new Particle { X = Between(0, area.Width), Y = Between(-50, area.Height / 2f), SpeedX = 420, SpeedY = 210, Life = 1.4f, Size = ShootingSize };
            return new Particle
            {
                X = Between(0, area.Width), Y = Between(0, area.Height), Life = Between(3, 8), Phase = Between(0, 1), Size = Rng.Next(1, 3) * 2
            };
        }

        protected override void Draw(Graphics g, Particle p)
        {
            if (p.Size == ShootingSize)
            {
                for (int i = 0; i < 10; i++) // the tail
                    Block(g, i == 0 ? Color.White : star, Fade(p) * (1 - i / 10f), p.X - i * 8, p.Y - i * 4, i < 3 ? 6 : 4, i < 3 ? 4 : 2);
                return;
            }
            float light = Fade(p) * (0.6f + 0.4f * Wave(p, 0.8f));
            Block(g, p.Phase < 0.4f ? star : Color.White, light, p.X, p.Y, p.Size, p.Size);
        }
    }
}
