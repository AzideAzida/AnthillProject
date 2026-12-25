using AnthillProject.Core.Client.Texturing.Textures;
using AnthillProject.Core.Entities;
using AnthillProject.Core.Items.Containers;
using AnthillProject.Core.Utilities;
using SkiaSharp;

namespace AnthillProject.Core.Items;

public sealed class EmptyItem : IItem{
    public int Amount{get => 0; set{}}
    public IItemContainer? Parent{get; set;}

    public int MaxStackSize => 0;

    public byte[] GetArbitraryData() => [];

    
    private readonly static RegistryBoundTexture Texture;
    public ITexture GetTexture() => Texture;

    public void Init(){}

    public void OnUseBy(IEntity entity){}

    public string GetProviderIdentifier() => PrID;

    public bool IsSameKindAs(IItem item) =>
        item.IsEmpty();

    public bool IsEmpty() => true;

    private readonly static string PrID;
    static EmptyItem(){
        PrID = typeof(EmptyItem).FullName!;

        Texture = new RegistryBoundTexture(GraphicUtils.ArgbBitmap1x1(0, 0, 0, 0));
    }
}