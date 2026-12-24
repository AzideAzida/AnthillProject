using AnthillProject.Core.Providing;

namespace AnthillProject.Core.Items;

public readonly struct ItemProviderArgs : IInstanceProviderArgs{
    public readonly byte[] Arbitrary;
    public readonly int Amount;
    public ItemProviderArgs(int amount): this(amount, []){}
    public ItemProviderArgs(int amount, byte[] arbitrary){
        Amount = amount;
        Arbitrary = arbitrary;
    }
    public byte[] GetArbitraryData() => Arbitrary;
}