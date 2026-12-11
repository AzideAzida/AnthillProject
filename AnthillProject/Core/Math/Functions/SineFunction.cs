namespace AnthillProject.Core.Math.Functions;

public readonly struct SineFunction : IMathFunction{
    public double Calculate(double x) =>
        MathF.Sin((float)x);

    public readonly double Min => -1;
    public readonly double Max =>  1;
}