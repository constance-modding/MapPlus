namespace MapDataBuilder;

public sealed record FitResult(Similarity Transform, int AnchorHits, int AnchorTotal, int Inside, int Total);

public static class Fitter
{
    public static Similarity InitialGuess(IReadOnlyList<SiteMarker> markers, IReadOnlyList<LevelRect> levels)
    {
        double sx0 = markers.Min(m => m.X), sx1 = markers.Max(m => m.X);
        double sy0 = markers.Min(m => m.Y), sy1 = markers.Max(m => m.Y);
        double ux0 = levels.Min(l => l.X), ux1 = levels.Max(l => l.Right);
        double uy0 = levels.Min(l => l.Y), uy1 = levels.Max(l => l.Top);
        double scale = Math.Min((ux1 - ux0) / Math.Max(sx1 - sx0, 1e-9), (uy1 - uy0) / Math.Max(sy1 - sy0, 1e-9));
        double tx = (ux0 + ux1) / 2 - scale * (sx0 + sx1) / 2;
        double ty = (uy0 + uy1) / 2 + scale * (sy0 + sy1) / 2;
        return new Similarity(scale, tx, ty);
    }

    public static (int Anchors, int Inside) Score(Similarity t, IReadOnlyList<SiteMarker> markers, IReadOnlyList<LevelRect> levels, IReadOnlyDictionary<string, string> catalog)
    {
        int anchors = 0;
        int inside = 0;
        foreach (SiteMarker marker in markers)
        {
            (double x, double y) = t.Apply(marker.X, marker.Y);
            string? icon = catalog.TryGetValue(marker.CatId, out string? key) ? CategoryKeys.AnchorIcon(key) : null;
            bool found = false;
            foreach (LevelRect level in levels)
            {
                if (!level.Contains(x, y))
                {
                    continue;
                }
                found = true;
                if (icon is not null && level.HasAnchor(icon))
                {
                    anchors++;
                    break;
                }
            }
            if (found)
            {
                inside++;
            }
        }
        return (anchors, inside);
    }

    public static FitResult Fit(IReadOnlyList<SiteMarker> markers, IReadOnlyList<LevelRect> levels, IReadOnlyDictionary<string, string> catalog, int coarseSteps = 20)
    {
        Similarity init = InitialGuess(markers, levels);
        double width = levels.Max(l => l.Right) - levels.Min(l => l.X);
        double height = levels.Max(l => l.Top) - levels.Min(l => l.Y);

        Similarity best = init;
        long bestScore = Pack(Score(init, markers, levels, catalog));
        for (int si = -coarseSteps; si <= coarseSteps; si++)
        {
            double scale = init.Scale * (1 + 0.4 * si / coarseSteps);
            for (int xi = -coarseSteps; xi <= coarseSteps; xi++)
            {
                for (int yi = -coarseSteps; yi <= coarseSteps; yi++)
                {
                    Similarity candidate = new(scale, init.Tx + 0.3 * width * xi / coarseSteps, init.Ty + 0.3 * height * yi / coarseSteps);
                    long score = Pack(Score(candidate, markers, levels, catalog));
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = candidate;
                    }
                }
            }
        }

        double stepS = init.Scale * 0.4 / coarseSteps;
        double stepX = 0.3 * width / coarseSteps;
        double stepY = 0.3 * height / coarseSteps;
        for (int round = 0; round < 12; round++)
        {
            bool improved = true;
            while (improved)
            {
                improved = false;
                foreach (Similarity candidate in Neighbours(best, stepS, stepX, stepY))
                {
                    long score = Pack(Score(candidate, markers, levels, catalog));
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = candidate;
                        improved = true;
                    }
                }
            }
            stepS /= 2;
            stepX /= 2;
            stepY /= 2;
        }

        (int anchors, int inside) = Score(best, markers, levels, catalog);
        int anchorTotal = markers.Count(m => catalog.TryGetValue(m.CatId, out string? k) && CategoryKeys.AnchorIcon(k) is not null);
        return new FitResult(best, anchors, anchorTotal, inside, markers.Count);
    }

    private static IEnumerable<Similarity> Neighbours(Similarity t, double ds, double dx, double dy)
    {
        foreach (int sign in new[] { -1, 1 })
        {
            yield return t with { Scale = t.Scale + sign * ds };
            yield return t with { Tx = t.Tx + sign * dx };
            yield return t with { Ty = t.Ty + sign * dy };
        }
    }

    private static long Pack((int Anchors, int Inside) score) => score.Anchors * 1_000_000L + score.Inside;
}
