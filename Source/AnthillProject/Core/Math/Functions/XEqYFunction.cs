namespace AnthillProject.Core.Math.Functions;

public readonly struct XEqYFunction : IMathFunction{
    public double Calculate(double x) => x;

    public readonly double Min => double.MinValue;
    public readonly double Max => double.MaxValue;
}