namespace AnthillProject.Core.Providing;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]

//Any class or struct with this attribute will be ignored by ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly.
//And if used with ProviderUtilities.DynamicallyCreateProvider it will throw a ProvidableExemptFromDynamicProvidableCreationException
public sealed class ExemptFromDynamicProviderCreationAttribute : Attribute;