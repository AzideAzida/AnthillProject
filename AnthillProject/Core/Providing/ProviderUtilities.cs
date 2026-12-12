using System.Linq.Expressions;
using System.Reflection;

namespace AnthillProject.Core.Providing;
public static class ProviderUtilities{
    public readonly static Type ExemptFromDynamicProviderLoadingAttributeType = typeof(ExemptFromDynamicProviderCreationAttribute);

    //TBase should be the base type (such as ITile)
    //TArgs should be the instance provider args that other providables of the same base type use on their constructors.
    //providable should be the type of the providable to make a provider out of (such as Grassland).
    public static IInstanceProvider<TBase> DynamicallyCreateProvider<TBase, TArgs>(Type providable) where TBase : IProvidable where TArgs : IInstanceProviderArgs{
        if(Attribute.GetCustomAttribute(providable, ExemptFromDynamicProviderLoadingAttributeType) != null)
            throw new ProvidableExemptFromDynamicProvidableCreationException(providable);
        
        var argsType = typeof(TArgs);

        var parameters = new List<Expression>();
        
        var ctor = providable.GetConstructor([argsType]);
        if(ctor == null){
            ctor = providable.GetConstructor([]);
            if(ctor == null)
                throw new ArgumentException($"Could not dinamically create provider because providable \"{providable}\" contains neither an argless constructor nor a constructor that takes one \"{argsType.FullName}\" argument.");
            
            return new ArglessAnonymousInstanceProvider<TBase>(Expression.Lambda<Func<TBase>>(Expression.New(ctor)).Compile(), providable.FullName!);
        }

        var arg = Expression.Parameter(typeof(TArgs), "args");
        
        var methodParameters = ctor.GetParameters().ToList();
        for(int i = 0; i < methodParameters.Count; i++){
            parameters.Add(arg);
        }

        var Delegate = Expression.Lambda<Func<TArgs, TBase>>(
            Expression.New(
                ctor,
                parameters
            ),
            arg
        ).Compile();
        
        return new AnonymousInstanceProvider<TBase, TArgs>(Delegate, providable.FullName!);
    }

    //TBase should be the base type (such as ITile)
    //TArgs should be the instance provider args that other providables of the same base type use on their constructors.
    //assembly should be the assembly that you want the types out of.
    public static void DynamicallyLoadAllProvidersOfTypeInAssembly<TBase, TArgs>(Assembly assembly) where TBase : IProvidable where TArgs : IInstanceProviderArgs{
        var typebase = typeof(TBase);
        foreach(var i in assembly.GetTypes().Where((type) => !type.IsAbstract && !type.IsInterface && typebase.IsAssignableFrom(type))){
            if(Attribute.GetCustomAttribute(i, ExemptFromDynamicProviderLoadingAttributeType) == null)
                Program.Instance.InstanceProviderManager.RegisterInstanceProvider<TBase>(DynamicallyCreateProvider<TBase, TArgs>(i));
        }
    }
}