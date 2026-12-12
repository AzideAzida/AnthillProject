namespace AnthillProject.Core.Providing;

public sealed class ArglessAnonymousInstanceProvider<T> : IInstanceProvider<T> where T : IProvidable{
    private readonly Func<T> Ctor;
    private readonly string ID;
    public string GetIdentifier() =>
        ID;

    //This requires the Args parameter only to satisfy the IInstanceProvider method signature.
    public T ProvideInstance(object Args) => Ctor();
    public ArglessAnonymousInstanceProvider(Func<T> ctor, string id){
        Ctor = ctor;
        ID = id;
    }
}