namespace AnthillProject.Core.Math.Functions;

public readonly struct CosineFunction : IMathFunction{
    public double Calculate(double x) =>
        MathF.Cos((float)x);

    public readonly double Min => -1;
    public readonly double Max =>  1;
}