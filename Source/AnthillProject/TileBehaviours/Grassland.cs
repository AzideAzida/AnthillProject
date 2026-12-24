using SkiaSharp;
using AnthillProject.Core.Map.Tiles;
using AnthillProject.Core.Utilities;
namespace AnthillProject.TileBehaviours;

public class Grassland : Tile{
    private readonly static SKBitmap Texture = ReflectionUtils.RetrieveTexture($"Tiles.{nameof(Grassland)}.png");
    public override SKBitmap GetTexture() => Texture;
    public override void Simulate(){
        base.Simulate();
    }
    
    public override void Init(){
        base.Init();
    }

    public Grassland(TileProviderArgs Args):base(Args){}

    public override string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
    static Grassland() => PrID = typeof(
           Grassland).FullName!;
}