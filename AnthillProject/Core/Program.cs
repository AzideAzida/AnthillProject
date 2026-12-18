#pragma warning disable
using AnthillProject.Core.Client;
using AnthillProject.Core.Entities;
using AnthillProject.Core.Map.Tiles;
using AnthillProject.Core.Server;
using AnthillProject.Core.Providing;

using AnthillProject.TileBehaviours;
using AnthillProject.EntityBehaviours;
using AnthillProject.Core.Persistent.Saving;
using AnthillProject.ChunkGenerators;
using AnthillProject.Core.Map.Chunks.Generation;
using AnthillProject.Core.Persistent;
using AnthillProject.Core.Map.Chunks;
using AnthillProject.Core.Utilities;
using AnthillProject.Core.Items;

namespace AnthillProject.Core;
public sealed class Program{
    public static Program Instance{get; private set;}

    public IServer Server;
    public IClient Client;
    public IInstanceProviderManager InstanceProviderManager;
    public IPersistentDataManager PersistentDataManager;
    public ISaveManager SaveManager;

    public IEntity CurrentEntity;

    private static void Main() => new Program();
    public Program(){
        if(Instance == null)
            Instance = this;
        else
            throw new InvalidOperationException("Cannot instantiate Program because it's instance isn't null!");
        new SimplexChunkGenerator().Generate(new Chunk());
        
        //Deletes all persistent data. This is only temporary until I work all the kinks out of the persistence system.
        if(Directory.Exists("./PersistentData"))
            Directory.Delete("./PersistentData", true);

        InstanceProviderManager = new DefaultInstanceProviderManager();
        Client = new SilkDotNetLocalClient();

        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<ITile             , TileProviderArgs      >(ReflectionUtils.AnthillProjectAssembly);
        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<IEntity           , EntityProviderArgs    >(ReflectionUtils.AnthillProjectAssembly);
        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<IChunkCodec       , ChunkCodecProviderArgs>(ReflectionUtils.AnthillProjectAssembly);
        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<IChunkGenerator   , ChunkCodecProviderArgs>(ReflectionUtils.AnthillProjectAssembly);
        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<IItem             , ItemProviderArgs      >(ReflectionUtils.AnthillProjectAssembly);

        PersistentDataManager = new DefaultPersistentDataManager();
        SaveManager = new DefaultDiskSaveManager(PersistentDataManager);

        var ChunkGenerator = new SimplexChunkGenerator();
        if(!SaveManager.SaveExists(0))
            SaveManager.CreateSave(0, ChunkGenerator);

        //Once I get a proper client with a main menu and stuff like that, the client will take of getting the server and creating it's thread.
        Server = SaveManager.GetSave(0);
        
        //Server thread.
        new Thread(new ThreadStart(Server.Init)).Start();
        
        Client.Init();
    }
}
