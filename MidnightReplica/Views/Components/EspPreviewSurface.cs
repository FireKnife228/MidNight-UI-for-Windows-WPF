using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using MidnightReplica.Core;
using MidnightReplica.Models;
using MidnightReplica.ViewModels;

namespace MidnightReplica.Views.Components;

/// <summary>
/// Draws the active ESP preview features over the clean base picture (312x345 reference space)
/// and lets the user drag an active element off the preview (or double-click it) to remove it.
/// </summary>
public sealed class EspPreviewSurface : FrameworkElement
{
    private const double PreviewWidth = 312;
    private const double PreviewHeight = 345;

    private static readonly Brush White = Solid(0xFF, 0xFF, 0xFF, 0xFF);
    private static readonly Brush Black = Solid(0xFF, 0x00, 0x00, 0x00);
    private static readonly Brush Shadow = Solid(0xFF, 0x04, 0x04, 0x05);
    private static readonly Brush EnemyRed = Solid(0xFF, 0xE4, 0x05, 0x05);
    private static readonly Brush Red = Solid(0xFF, 0xFF, 0x00, 0x00);
    private static readonly Brush Green = Solid(0xFF, 0x00, 0xFF, 0x00);
    private static readonly Brush Cyan = Solid(0xFF, 0x00, 0xB3, 0xFF);
    private static readonly Brush Accent = Solid(0xFF, 0x4A, 0xA6, 0xDA);
    private static readonly Brush AccentGlow = Solid(0x45, 0x4A, 0xA6, 0xDA);
    private static readonly Brush AccentSoft = Solid(0xAA, 0x4A, 0xA6, 0xDA);
    private static readonly Brush BackStroke = Solid(0x99, 0x00, 0x00, 0x00);
    private static readonly Brush DropTint = Solid(0x1E, 0x4A, 0xA6, 0xDA);

    private static readonly Pen DropHintPen = FrozenPen(Accent, 1.8, dashed: true);

    private static readonly Pen BoneBackPen = FrozenPen(BackStroke, 3.4);
    private static readonly Pen BonePen = FrozenPen(Accent, 1.5);
    private static readonly Pen HeadPen = FrozenPen(Accent, 1.5);
    private static readonly Pen GlowWidePen = FrozenPen(AccentGlow, 6.0);
    private static readonly Pen GlowThinPen = FrozenPen(AccentSoft, 1.4);
    private static readonly Pen SnapBackPen = FrozenPen(BackStroke, 3.2);
    private static readonly Pen SnapPen = FrozenPen(SnapBrush(), 1.6);
    private static readonly Pen TrajectoryBackPen = FrozenPen(BackStroke, 3.2);
    private static readonly Pen TrajectoryPen = FrozenPen(Accent, 1.7, dashed: true);

    private static readonly Geometry WeaponGeometry = Geometry.Parse(
        "M1,9.5 H7 L9.5,7 H37 L39.5,8.8 H63 V11 H40.5 L38.5,12 H34.5 L33.5,14 H30.5 L31.5,12 H25 " +
        "L21,21 H15.5 L19,12 H13.5 L10.5,17 H6.5 L9.5,11 H1 Z M24,5 H30 V6.6 H24 Z");
    private static readonly Geometry TrajectoryGeometry = BuildTrajectory();

    private static readonly (string Id, string Text)[] EnemyFlags =
    {
        ("flags", "FLASHED"), ("flags", "SCOPED"), ("flags", "DEFUSING"), ("flags", "PLANTING"), ("flags", "KITS")
    };

    private static readonly (double X, double Y)[] EnemyBones =
    {
        (153, 100), (153, 128), (153, 176),              // spine: neck, chest, pelvis
        (131, 125), (183, 124),                          // shoulders
        (111, 151), (140, 149),                          // left arm: elbow, hand
        (197, 148), (186, 171),                          // right arm: elbow, hand
        (139, 229), (136, 288),                          // left leg: knee, foot
        (172, 229), (176, 286)                           // right leg: knee, foot
    };

    private static readonly (double X, double Y)[] TeammateBones =
    {
        (153, 104), (153, 137), (153, 180),
        (131, 130), (178, 130),
        (117, 163), (127, 188),
        (191, 163), (186, 190),
        (138, 232), (131, 281),
        (169, 232), (167, 281)
    };

