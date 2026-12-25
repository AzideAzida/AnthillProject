using SkiaSharp;
using AnthillProject.Core.Map.Tiles;
using AnthillProject.Core.Utilities;
using AnthillProject.Core.Client.Texturing.Textures;
namespace AnthillProject.TileBehaviours;

public class Ocean : Tile{
    private readonly static RegistryBoundTexture Texture = new RegistryBoundTexture(ReflectionUtils.RetrieveBitmap($"Tiles.{nameof(Ocean)}.png"));
    public override ITexture GetTexture() => Texture;

    public Ocean(TileProviderArgs Args):base(Args){}

    public override string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
    static Ocean() => PrID = typeof(
           Ocean).FullName!;
}
