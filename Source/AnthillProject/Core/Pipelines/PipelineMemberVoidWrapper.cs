namespace AnthillProject.Core.Pipelines;

//Because most pipeline members use reference types and return the same instance anyway, they could be used as void pipeline members.
//This class allows that.
//Just keep in mind that if a pipeline member *does* return a different instance, it may lead to unexpected behaviour.
public sealed class PipelineMemberVoidWrapper<T> : IVoidPipelineMember<T> where T : class{
    public IPipelineMember<T> PipelineMember{
        get;
        set{
            if(value == null)
                throw new InvalidOperationException("Pipeline member mustn't be set to a null value!");
            field = value;
        }
    }
    public PipelineMemberVoidWrapper(IPipelineMember<T> member) =>
        PipelineMember = member;
    
    public void Modify(T input) =>
        PipelineMember.Modify(input);
    
}