    public static readonly DependencyProperty PreviewProperty = DependencyProperty.Register(
        nameof(Preview), typeof(PreviewViewModel), typeof(EspPreviewSurface),
        new PropertyMetadata(null, OnPreviewPropertyChanged));

    private Point _pressPoint;
    private string? _pressedFeature;
    private bool _showDropHint;
    private double _pixelsPerDip = 1.0;

    public EspPreviewSurface()
    {
        Width = 312;
        Height = 345;
        Focusable = false;
        SnapsToDevicePixels = true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
        TextOptions.SetTextRenderingMode(this, TextRenderingMode.Grayscale);
    }

    public PreviewViewModel? Preview
    {
        get => (PreviewViewModel?)GetValue(PreviewProperty);
        set => SetValue(PreviewProperty, value);
    }

    /// <summary>Shows the accent drop frame while a compatible drag hovers the preview.</summary>
    public bool ShowDropHint
    {
        get => _showDropHint;
        set
        {
            if (_showDropHint == value)
            {
                return;
            }

            _showDropHint = value;
            InvalidateVisual();
        }
    }

    private static void OnPreviewPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var surface = (EspPreviewSurface)d;
        if (e.OldValue is PreviewViewModel oldPreview)
        {
            oldPreview.Changed -= surface.OnPreviewDataChanged;
        }

        if (e.NewValue is PreviewViewModel newPreview)
        {
            newPreview.Changed += surface.OnPreviewDataChanged;
        }

