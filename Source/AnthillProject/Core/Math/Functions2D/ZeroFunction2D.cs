namespace AnthillProject.Core.Math.Functions2D;

public readonly struct ZeroFunction2D : IMathFunction2D{
    public double Min => 0;

    public double Max => 0;

    public double Calculate(double x, double y) => 0;
}