namespace AnthillProject.Core.Math.Functions;

public readonly struct ZeroFunction : IMathFunction{
    public double Min => 0;

    public double Max => 0;

    public double Calculate(double x) => 0;
}