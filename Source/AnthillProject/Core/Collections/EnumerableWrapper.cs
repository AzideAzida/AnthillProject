using System.Collections;
namespace AnthillProject.Core.Collections;
public sealed class EnumerableWrapper<T>  : IEnumerable<T>{
    private readonly IEnumerable<T> Wrapped;
    public IEnumerator<T> GetEnumerator(){
        foreach(var i in Wrapped)
            yield return i;
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public EnumerableWrapper(IEnumerable<T> wrapped){
        Wrapped = wrapped;
    }
}