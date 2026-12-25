using System.Numerics;
using AnthillProject.Core.Client.Texturing.Textures;
using AnthillProject.Core.Entities;
using AnthillProject.Core.Entities.Player;
using AnthillProject.Core.Items.Containers;
using AnthillProject.Core.Map.Chunks;
using SkiaSharp;

namespace AnthillProject.Core.Items;

public sealed class DroppedItem : IEntity{
    public IItemContainer Inventory{get;}
    public Vector2 Position{get; set;}
    public Vector2 Velocity{get => Vector2.Zero; set{}}
    public IChunk? CurrentChunk{get; set;}
    public byte[] GetArbitraryData() => [];
    public Vector2 GetSize() =>
        new Vector2(0.1f);

    public ITexture GetTexture() => Inventory.GetItem(0).GetTexture();

    public void Init(){}

    public void Simulate(){
        UnloadIfEmpty();
    }

    public DroppedItem() : this(new EmptyItem()){}
    public DroppedItem(EntityProviderArgs args){
        Position = args.Position;
        Inventory = args.Inventory;
    }
    public DroppedItem(IItem item){
        Inventory = new SingleItemContainer(item);
    }

    public string GetProviderIdentifier() => PrID;

    public void HandleCollision(IEntity other){
        if(other is not IPlayer)
            return;
        var item = Inventory.GetItem(0);
        item.Amount = other.Inventory.AddItem(item);
        UnloadIfEmpty();
    }
    private void UnloadIfEmpty(){
        if(CurrentChunk != null && Inventory.GetItem(0).IsEmpty())
            CurrentChunk.LoadedEntities.Remove(this);
    }
    private readonly static string PrID;
    static DroppedItem() => PrID = typeof(
           DroppedItem).FullName!;
}