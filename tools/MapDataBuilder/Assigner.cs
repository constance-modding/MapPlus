namespace MapDataBuilder;

public static class Assigner
{
    public static LevelRect? FindContaining(IReadOnlyList<LevelRect> levels, double x, double y)
    {
        LevelRect? best = null;
        double bestScore = double.MaxValue;
        foreach (LevelRect level in levels)
        {
            if (!level.Contains(x, y))
            {
                continue;
            }
            double nx = (x - (level.X + level.W / 2)) / level.W;
            double ny = (y - (level.Y + level.H / 2)) / level.H;
            double score = nx * nx + ny * ny;
            if (score < bestScore)
            {
                bestScore = score;
                best = level;
            }
        }
        return best;
    }

    public static (LevelRect Level, double U, double V, bool Outside) Assign(IReadOnlyList<LevelRect> levels, double x, double y)
    {
        LevelRect? inside = FindContaining(levels, x, y);
        if (inside is not null)
        {
            return (inside, (x - inside.X) / inside.W, (y - inside.Y) / inside.H, false);
        }

        LevelRect nearest = levels[0];
        double bestDistance = double.MaxValue;
        foreach (LevelRect level in levels)
        {
            double dx = Math.Max(Math.Max(level.X - x, 0), x - level.Right);
            double dy = Math.Max(Math.Max(level.Y - y, 0), y - level.Top);
            double distance = dx * dx + dy * dy;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = level;
            }
        }
        double u = (x - nearest.X) / nearest.W;
        double v = (y - nearest.Y) / nearest.H;
        return (nearest, u, v, true);
    }
}
