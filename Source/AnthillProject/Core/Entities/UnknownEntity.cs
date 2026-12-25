using System.Numerics;

namespace AnthillProject.Core.Entities;
public class UnknownEntity : Entity{
    public UnknownEntity(EntityProviderArgs i) : base(i){}

    public override Vector2 GetSize() =>
        new Vector2(0.5f, 0.5f);

    public override string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
    static UnknownEntity() => PrID = typeof(
           UnknownEntity).FullName!;
}