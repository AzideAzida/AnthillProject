using System.Numerics;
using SkiaSharp;
using AnthillProject.Core.Map.Chunks;
using AnthillProject.Core.Utilities;
using AnthillProject.Core.Items.Containers;

namespace AnthillProject.Core.Entities;

public abstract class Entity : IEntity{
    public virtual void Init(){}

    //When overriding this, please remember to call the base method!
    public virtual void Simulate(){
        Position += Velocity;
        Velocity /= 2;

        //Checking if the entity has left the chunk.
        if(CurrentChunk != null &&
                Position.X >= CurrentChunk.GetSizeX()
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            ||  Position.Y >= CurrentChunk.GetSizeY()
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            ||  Position.Y <  0
            ||  Position.X <  0
        ){
            var x = Position.X;
            var y = Position.Y;
            CurrentChunk =
            CurrentChunk.Parent.GetChunk(
                MiscUtils.GetPossibleExitChunkRelativeCoordinates(CurrentChunk, Position) +
                CurrentChunk.SaveCoordinates
            );

            var chunk = CurrentChunk;

            /**/ if(Position.X >= chunk.GetSizeX()) x = MathF.Abs(chunk.GetSizeX() - Position.X);
            else if(Position.X <  0               ) x =           chunk.GetSizeX() + Position.X ;

            /**/ if(Position.Y >= chunk.GetSizeY()) y = MathF.Abs(chunk.GetSizeY() - Position.Y);
            else if(Position.Y <  0               ) y =           chunk.GetSizeY() + Position.Y ;

            Position = new Vector2(x, y);
        }
    }
    public virtual SKBitmap GetTexture() => GraphicUtils.ArgbBitmap1x1(255, 0, 255);
    public abstract Vector2 GetSize();
    public abstract string GetProviderIdentifier();
    public Entity(){
        Inventory = new ItemContainer(15);
    }
    public Entity(EntityProviderArgs i){
        Position = i.Position;
        Velocity = i.Velocity;
        Inventory = i.Inventory;
    }
    //1 unit in the position is 1 tile.
    public Vector2 Position{get; set;}

    //Velocity is in tiles per tick. Velocity is halved every tick to simulate friction.
    public Vector2 Velocity{get; set;}

    public IItemContainer Inventory{get;}

    //Arbitrary data that can return anything.
    //After the entity gets saved, this will get saved too and will be provided in the constructor in the EntityProviderArgs after the entity gets loaded again.
    public virtual byte[] GetArbitraryData() => [];
    public IChunk? CurrentChunk{
        get;
        set{
            if(field == value)
                return;

            if(field != null)
                field.LoadedEntities.Remove(this);
            
            field = value;
            
            if(field != null)
                field.LoadEntity(this);
        }
    }
}