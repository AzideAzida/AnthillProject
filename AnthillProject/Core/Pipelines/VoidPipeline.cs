using System.Collections;

namespace AnthillProject.Core.Pipelines;

public class VoidPipeline<T> : IVoidPipelineMember<T>, IList<IVoidPipelineMember<T>> where T : class{
    public VoidPipeline(){
        Members = new List<IVoidPipelineMember<T>>();
    }
    
    public void Modify(T input){
        foreach(var i in Members){
            i.Modify(input);
        }
    }

    
    protected readonly List<IVoidPipelineMember<T>> Members;

    #region IList implementations
        public int IndexOf(IVoidPipelineMember<T> item) =>
            Members.IndexOf(item);

        public void Insert(int index, IVoidPipelineMember<T> item) =>
            Members.Insert(index, item);

        public void RemoveAt(int index) =>
            Members.RemoveAt(index);

        public void Add(IVoidPipelineMember<T> item) =>
            Members.Add(item);

        public void Clear() =>
            Members.Clear();

        public bool Contains(IVoidPipelineMember<T> item) =>
            Members.Contains(item);

        public void CopyTo(IVoidPipelineMember<T>[] array, int arrayIndex) =>
            Members.CopyTo(array, arrayIndex);

        public bool Remove(IVoidPipelineMember<T> item) =>
            Members.Remove(item);

        public IEnumerator<IVoidPipelineMember<T>> GetEnumerator() =>
            Members.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() =>
            GetEnumerator();

        public int Count =>
            Members.Count;

        public bool IsReadOnly =>
            false;

        public IVoidPipelineMember<T> this[int index]{
            get => Members[index];
            set => Members[index] = value;
        }
    #endregion
}