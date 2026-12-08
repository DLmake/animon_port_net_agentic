namespace Animon.Controls;

static class Plastic {
    // Seeded, so the wear stays in the same place on every redraw
    public static void Wear(ICanvas c, RectF r, int seed, int scratches) {
        var rng = new Random(seed);
        float X() => r.X + rng.NextSingle() * r.Width;
        float Y() => r.Y + rng.NextSingle() * r.Height;

        int grains = (int)(r.Width * r.Height / 70);
        for (int i = 0; i < grains; i++) {
            c.FillColor = i % 2 == 0 ? Colors.White.WithAlpha(0.09f) : Colors.Black.WithAlpha(0.10f);
            c.FillRectangle(X(), Y(), 1.1f, 1.1f);
        }

        c.StrokeLineCap = LineCap.Round;
        for (int i = 0; i < scratches; i++) {
            float x = X(), y = Y();
            float length = i % 9 == 0 ? 40 + rng.NextSingle() * 50 : 4 + rng.NextSingle() * 20;
            float angle = -0.9f + rng.NextSingle() * 0.7f;
            float x2 = x + MathF.Cos(angle) * length, y2 = y + MathF.Sin(angle) * length;
            c.StrokeSize = 0.7f;
            c.StrokeColor = Colors.Black.WithAlpha(0.16f);
            c.DrawLine(x, y + 0.8f, x2, y2 + 0.8f);
            c.StrokeColor = Colors.White.WithAlpha(0.12f + rng.NextSingle() * 0.22f);
            c.DrawLine(x, y, x2, y2);
        }
    }

    // A raised moulded part: drop shadow, gradient, wear and a lit top-left edge
    public static void Raised(ICanvas c, PathF path, RectF bounds, Color light, Color dark,
                              int seed, int scratches, float lift = 5) {
        c.SaveState();
        c.SetShadow(new SizeF(0, lift), lift * 1.8f, Colors.Black.WithAlpha(0.55f));
        c.FillColor = dark;
        c.FillPath(path);
        c.RestoreState();

        c.SaveState();
        c.ClipPath(path);
        Gradient(c, bounds, light, dark);
        c.FillRectangle(bounds);
        c.RestoreState();

        c.SaveState();
        c.ClipPath(path);
        Wear(c, bounds, seed, scratches);
        // the clip keeps only the inner half of each offset stroke, which reads as a bevel
        c.StrokeSize = 4;
        c.StrokeColor = Colors.White.WithAlpha(0.45f);
        c.Translate(1, 1.5f);
        c.DrawPath(path);
        c.StrokeColor = Colors.Black.WithAlpha(0.35f);
        c.Translate(-2, -3);
        c.DrawPath(path);
        c.RestoreState();

        c.StrokeSize = 1.2f;
        c.StrokeColor = Colors.Black.WithAlpha(0.55f);
        c.DrawPath(path);
    }

    public static void Gradient(ICanvas c, RectF r, Color from, Color to) =>
        c.SetFillPaint(new LinearGradientPaint {
            StartColor = from, EndColor = to,
            StartPoint = new Point(0, 0), EndPoint = new Point(0.6, 1)
        }, r);

    public static void Dome(ICanvas c, float x, float y, float radius, Color color) {
        c.SaveState();
        c.SetShadow(new SizeF(0, 2), 4, Colors.Black.WithAlpha(0.5f));
        c.FillColor = color;
        c.FillCircle(x, y, radius);
        c.RestoreState();
        c.FillColor = Colors.White.WithAlpha(0.5f);
        c.FillCircle(x - radius * 0.3f, y - radius * 0.35f, radius * 0.3f);
        c.StrokeSize = 1;
        c.StrokeColor = Colors.Black.WithAlpha(0.6f);
        c.DrawCircle(x, y, radius);
    }

    public static void Screw(ICanvas c, float x, float y) {
        Dome(c, x, y, 4, Color.FromArgb("#9A9CA1"));
        c.StrokeSize = 1.2f;
        c.StrokeColor = Color.FromArgb("#3A3C40");
        c.DrawLine(x - 2.5f, y + 1.5f, x + 2.5f, y - 1.5f);
    }
}

// Red body behind everything
public class BodyDrawable : IDrawable {
    public void Draw(ICanvas c, RectF r) {
        c.SaveState();
        // same red at both ends so it meets the system-bar strips without a seam
        var edge = Color.FromArgb("#C20827");
        c.SetFillPaint(new LinearGradientPaint {
            StartPoint = new Point(0, 0), EndPoint = new Point(0, 1),
            GradientStops = [new(0, edge), new(0.35f, Color.FromArgb("#DB0C30")), new(1, edge)]
        }, r);
        c.FillRectangle(r);
        c.RestoreState();
        Plastic.Wear(c, r, 7, 110);

        // shaded sides, like a rounded casing
        for (int i = 0; i < 10; i++) {
            c.FillColor = Colors.Black.WithAlpha(0.045f);
            c.FillRectangle(r.X, r.Y, 10 - i, r.Height);
            c.FillRectangle(r.Right - (10 - i), r.Y, 10 - i, r.Height);
        }
    }
}

