using AnthillProject.Core.Map.Chunks;
using AnthillProject.Core.Interfaces;
using AnthillProject.Core.Providing;
using AnthillProject.Core.Client.Texturing;

namespace AnthillProject.Core.Map.Tiles;
public interface ITile : IProvidable, ISimulable, IInitializable, ITextured, IParented<IChunk>;