using SkiaSharp;
using AnthillProject.Core.Map.Tiles;
using AnthillProject.Core.Utilities;
namespace AnthillProject.TileBehaviours;

public class Ocean : Tile{
    private readonly static SKBitmap Texture = ReflectionUtils.RetrieveTexture($"Tiles.{nameof(Ocean)}.png");
    public override SKBitmap GetTexture() => Texture;
    public override void Simulate(){
        base.Simulate();
    }
    
    public override void Init(){
        base.Init();
    }

    public Ocean(TileProviderArgs Args):base(Args){}

        public override string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
    static Ocean() => PrID = typeof(
           Ocean).FullName!;
}
