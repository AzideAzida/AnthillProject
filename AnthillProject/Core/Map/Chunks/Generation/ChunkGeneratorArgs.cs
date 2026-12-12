using AnthillProject.Core.Providing;

namespace AnthillProject.Core.Map.Chunks.Generation;

public readonly struct ChunkGeneratorArgs : IInstanceProviderArgs{
    public readonly byte[] Arbitrary;
    public ChunkGeneratorArgs(): this([]){}
    public ChunkGeneratorArgs(byte[] arbitrary){
        Arbitrary = arbitrary;
    }
    public byte[] GetArbitraryData() => Arbitrary;
}