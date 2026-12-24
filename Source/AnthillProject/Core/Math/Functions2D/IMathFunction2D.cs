namespace AnthillProject.Core.Math.Functions2D;

public interface IMathFunction2D{
    double Calculate(double x, double y);

    //Min and Max define the smallest and largest number that Calculate will return, respectively. Inclusive.
    double Min{get;}
    double Max{get;}
}