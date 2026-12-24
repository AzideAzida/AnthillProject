namespace AnthillProject.Core.Math.Functions;

public sealed class ModFunction : IMathFunction{
    public double Right;

    //The returned value's sign will match x's.
    //Source: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/arithmetic-operators#floating-point-remainder
    public double Calculate(double x) => x % Right;

    public double Min => double.MinValue;
    public double Max => double.MaxValue;

    public ModFunction(double right = 1){
        Right = right;
    }
}
