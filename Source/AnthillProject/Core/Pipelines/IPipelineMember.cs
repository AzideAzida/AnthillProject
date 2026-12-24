namespace AnthillProject.Core.Pipelines;
public interface IPipelineMember<T>{
    T? Modify(T? input);
}