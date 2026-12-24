namespace AnthillProject.Core.Math.Functions;

public readonly struct CeilingFunction : IMathFunction{
    public double Calculate(double x) => MathF.Ceiling((float)x);

    public readonly double Min => double.MinValue;
    public readonly double Max => double.MaxValue;
}