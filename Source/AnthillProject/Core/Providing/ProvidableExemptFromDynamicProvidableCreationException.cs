namespace AnthillProject.Core.Providing;
//This should be thrown when attempting to dynamically create a provider with ProviderUtilities.DynamicallyCreateProvider.
public class ProvidableExemptFromDynamicProvidableCreationException : Exception{
    public ProvidableExemptFromDynamicProvidableCreationException(){}
    public ProvidableExemptFromDynamicProvidableCreationException(string message) : base(message){}
    public ProvidableExemptFromDynamicProvidableCreationException(string message, Exception inner) : base(message, inner){}
    public ProvidableExemptFromDynamicProvidableCreationException(Type type) : base(
        $"Cannot dynamically create provider for providable \"{type.FullName}\" because it is exempt from dynamic provider creation (it has the ExemptFromDynamicLoadingAttribute attribute)."
    ){}
}