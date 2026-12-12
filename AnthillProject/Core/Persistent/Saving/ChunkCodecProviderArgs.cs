using AnthillProject.Core.Providing;

namespace AnthillProject.Core.Persistent.Saving;

public readonly struct ChunkCodecProviderArgs : IInstanceProviderArgs{
    public readonly byte[] Arbitrary;
    public ChunkCodecProviderArgs(): this([]){}
    public ChunkCodecProviderArgs(byte[] arbitrary){
        Arbitrary = arbitrary;
    }
    public byte[] GetArbitraryData() => Arbitrary;
}