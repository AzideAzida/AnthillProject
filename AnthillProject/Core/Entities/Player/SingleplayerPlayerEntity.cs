using System.Numerics;
using SkiaSharp;
using Silk.NET.Input;
using AnthillProject.Core.Math;
using AnthillProject.Core.Utilities;

namespace AnthillProject.Core.Entities.Player;
public sealed class SingleplayerPlayerEntity : Entity, IPlayer{
    private readonly static List<WeakReference<SingleplayerPlayerEntity>> Players;
    static SingleplayerPlayerEntity(){
        PrID = typeof(SingleplayerPlayerEntity).FullName!;
        Players = new List<WeakReference<SingleplayerPlayerEntity>>();
        var client = Game.Client;
        
        client.OnKeyboardKeyDown += (keyboard, key) => {
            foreach(var i in Players){
                if(!i.TryGetTarget(out SingleplayerPlayerEntity? player))
                    continue;

                float x = player.CurrentSpeed.X;
                float y = player.CurrentSpeed.Y;

                if(key == Key.D) x =  Speed;
                if(key == Key.A) x = -Speed;
                if(key == Key.W) y =  Speed;
                if(key == Key.S) y = -Speed;

                player.CurrentSpeed = new Vector2(x, y);
            }
        };

        client.OnKeyboardKeyUp += (keyboard, key) => {
            foreach(var i in Players){
                if(!i.TryGetTarget(out SingleplayerPlayerEntity? player))
                    continue;

                float x = player.CurrentSpeed.X;
                float y = player.CurrentSpeed.Y;

                if(key == Key.D) x = 0;
                if(key == Key.A) x = 0;
                if(key == Key.W) y = 0;
                if(key == Key.S) y = 0;

                player.CurrentSpeed = new Vector2(x, y);
            }
        };
    }
    public const float Speed = 0.1f;
    private Vector2 CurrentSpeed;

    public SingleplayerPlayerEntity(EntityProviderArgs i) : base(i){}

    public override Vector2 GetSize() =>
        new Vector2(0.25f);

    public override SKBitmap GetTexture() =>
        GraphicUtils.ArgbBitmap1x1(0, 0, 0);

    public override void Simulate(){
        base.Simulate();

        Velocity = CurrentSpeed;
        
        void Load(int x, int y){
            if(CurrentChunk == null)
                return;
            var c = new Coordinates(x, y) + CurrentChunk.SaveCoordinates;
            if(CurrentChunk.Parent.IsChunkLoaded(c))
                return;
            CurrentChunk.Parent.LoadTempChunkForTicks(
                c , 200
            );
        }

        //I'm sorry.
        Load(-1, 1); Load(0, 1); Load(1, 1);
        Load(-1, 0); Load(0, 0); Load(1, 0);
        Load(-1,-1); Load(0,-1); Load(1,-1);
    }
    public override void Init(){
        Reference = new WeakReference<SingleplayerPlayerEntity>(this);
        if(!Players.Contains(Reference))
            Players.Add(Reference);
    }

    private WeakReference<SingleplayerPlayerEntity>? Reference;
    ~SingleplayerPlayerEntity(){
        if(Reference != null)
            Players.Remove(Reference);
    }

    public override string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
}