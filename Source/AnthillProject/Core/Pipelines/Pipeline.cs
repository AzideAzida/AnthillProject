using System.Collections;

namespace AnthillProject.Core.Pipelines;

public class Pipeline<T> : IPipelineMember<T>, IList<IPipelineMember<T>>{
    public Pipeline(){
        Members = new List<IPipelineMember<T>>();
    }
    
    public T? Modify(T? input){
        T? Current = default;
        foreach(var i in Members){
            Current = i.Modify(Current);
        }
        return Current;
    }

    
    protected readonly List<IPipelineMember<T>> Members;

    #region IList implementations
        public int IndexOf(IPipelineMember<T> item) =>
            Members.IndexOf(item);

        public void Insert(int index, IPipelineMember<T> item) =>
            Members.Insert(index, item);

        public void RemoveAt(int index) =>
            Members.RemoveAt(index);

        public void Add(IPipelineMember<T> item) =>
            Members.Add(item);

        public void Clear() =>
            Members.Clear();

        public bool Contains(IPipelineMember<T> item) =>
            Members.Contains(item);

        public void CopyTo(IPipelineMember<T>[] array, int arrayIndex) =>
            Members.CopyTo(array, arrayIndex);

        public bool Remove(IPipelineMember<T> item) =>
            Members.Remove(item);

        public IEnumerator<IPipelineMember<T>> GetEnumerator() =>
            Members.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() =>
            GetEnumerator();

        public int Count =>
            Members.Count;

        public bool IsReadOnly =>
            false;

        public IPipelineMember<T> this[int index]{
            get => Members[index];
            set => Members[index] = value;
        }
    #endregion
}