        surface.ShowDropHint = false;
        surface.InvalidateVisual();
    }

    private void OnPreviewDataChanged() => InvalidateVisual();

    // ------------------------------------------------------------------ Rendering

    protected override Size MeasureOverride(Size availableSize) => new(PreviewWidth, PreviewHeight);

    protected override void OnRender(DrawingContext dc)
    {
        _pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        // Transparent hit-test surface so pointer and drag events arrive over the whole preview.
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, PreviewWidth, PreviewHeight));

        var preview = Preview;
        if (preview is not null)
        {
            dc.DrawImage(preview.Image, new Rect(0, 0, PreviewWidth, PreviewHeight));
            var active = preview.Features.Where(f => f.IsActive).Select(f => f.Id).ToHashSet(StringComparer.Ordinal);
            if (active.Count > 0)
            {
                var has = (string id) => active.Contains(id);
                switch (preview.Mode)
                {
                    case PreviewMode.Enemies:
                        DrawEnemies(dc, has);
                        break;
                    case PreviewMode.Teammates:
                        DrawTeammates(dc, has);
                        break;
                    case PreviewMode.Items:
                        DrawItems(dc, has);
                        break;
                    case PreviewMode.Projectile:
                        DrawProjectile(dc, has);
                        break;
                }
            }
        }

        if (_showDropHint)
        {
            DrawDropHint(dc);
        }
    }

    private static void DrawDropHint(DrawingContext dc)
    {
        var area = new Rect(1.5, 1.5, PreviewWidth - 3, PreviewHeight - 3);
        dc.DrawRoundedRectangle(DropTint, DropHintPen, area, 6, 6);
    }

    private void DrawEnemies(DrawingContext dc, Func<string, bool> has)
    {
        if (has("snap"))
        {
            DrawSnap(dc, new Point(156, 338), new Point(153, 120));
        }

        if (has("glow"))
        {
            DrawGlow(dc, 99, 58, 104, 245, 10);
        }

        if (has("box"))
        {
            DrawFrame(dc, Accent, 83, 60, 137, 240);
        }

        if (has("health"))
        {
            // Black health track with a cyan fill at 50 HP and the numeric value.
            Fill(dc, Shadow, 83, 60, 4, 240);
            Fill(dc, Cyan, 84, 181, 2, 118);
            DrawTextRight(dc, "50", 91, 181, 8.0, White, FontWeights.SemiBold);
        }

        if (has("ammo"))
        {
            Fill(dc, Shadow, 88, 301, 132, 4);
            Fill(dc, White, 89, 302, 42, 2);
        }

        if (has("weapon"))
        {
            DrawWeaponIcon(dc, 137, 308, 34, 9);
        }

        if (has("name"))
        {
            DrawTextCentered(dc, "MIDNIGHT.IM", 153.5, 57, 11.0, White, FontWeights.SemiBold);
        }

        if (has("flags"))
        {
            DrawTextLeft(dc, "BOMB", 60, 66, 7.4, EnemyRed, FontWeights.Bold);
            var y = 67.0;
            foreach (var (_, text) in EnemyFlags)
            {
                DrawTextLeft(dc, text, 222, y, 7.0, White, FontWeights.Bold);
                y += 12;
            }
        }

        if (has("skeleton"))
        {
            DrawSkeleton(dc, EnemyBones, new Point(153, 84), 9, 10);
        }
    }

    private void DrawTeammates(DrawingContext dc, Func<string, bool> has)
    {
        if (has("snap"))
        {
            DrawSnap(dc, new Point(156, 338), new Point(153, 132));
        }

        if (has("glow"))
        {
            DrawGlow(dc, 100, 64, 105, 231, 10);
        }

        if (has("box"))
        {
            // 1 px red frame with the dark outline seen in the reference.
            DrawFrame(dc, Shadow, 88, 60, 132, 240);
            Fill(dc, Red, 89, 61, 130, 1);
            Fill(dc, Red, 89, 298, 130, 1);
            Fill(dc, Red, 89, 61, 1, 238);
            Fill(dc, Red, 218, 61, 1, 238);
        }

        if (has("health"))
        {
            Fill(dc, Shadow, 83, 60, 4, 240);
            Fill(dc, Green, 84, 181, 2, 118);
        }

        if (has("ammo"))
        {
            Fill(dc, Shadow, 88, 301, 132, 4);
            Fill(dc, Green, 89, 302, 42, 2);
        }

        if (has("weapon"))
        {
            DrawTextCentered(dc, "Ak47", 153.5, 316, 9.8, White, FontWeights.SemiBold);
            DrawWeaponIcon(dc, 137, 324, 34, 9);
        }

        if (has("name"))
        {
            DrawTextCentered(dc, "Midnight.im", 153.5, 57, 11.4, White, FontWeights.SemiBold);
        }

        if (has("flags"))
        {
            string[] lines = { "Flashed", "Scoped", "Defusing", "Planting", "Bomb", "Kits", "69 m", "1337 $" };
            var y = 67.0;
            foreach (var line in lines)
            {
                DrawTextLeft(dc, line, 222, y, 7.0, White, FontWeights.Bold);
                y += 12;
            }
        }

        if (has("skeleton"))
        {
            DrawSkeleton(dc, TeammateBones, new Point(153, 88), 9, 10);
        }
    }

    private void DrawItems(DrawingContext dc, Func<string, bool> has)
    {
        if (has("glow"))
        {
            DrawGlow(dc, 74, 128, 158, 92, 10);
        }

        if (has("box"))
        {
            DrawFrame(dc, Accent, 78, 132, 151, 83);
        }

        if (has("name"))
        {
            DrawTextCentered(dc, "AK-47", 156, 129, 11.4, White, FontWeights.SemiBold);
        }

        if (has("distance"))
        {
            DrawTextLeft(dc, "8 m", 232, 130, 7.0, White, FontWeights.Bold);
        }

        if (has("ammo"))
        {
            Fill(dc, Shadow, 83, 217, 140, 4);
            Fill(dc, Accent, 84, 218, 84, 2);
        }

        if (has("price"))
        {
            DrawTextCentered(dc, "$ 2700", 156, 254, 9.6, White, FontWeights.SemiBold);
        }

        if (has("icon"))
        {
            DrawWeaponIcon(dc, 137, 233, 34, 9);
        }
    }

    private void DrawProjectile(DrawingContext dc, Func<string, bool> has)
    {
        if (has("traj"))
        {
            dc.DrawGeometry(null, TrajectoryBackPen, TrajectoryGeometry);
            dc.DrawGeometry(null, TrajectoryPen, TrajectoryGeometry);
            dc.DrawEllipse(AccentGlow, null, new Point(158, 132), 5.2, 5.2);
            dc.DrawEllipse(Accent, null, new Point(158, 132), 2.4, 2.4);
            dc.DrawEllipse(Accent, null, new Point(22, 332), 1.7, 1.7);
        }

        if (has("glow"))
        {
            DrawGlow(dc, 134, 114, 54, 106, 10);
        }

        if (has("box"))
        {
            DrawFrame(dc, Shadow, 81, 100, 146, 146);
            DrawFrame(dc, White, 82, 101, 144, 144);
        }

        if (has("icon"))
        {
            // Tiny flashbang glyph with a 1 px shadow.
            Fill(dc, Black, 153, 250, 4, 2);
            Fill(dc, Black, 154, 252, 3, 8);
            Fill(dc, White, 152, 249, 4, 2);
            Fill(dc, White, 153, 251, 3, 8);
        }

        if (has("name"))
        {
            DrawTextCentered(dc, "Flashbang", 153, 97, 11.4, White, FontWeights.SemiBold);
        }

        if (has("distance"))
        {
            DrawTextLeft(dc, "69 m", 229, 107, 7.2, White, FontWeights.Bold);
        }

        if (has("timer"))
        {
            DrawTextLeft(dc, "2.4 s", 229, 119, 7.2, Accent, FontWeights.Bold);
        }
    }

    // ------------------------------------------------------------------ Drawing helpers

    private static void Fill(DrawingContext dc, Brush brush, double x, double y, double width, double height) =>
        dc.DrawRectangle(brush, null, new Rect(x, y, width, height));

    private static void DrawFrame(DrawingContext dc, Brush brush, double x, double y, double width, double height)
    {
        Fill(dc, brush, x, y, width, 1);
        Fill(dc, brush, x, y + height - 1, width, 1);
        Fill(dc, brush, x, y, 1, height);
        Fill(dc, brush, x + width - 1, y, 1, height);
    }

    private static void DrawGlow(DrawingContext dc, double x, double y, double width, double height, double radius)
    {
        var rect = new Rect(x, y, width, height);
        dc.DrawRoundedRectangle(null, GlowWidePen, rect, radius, radius);
        dc.DrawRoundedRectangle(null, GlowThinPen, rect, radius, radius);
    }

    private void DrawSnap(DrawingContext dc, Point from, Point to)
    {
        dc.DrawLine(SnapBackPen, from, to);
        dc.DrawLine(SnapPen, from, to);
        dc.DrawEllipse(Accent, null, to, 1.9, 1.9);
    }

    private static void DrawSkeleton(DrawingContext dc, (double X, double Y)[] p, Point head, double headRx, double headRy)
    {
        // p: 0 neck, 1 chest, 2 pelvis, 3/4 shoulders, 5/6 left elbow/hand, 7/8 right elbow/hand, 9/10 left knee/foot, 11/12 right knee/foot
        var segments = new (int A, int B)[]
        {
            (0, 1), (1, 2), (3, 4), (3, 5), (5, 6), (4, 7), (7, 8), (2, 9), (9, 10), (2, 11), (11, 12)
        };

        foreach (var pen in new[] { BoneBackPen, BonePen })
        {
            foreach (var (a, b) in segments)
            {
                dc.DrawLine(pen, new Point(p[a].X, p[a].Y), new Point(p[b].X, p[b].Y));
            }

            dc.DrawEllipse(null, pen, head, headRx, headRy);
        }

        foreach (var index in new[] { 1, 2, 3, 4, 5, 7, 9, 11 })
        {
            dc.DrawEllipse(Accent, null, new Point(p[index].X, p[index].Y), 1.6, 1.6);
        }
    }

    private static void DrawWeaponIcon(DrawingContext dc, double x, double y, double width, double height)
    {
        var bounds = WeaponGeometry.Bounds;
        var sx = width / bounds.Width;
        var sy = height / bounds.Height;

        dc.PushTransform(new MatrixTransform(sx, 0, 0, sy, x - bounds.X * sx + 1, y - bounds.Y * sy + 1));
        dc.DrawGeometry(Shadow, null, WeaponGeometry);
        dc.Pop();

        dc.PushTransform(new MatrixTransform(sx, 0, 0, sy, x - bounds.X * sx, y - bounds.Y * sy));
        dc.DrawGeometry(White, null, WeaponGeometry);
        dc.Pop();
    }

    private FormattedText MakeText(string text, double size, Brush brush, FontWeight weight)
    {
        var family = Application.Current?.TryFindResource("FontPrimary") as FontFamily ?? new FontFamily("Bahnschrift, Segoe UI");
        return new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            new Typeface(family, FontStyles.Normal, weight, FontStretches.Normal), size, brush, _pixelsPerDip);
    }

    private void DrawTextLeft(DrawingContext dc, string text, double x, double baseline, double size, Brush brush, FontWeight weight)
    {
        var ft = MakeText(text, size, brush, weight);
        var originY = baseline - ft.Baseline;
        var shadow = MakeText(text, size, Black, weight);
        dc.DrawText(shadow, new Point(x + 1, originY + 1));
        dc.DrawText(ft, new Point(x, originY));
    }

    private void DrawTextRight(DrawingContext dc, string text, double rightX, double baseline, double size, Brush brush, FontWeight weight)
    {
        var ft = MakeText(text, size, brush, weight);
        DrawTextLeft(dc, text, rightX - ft.Width, baseline, size, brush, weight);
    }

    private void DrawTextCentered(DrawingContext dc, string text, double centerX, double baseline, double size, Brush brush, FontWeight weight)
    {
        var ft = MakeText(text, size, brush, weight);
        DrawTextLeft(dc, text, centerX - ft.Width / 2, baseline, size, brush, weight);
    }

    // ------------------------------------------------------------------ Drag-out / hit testing

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        var preview = Preview;
        if (preview is null)
        {
            return;
        }

        var feature = HitFeature(preview, e.GetPosition(this));
        if (feature is null)
        {
            return;
        }

        if (e.ClickCount == 2)
        {
            preview.Deactivate(feature);
            _pressedFeature = null;
            e.Handled = true;
            return;
        }

        _pressPoint = e.GetPosition(this);
        _pressedFeature = feature;
        CaptureMouse();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var preview = Preview;
        if (preview is null || _pressedFeature is null || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        var position = e.GetPosition(this);
        if (Math.Abs(position.X - _pressPoint.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(position.Y - _pressPoint.Y) < SystemParameters.MinimumVerticalDragDistance)
        {
            return;
        }

        var feature = _pressedFeature;
        _pressedFeature = null;
        ReleaseMouseCapture();
        var data = new DataObject(PreviewDrag.MoveFeatureFormat, feature);
        var result = DragDrop.DoDragDrop(this, data, DragDropEffects.Move);
        if (result == DragDropEffects.None)
        {
            // Dropped outside the preview: remove the feature once the drag completes.
            preview.Deactivate(feature);
        }
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);
        _pressedFeature = null;
        if (IsMouseCaptured)
        {
            ReleaseMouseCapture();
        }
    }

    private static string? HitFeature(PreviewViewModel vm, Point p)
    {
        var active = vm.Features.Where(f => f.IsActive).Select(f => f.Id).ToHashSet(StringComparer.Ordinal);
        bool Has(string id) => active.Contains(id);
        bool In(double x, double y, double w, double h) => p.X >= x && p.X <= x + w && p.Y >= y && p.Y <= y + h;
        bool Frame(double x, double y, double w, double h, double tol) =>
            In(x, y, w, h) && !In(x + tol, y + tol, w - 2 * tol, h - 2 * tol);

        switch (vm.Mode)
        {
            case PreviewMode.Enemies:
                if (Has("name") && In(110, 44, 90, 18)) return "name";
                if (Has("health") && In(74, 58, 26, 248)) return "health";
                if (Has("flags") && (In(52, 56, 32, 16) || In(216, 56, 50, 64))) return "flags";
                if (Has("ammo") && In(84, 298, 140, 10)) return "ammo";
                if (Has("weapon") && In(130, 304, 46, 18)) return "weapon";
                if (Has("box") && Frame(83, 60, 137, 240, 4)) return "box";
                if (Has("skeleton") && (In(103, 66, 102, 228) || InCircle(p, 153, 84, 12))) return "skeleton";
                if (Has("snap") && DistanceToSegment(p, new Point(156, 338), new Point(153, 120)) <= 6) return "snap";
                if (Has("glow") && Frame(99, 58, 104, 245, 6)) return "glow";
                break;

            case PreviewMode.Teammates:
                if (Has("name") && In(120, 44, 78, 18)) return "name";
                if (Has("flags") && In(216, 56, 52, 100)) return "flags";
                if (Has("health") && In(74, 58, 26, 250)) return "health";
                if (Has("ammo") && In(84, 298, 140, 10)) return "ammo";
                if (Has("weapon") && In(130, 304, 46, 33)) return "weapon";
                if (Has("box") && Frame(88, 60, 132, 240, 4)) return "box";
                if (Has("skeleton") && (In(104, 70, 100, 220) || InCircle(p, 153, 88, 12))) return "skeleton";
                if (Has("snap") && DistanceToSegment(p, new Point(156, 338), new Point(153, 132)) <= 6) return "snap";
                if (Has("glow") && Frame(100, 64, 105, 231, 6)) return "glow";
                break;

            case PreviewMode.Items:
                if (Has("icon") && In(132, 229, 42, 17)) return "icon";
                if (Has("name") && In(110, 116, 92, 18)) return "name";
                if (Has("distance") && In(228, 118, 28, 14)) return "distance";
                if (Has("box") && Frame(78, 132, 151, 83, 4)) return "box";
                if (Has("ammo") && In(80, 214, 146, 8)) return "ammo";
                if (Has("price") && In(110, 241, 92, 18)) return "price";
                if (Has("glow") && Frame(74, 128, 158, 92, 6)) return "glow";
                break;

            case PreviewMode.Projectile:
                if (Has("name") && In(118, 84, 70, 18)) return "name";
                if (Has("box") && Frame(81, 100, 146, 146, 4)) return "box";
                if (Has("distance") && In(226, 98, 34, 14)) return "distance";
                if (Has("timer") && In(226, 110, 34, 14)) return "timer";
                if (Has("icon") && In(146, 246, 16, 18)) return "icon";
                if (Has("traj") && IsNearTrajectory(p)) return "traj";
                if (Has("glow") && Frame(134, 114, 54, 106, 6)) return "glow";
                break;
        }

        return null;
    }

    private static bool InCircle(Point p, double cx, double cy, double r)
    {
        var dx = p.X - cx;
        var dy = p.Y - cy;
        return dx * dx + dy * dy <= r * r;
    }

    private static double DistanceToSegment(Point p, Point a, Point b)
    {
        var vx = b.X - a.X;
        var vy = b.Y - a.Y;
        var len2 = vx * vx + vy * vy;
        if (len2 <= 0)
        {
            return Math.Sqrt((p.X - a.X) * (p.X - a.X) + (p.Y - a.Y) * (p.Y - a.Y));
        }

        var t = Math.Clamp(((p.X - a.X) * vx + (p.Y - a.Y) * vy) / len2, 0, 1);
        var px = a.X + t * vx;
        var py = a.Y + t * vy;
        return Math.Sqrt((p.X - px) * (p.X - px) + (p.Y - py) * (p.Y - py));
    }

    private static bool IsNearTrajectory(Point p)
    {
        Point previous = new(22, 332);
        for (var i = 1; i <= 24; i++)
        {
            var t = i / 24.0;
            var current = TrajectoryPoint(t);
            if (DistanceToSegment(p, previous, current) <= 6)
            {
                return true;
            }

            previous = current;
        }

        return false;
    }

    private static Point TrajectoryPoint(double t)
    {
        var u = 1 - t;
        var x = u * u * u * 22 + 3 * u * u * t * 92 + 3 * u * t * t * 130 + t * t * t * 158;
        var y = u * u * u * 332 + 3 * u * u * t * 286 + 3 * u * t * t * 218 + t * t * t * 132;
        return new Point(x, y);
    }

    private static Geometry BuildTrajectory()
    {
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(new Point(22, 332), false, false);
            ctx.BezierTo(new Point(92, 286), new Point(130, 218), new Point(158, 132), true, true);
        }

        geometry.Freeze();
        return geometry;
    }

    // ------------------------------------------------------------------ Brushes and pens

    private static SolidColorBrush Solid(byte a, byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromArgb(a, r, g, b));
        brush.Freeze();
        return brush;
    }

    private static Pen FrozenPen(Brush brush, double thickness, bool dashed = false)
    {
        var pen = new Pen(brush, thickness)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        };
        if (dashed)
        {
            pen.DashStyle = new DashStyle(new double[] { 2.2, 1.8 }, 0);
            pen.DashCap = PenLineCap.Round;
        }

        pen.Freeze();
        return pen;
    }

    private static Brush SnapBrush()
    {
        var brush = new LinearGradientBrush
        {
            MappingMode = BrushMappingMode.Absolute,
            StartPoint = new Point(156, 340),
            EndPoint = new Point(156, 116)
        };
        brush.GradientStops.Add(new GradientStop(Color.FromArgb(0xF0, 0x4A, 0xA6, 0xDA), 0));
        brush.GradientStops.Add(new GradientStop(Color.FromArgb(0x40, 0x4A, 0xA6, 0xDA), 1));
        brush.Freeze();
        return brush;
    }
}