// L-shaped lid with the Pokédex diagonal step
public class TopLidDrawable : IDrawable {
    const float Bar = 62, Tab = 108, TabBottom = 148, Slant = 26, R = 18;

    public void Draw(ICanvas c, RectF r) {
        float left = 6, top = 4, right = r.Right - 6;
        var p = new PathF();
        p.MoveTo(left + R, top);
        p.LineTo(right - R, top);
        p.QuadTo(right, top, right, top + R);
        p.LineTo(right, Bar - R);
        p.QuadTo(right, Bar, right - R, Bar);
        p.LineTo(Tab + Slant, Bar);
        p.LineTo(Tab, Bar + Slant);
        p.LineTo(Tab, TabBottom - R);
        p.QuadTo(Tab, TabBottom, Tab - R, TabBottom);
        p.LineTo(left + R, TabBottom);
        p.QuadTo(left, TabBottom, left, TabBottom - R);
        p.LineTo(left, top + R);
        p.QuadTo(left, top, left + R, top);
        p.Close();

        Plastic.Raised(c, p, new RectF(left, top, right - left, TabBottom - top),
            Color.FromArgb("#F4244A"), Color.FromArgb("#BC0827"), 21, 45);
        Plastic.Screw(c, right - 12, top + 12);
        Plastic.Screw(c, left + 10, TabBottom - 11);
    }
}

// Raised grey housing around the screen
public class BezelDrawable : IDrawable {
    public const float Side = 14, Top = 24, Bottom = 40;

    public void Draw(ICanvas c, RectF r) {
        float l = 1, t = 1, rt = r.Right - 1, b = r.Bottom - 7, radius = 14, cut = 26;
        var p = new PathF();
        p.MoveTo(l + radius, t);
        p.LineTo(rt - radius, t);
        p.QuadTo(rt, t, rt, t + radius);
        p.LineTo(rt, b - radius);
        p.QuadTo(rt, b, rt - radius, b);
        p.LineTo(l + cut, b);
        p.LineTo(l, b - cut);
        p.LineTo(l, t + radius);
        p.QuadTo(l, t, l + radius, t);
        p.Close();

        Plastic.Raised(c, p, new RectF(l, t, rt - l, b - t),
            Color.FromArgb("#F2F2F4"), Color.FromArgb("#B4B6BC"), 5, 50, 6);

        // sunken lip the screen sits in
        c.FillColor = Color.FromArgb("#2A2C31");
        c.FillRoundedRectangle(Side - 5, Top - 5, r.Width - 2 * Side + 10, r.Height - Top - Bottom + 10, 12);

        Plastic.Dome(c, r.Center.X - 14, 10, 3.5f, Color.FromArgb("#DC0A2D"));
        Plastic.Dome(c, r.Center.X + 14, 10, 3.5f, Color.FromArgb("#DC0A2D"));
        Plastic.Dome(c, 44, b - 15, 9, Color.FromArgb("#DC0A2D"));

        c.StrokeSize = 2;
        for (int i = 0; i < 4; i++) {
            float y = b - 25 + i * 6;
            c.StrokeColor = Color.FromArgb("#54565C");
            c.DrawLine(rt - 54, y, rt - 16, y);
            c.StrokeColor = Colors.White.WithAlpha(0.7f);
            c.DrawLine(rt - 54, y + 1.8f, rt - 16, y + 1.8f);
        }
    }
}

public class DpadDrawable : IDrawable {
    public void Draw(ICanvas c, RectF r) {
        float cell = (r.Width - 8) / 3, o = 4, k = 6;
        float a = o + cell, b = o + 2 * cell, end = o + 3 * cell;
        var p = new PathF();
        p.MoveTo(a + k, o);
        p.LineTo(b - k, o);   p.QuadTo(b, o, b, o + k);
        p.LineTo(b, a);       p.LineTo(end - k, a);
        p.QuadTo(end, a, end, a + k);
        p.LineTo(end, b - k); p.QuadTo(end, b, end - k, b);
        p.LineTo(b, b);       p.LineTo(b, end - k);
        p.QuadTo(b, end, b - k, end);
        p.LineTo(a + k, end); p.QuadTo(a, end, a, end - k);
        p.LineTo(a, b);       p.LineTo(o + k, b);
        p.QuadTo(o, b, o, b - k);
        p.LineTo(o, a + k);   p.QuadTo(o, a, o + k, a);
        p.LineTo(a, a);       p.LineTo(a, o + k);
        p.QuadTo(a, o, a + k, o);
        p.Close();

        Plastic.Raised(c, p, new RectF(o, o, end - o, end - o),
            Color.FromArgb("#3C4A4A"), Color.FromArgb("#101818"), 11, 10, 4);

        float mid = r.Width / 2;
        c.FillColor = Colors.Black.WithAlpha(0.45f);
        c.FillCircle(mid, mid, cell * 0.24f);
        c.StrokeSize = 1;
        c.StrokeColor = Colors.White.WithAlpha(0.25f);
        c.DrawCircle(mid, mid + 0.8f, cell * 0.24f);
    }
}
