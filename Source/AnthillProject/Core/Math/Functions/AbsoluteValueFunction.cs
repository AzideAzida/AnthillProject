namespace AnthillProject.Core.Math.Functions;

public readonly struct AbsoluteValueFunction : IMathFunction{
    public double Calculate(double x) =>
        MathF.Abs((float)x);

    public readonly double Min => 0;
    public readonly double Max => double.MaxValue;
}
