#pragma warning disable CS8618
using AnthillProject.Core.Client.Texturing.Textures;
using AnthillProject.Core.Map.Chunks;

namespace AnthillProject.Core.Map.Tiles;
public abstract class Tile : ITile{
    public virtual void Init(){}
    public virtual void Simulate(){}
    private readonly static DefaultTexture Texture = new DefaultTexture();
    public virtual ITexture GetTexture() => Texture;

    public abstract string GetProviderIdentifier();

    public Tile(TileProviderArgs Args){}

    public virtual byte[] GetArbitraryData() => [];

    public IChunk Parent{get; set;}
}