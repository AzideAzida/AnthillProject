namespace AnthillProject.Core.Math.Functions;

//Gee, it's like that AdderInterface java meme all over again, huh?
public interface IMathFunction{
    double Calculate(double x);

    //Min and Max define the smallest and largest number that Calculate will return, respectively. Inclusive.
    double Min{get;}
    double Max{get;}
}