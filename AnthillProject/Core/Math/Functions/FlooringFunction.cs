namespace AnthillProject.Core.Math.Functions;

public readonly struct FlooringFunction : IMathFunction{
    public double Calculate(double x) => MathF.Floor((float)x);

    public readonly double Min => double.MinValue;
    public readonly double Max => double.MaxValue;
}
