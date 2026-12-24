using AnthillProject.Core.Providing;

namespace AnthillProject.Core.Items.Containers;

public readonly struct ItemContainerProviderArgs : IInstanceProviderArgs{
    public readonly IItem[] Items;
    public readonly byte[] Arbitrary;
    public byte[] GetArbitraryData() =>
        Arbitrary;

    public ItemContainerProviderArgs() : this([]){}
    public ItemContainerProviderArgs(IItem[] items) : this(items, []){}

    public ItemContainerProviderArgs(IItem[] items, byte[] arbitrary){
        Arbitrary = arbitrary;
        Items = items;
    }
}