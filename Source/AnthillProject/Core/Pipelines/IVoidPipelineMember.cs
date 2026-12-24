namespace AnthillProject.Core.Pipelines;
//Same as an IPipelineMember except this returns void.
//Therefore, this should do all the stuff it needs to do to the provided object.
//For that reason, T must be a reference type.
public interface IVoidPipelineMember<T> where T : class{
    void Modify(T input);
}