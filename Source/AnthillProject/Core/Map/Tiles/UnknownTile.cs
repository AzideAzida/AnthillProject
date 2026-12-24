namespace AnthillProject.Core.Map.Tiles;

public class UnknownTile : Tile{
    public override void Simulate(){
        base.Simulate();
    }
    
    public override void Init(){
        base.Init();
    }
    public UnknownTile(TileProviderArgs Args):base(Args){}

    public override string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
    static UnknownTile() => PrID = typeof(
           UnknownTile).FullName!;
}