using AnthillProject.Core.Entities;
using AnthillProject.Core.Map.Chunks;
using AnthillProject.Core.Math;

namespace AnthillProject.Core.Server;

public sealed class InvalidServer : IServer{
    public InvalidServer(string reason = "No reason was provided."){
        Reason = reason;
    }
    public readonly string Reason;
    private Exception ResultantException => new NotSupportedException(
        $"Cannot perform operation on invalid server! Reason: {Reason}");
    
    public event Action OnServerFinish{
        add =>
            throw ResultantException;
        remove =>
            throw ResultantException;
    }
    public event Action OnServerTickFinish{
        add =>
            throw ResultantException;
        remove =>
            throw ResultantException;
    }

    public IEntity FindEntity(EntityIdentifier identifier) => throw ResultantException;

    public IChunk GetChunk(Coordinates coordinates) => throw ResultantException;

    public void Init() => throw ResultantException;

    public bool IsChunkLoaded(Coordinates coordinates) => throw ResultantException;

    public IChunk LoadChunk(Coordinates coordinates) => throw ResultantException;

    public void LoadChunkAsync(Coordinates coordinates, Action<IChunk>? OnFinish = null) => throw ResultantException;

    public IChunk LoadTempChunkForTicks(Coordinates coordinates, int ticks) => throw ResultantException;

    public void LoadTempChunkForTicksAsync(Coordinates coordinates, int ticks, Action<IChunk>? OnFinish = null) => throw ResultantException;

    public void SaveAndExit() => throw ResultantException;

    public void SaveAndExitAsync(Action? OnFinish = null) => throw ResultantException;

    public void SaveChunk(IChunk chunk) => throw ResultantException;

    public void SaveChunkAsync(IChunk chunk, Action? OnFinish = null) => throw ResultantException;

    public void UnloadAndSaveChunk(Coordinates coordinates) => throw ResultantException;

    public void UnloadAndSaveChunkAsync(Coordinates coordinates, Action? OnFinish = null) => throw ResultantException;
}