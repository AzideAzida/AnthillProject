using SkiaSharp;
using AnthillProject.Core.Map.Tiles;
using AnthillProject.Core.Utilities;
using AnthillProject.Core.Client.Texturing.Textures;
namespace AnthillProject.TileBehaviours;

public class Grassland : Tile{
    private readonly static RegistryBoundTexture Texture = new RegistryBoundTexture(ReflectionUtils.RetrieveBitmap($"Tiles.{nameof(Grassland)}.png"));
    public override ITexture GetTexture() => Texture;

    public Grassland(TileProviderArgs Args):base(Args){}

    public override string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
    static Grassland() => PrID = typeof(
           Grassland).FullName!;
}