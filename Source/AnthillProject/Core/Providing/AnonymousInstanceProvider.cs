namespace AnthillProject.Core.Providing;

public sealed class AnonymousInstanceProvider<TProvidable, TArgs> : IInstanceProvider<TProvidable>
where TProvidable : IProvidable 
where TArgs : IInstanceProviderArgs{
    private readonly Func<TArgs, TProvidable> Ctor;
    private readonly string ID;
    public string GetIdentifier() =>
        ID;
    public TProvidable ProvideInstance(object Args) => Ctor((TArgs)Args);
    public AnonymousInstanceProvider(Func<TArgs, TProvidable> ctor, string id){
        Ctor = ctor;
        ID = id;
    }
}