namespace MapDataBuilder;

public readonly record struct Similarity(double Scale, double Tx, double Ty)
{
    public (double X, double Y) Apply(double x, double y) => (Scale * x + Tx, -Scale * y + Ty);
}
