namespace AnthillProject.Core.Math.Functions;

public sealed class RightXModFunction : IMathFunction{
    public double Left;

    //The returned value's sign will match x's.
    //If x is greater, equal, or lesser than Left, it will return Left.
    //If it isn't, it will return a value that I can only describe as psychedelic.
    //If you wanna know what I mean by that, you can try putting mod(5, x) into a graphic calculator and see for yourself.
    public double Calculate(double x) => Left % x;

    public double Min => double.MinValue;
    public double Max => Left;

    public RightXModFunction(double left = 1){
        Left = left;
    }
}