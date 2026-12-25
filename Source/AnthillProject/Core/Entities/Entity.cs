using System.Numerics;
using AnthillProject.Core.Map.Chunks;
using AnthillProject.Core.Utilities;
using AnthillProject.Core.Items.Containers;
using AnthillProject.Core.Math;
using AnthillProject.Core.Client.Texturing.Textures;

namespace AnthillProject.Core.Entities;

public abstract class Entity : IEntity{
    private readonly IChunk?[,] NearbyChunks;
    private void UpdateNearbyChunks(){
        if(CurrentChunk == null)
            return;
        
        var server = CurrentChunk.Parent;
        
        var coords = CurrentChunk.SaveCoordinates;
        for(int x = 0; x < 3; x++)
            for(int y = 0; y < 3; y++)
                NearbyChunks[x, y] = server.GetChunk(coords + new Coordinates(x - 1, y - 1));
    }
    public void Init(){
        UpdateNearbyChunks();
        OnInit();
    }
    
    public void Simulate(){
        Position += Velocity;
        Velocity /= 2;

        if(CurrentChunk != null){
            //Checking if the entity has left the chunk.
            if(
                    Position.X >= CurrentChunk.GetSizeX()
                ||  Position.Y >= CurrentChunk.GetSizeY()
                ||  Position.Y <  0
                ||  Position.X <  0
            ){
                var x = Position.X;
                var y = Position.Y;
                var server = CurrentChunk.Parent;
                var ChunkCoords = MiscUtils.GetPossibleExitChunkRelativeCoordinates(CurrentChunk, Position) + CurrentChunk.SaveCoordinates;
                CurrentChunk = CurrentChunk.Parent.GetChunk(ChunkCoords);
    
                if(CurrentChunk == null)
                    CurrentChunk = server.LoadTempChunkForTicks(ChunkCoords, 200);
    
                /**/ if(Position.X >= CurrentChunk.GetSizeX()) x = MathF.Abs(CurrentChunk.GetSizeX() - Position.X);
                else if(Position.X <  0                      ) x =           CurrentChunk.GetSizeX() + Position.X ;
    
                /**/ if(Position.Y >= CurrentChunk.GetSizeY()) y = MathF.Abs(CurrentChunk.GetSizeY() - Position.Y);
                else if(Position.Y <  0                      ) y =           CurrentChunk.GetSizeY() + Position.Y ;
    
                Position = new Vector2(x, y);
                UpdateNearbyChunks();
            }
            (float X1, float X2, float Y1, float Y2) CreateRectangle(Vector2 pos, Vector2 size){
                var halfx = size.X / 2;
                var halfy = size.Y / 2;

                var posx = Position.X;
                var posy = Position.Y;
                return(
                    posx - halfx, posx + halfx,
                    posy - halfy, posy + halfy
                );
            }
            var ThisRect = CreateRectangle(Position, GetSize());
            for(int x = 0; x < 3; x++)
                for(int y = 0; y < 3; y++){
                    var chunk = NearbyChunks[x, y];
                    if(chunk == null)
                        continue;
                    
                    foreach(var i in chunk.LoadedEntities){
                        if(i == this)
                            continue;
                        var size = i.GetSize();
                        if(size.X <= 0 || size.Y <= 0)
                            continue;
                        var value = CreateRectangle(i.Position, size);

                        if( value.X1 < ThisRect.X2 && ThisRect.X1 < value.X2 &&
                            value.Y2 < ThisRect.Y1 && ThisRect.Y2 < value.Y1)
                        i.HandleCollision(this);
                    }
                }
        }

        OnSimulation();
    }
    private readonly static DefaultTexture Texture = new DefaultTexture();
    public virtual ITexture GetTexture() => Texture;
    public abstract Vector2 GetSize();
    public abstract string GetProviderIdentifier();
    public Entity(){
        NearbyChunks = new IChunk?[3, 3];

        Inventory = new ItemContainer(15);
    }
    public Entity(EntityProviderArgs i){
        NearbyChunks = new IChunk?[3, 3];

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

    public void HandleCollision(IEntity other){
        Console.WriteLine("collision!");
        if(Position == other.Position)
            //If you don't do this the entity will achive a velocity of (∞, ∞) when colliding with another entity in the same position.
            return;
        
        Velocity += new Vector2(1) / (other.Position - Position);
        OnCollision(other);
    }

    protected virtual void OnSimulation(){}
    protected virtual void OnInit(){}
    protected virtual void OnCollision(IEntity other){}

    public IChunk? CurrentChunk{
        get;
        set{
            if(field == value)
                return;

            if(field != null)
                field.LoadedEntities.Remove(this);
            
            field = value;
            
            if(field != null && !field.LoadedEntities.Contains(this))
                field.LoadEntity(this);
        }
    }
}