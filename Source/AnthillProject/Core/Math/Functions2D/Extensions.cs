using System.Numerics;

namespace AnthillProject.Core.Math.Functions2D;
public static class Extensions{
    public static double Calculate(this IMathFunction2D This, Vector2 vector) =>
        This.Calculate(vector.X, vector.Y);
    
}