using SkiaSharp;
using System.Numerics;
using AnthillProject.Core.Providing;
using AnthillProject.Core.Utilities;

namespace AnthillProject.Core.Entities;
public class UnknownEntity : Entity{
    public UnknownEntity(EntityProviderArgs i) : base(i){}

    public override Vector2 GetSize() =>
        new Vector2(0.5f, 0.5f);

    public override SKBitmap GetTexture() =>
        GraphicUtils.ArgbBitmap1x1(255, 0, 255);

    public override void Simulate(){
        base.Simulate();
    }
    public override void Init(){
        base.Init();
    }

    public override string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
    static UnknownEntity() => PrID = typeof(
           UnknownEntity).FullName!;
}