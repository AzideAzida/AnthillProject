using SimplexNoise;
using AnthillProject.Core.Map.Chunks;
using AnthillProject.Core.Map.Chunks.Generation;
using AnthillProject.Core.Providing;
using AnthillProject.Core.Math;
using AnthillProject.TileBehaviours;
using AnthillProject.Core.Map.Tiles;

namespace AnthillProject.ChunkGenerators;

public class SimplexChunkGenerator : IChunkGenerator{
    public IChunk Generate(IChunk chunk){
        var sx = chunk.GetSizeX();
        var sy = chunk.GetSizeY();

        var coords = chunk.SaveCoordinates;

        for(int x = 0; x < sx; x++)
            for(int y = 0; y < sy; y++){
                if(Noise.CalcPixel2D(
                        x + (sx * coords.x),
                        y + (sy * coords.y),
                    0.10f) <= 117)
                    chunk.SetTile(new Coordinates(x, y), new Ocean(new TileProviderArgs()));
                else
                    chunk.SetTile(new Coordinates(x, y), new Grassland(new TileProviderArgs()));
            }
            
        return chunk;
    }

    public byte[] GetArbitraryData() => [];
    public string GetProviderIdentifier() => ProviderInstance.GetIdentifier();
    internal static IInstanceProvider<IChunkGenerator> ProviderInstance = new Provider();
    private sealed class Provider : IInstanceProvider<IChunkGenerator>{
        public IChunkGenerator ProvideInstance(object Args) =>
            new SimplexChunkGenerator();
    }
}