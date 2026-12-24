using System.Collections;
using AnthillProject.Core.Utilities;
namespace AnthillProject.Core.Collections;

//Keep in mind this won't dispose the enumerator until the enumerable is finalized!
public sealed class EnumerableFromEnumerator<T> : IEnumerable<T>{
    private readonly IEnumerator<T> Wrapped;
    public EnumerableFromEnumerator(IEnumerator<T> enumerator){
        Wrapped = enumerator;
    }

    public IEnumerator<T> GetEnumerator() =>
        MiscUtils.CloneEnumerator(Wrapped);
    

    IEnumerator IEnumerable.GetEnumerator() =>
        GetEnumerator();
    
    //Finalizer.
    ~EnumerableFromEnumerator(){
        Wrapped.Dispose();
    }
}