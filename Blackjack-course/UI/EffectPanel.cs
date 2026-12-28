using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Blackjack_course
{
    // the see-through panel with everything on the table. Special levels play their effects on it,
    // only on the felt between the controls
    public class EffectPanel : Panel
    {
        private const int WmPaint = 0x000F;
        private const uint RdwInvalidate = 0x0001, RdwNoChildren = 0x0040;
        private const float SurgeSpeed = 4f, SurgeSeconds = 0.9f;

        private readonly Timer timer = new Timer { Interval = 33 };
        private List<ParticleEffect> effects = new List<ParticleEffect>();
        private DateTime lastStep;
        private float surgeLeft;
        private bool ownPaint;

        // true while something lies over the table: the effects wait
        public Func<bool> IsCovered { get; set; } = () => false;

        public EffectPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint, true);
            timer.Tick += (s, e) => Step();
        }

        // the effects of the level, an empty list stops them
        public void Play(IEnumerable<ParticleEffect> levelEffects)
        {
            effects = levelEffects.ToList();
            // two effects together have a bit more particles than one
            foreach (ParticleEffect effect in effects) effect.Start(Size, effects.Count > 1 ? 0.65f : 1f);
            surgeLeft = 0;
            lastStep = DateTime.Now;
            timer.Enabled = effects.Count > 0;
            Invalidate();
        }

        // everything moves fast for a moment
        public void Surge() => surgeLeft = SurgeSeconds;

        private void Step()
        {
            DateTime now = DateTime.Now;
            float seconds = Math.Min(0.1f, (float)(now - lastStep).TotalSeconds); // no jump after a pause
            lastStep = now;
            if (!Visible || IsCovered()) return;

            // slows down again towards the end
            float speed = 1 + (SurgeSpeed - 1) * Math.Max(0, surgeLeft / SurgeSeconds);
            surgeLeft -= seconds;
            foreach (ParticleEffect effect in effects) effect.Step(seconds * speed);
            RepaintFelt();
        }

        // Invalidate() would also repaint every control on the table, that is about 10 times slower
        private void RepaintFelt()
        {
            if (IsHandleCreated) RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, RdwInvalidate | RdwNoChildren);
        }

        [DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr window, IntPtr rect, IntPtr region, uint flags);

        // see-through controls also paint this panel as their background. They must not get the
        // particles, those would stand still in there
        protected override void WndProc(ref Message m)
        {
            // Windows sends other messages in the middle of a paint, so only WM_PAINT may change this
            if (m.Msg == WmPaint) ownPaint = true;
            base.WndProc(ref m);
            if (m.Msg == WmPaint) ownPaint = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!ownPaint || effects.Count == 0) return;
            PixelAssets.PreparePixelGraphics(e.Graphics);
            foreach (ParticleEffect effect in effects) effect.Paint(e.Graphics);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
