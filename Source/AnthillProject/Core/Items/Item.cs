using AnthillProject.Core.Client.Texturing.Textures;
using AnthillProject.Core.Entities;
using AnthillProject.Core.Items.Containers;
using AnthillProject.Core.Utilities;
using SkiaSharp;

namespace AnthillProject.Core.Items;

public abstract class Item : IItem{
    public int Amount{get; set;}

    public virtual int MaxStackSize => 64;

    public IItemContainer? Parent{get; set;}

    public virtual byte[] GetArbitraryData() => [];

    public abstract string GetProviderIdentifier();

    public virtual ITexture GetTexture() =>
        Texture;

    public virtual void Init(){}

    public bool IsEmpty() => Amount <= 0;

    public bool IsSameKindAs(IItem item){
        if(GetProviderIdentifier() != item.GetProviderIdentifier())
            return false;
        
        var arb1 = GetArbitraryData();
        var arb2 = item.GetArbitraryData();

        return arb1.Length == arb2.Length && Enumerable.SequenceEqual(arb1, arb2);
    }

    public virtual void OnUseBy(IEntity entity){}

    private readonly static DefaultTexture Texture = new DefaultTexture();
}