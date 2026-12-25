#pragma warning disable //A bunch of nullabilty warnings. This is because fields get set in Init instead of .cctor. Who cares, compiler?
using AnthillProject.ChunkGenerators;
using AnthillProject.Core.Client;
using AnthillProject.Core.Entities;
using AnthillProject.Core.Map.Tiles;
using AnthillProject.Core.Server;
using AnthillProject.Core.Providing;
using AnthillProject.Core.Persistent.Saving;
using AnthillProject.Core.Map.Chunks.Generation;
using AnthillProject.Core.Persistent;
using AnthillProject.Core.Map.Chunks;
using AnthillProject.Core.Utilities;
using AnthillProject.Core.Items;
using AnthillProject.Core.Entities.Player;
using AnthillProject.Core.Items.Containers;
using AnthillProject.Core.Client.Texturing;

namespace AnthillProject.Core;
public static class Game{
    public static bool HasBeenInitialized{get; private set;}

    public static IServer Server;
    public static IClient Client;
    public static IInstanceProviderManager InstanceProviderManager;
    public static IPersistentDataManager PersistentDataManager;
    public static ISaveManager SaveManager;
    public static ITextureRegistry TextureRegistry;
    public static IPlayer Player;
    static Game(){

    }
    public static void Init(){
        if(HasBeenInitialized)
            throw new InvalidOperationException("Cannot initialize Game because it has already been initialized!");
        
        HasBeenInitialized = true;
        
        //Deletes all persistent data. This is only temporary until I work all the kinks out of the persistence system.
        if(Directory.Exists("./PersistentData"))
            Directory.Delete("./PersistentData", true);

        InstanceProviderManager = new DefaultInstanceProviderManager();
        TextureRegistry = new TextureRegistry();
        Client = new SilkDotNetLocalClient();

        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<ITile             , TileProviderArgs          >(ReflectionUtils.AnthillProjectAssembly);
        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<IEntity           , EntityProviderArgs        >(ReflectionUtils.AnthillProjectAssembly);
        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<IChunkCodec       , ChunkCodecProviderArgs    >(ReflectionUtils.AnthillProjectAssembly);
        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<IChunkGenerator   , ChunkCodecProviderArgs    >(ReflectionUtils.AnthillProjectAssembly);
        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<IItem             , ItemProviderArgs          >(ReflectionUtils.AnthillProjectAssembly);
        ProviderUtilities.DynamicallyLoadAllProvidersOfTypeInAssembly<IItemContainer    , ItemContainerProviderArgs >(ReflectionUtils.AnthillProjectAssembly);


        PersistentDataManager = new DefaultPersistentDataManager();
        SaveManager = new DefaultDiskSaveManager(PersistentDataManager);

        var ChunkGenerator = new SimplexChunkGenerator();
        if(!SaveManager.SaveExists(0))
            SaveManager.CreateSave(0, ChunkGenerator);

        //Once I get a proper client with a main menu and stuff like that, the client will take of getting the server and creating it's thread.
        Server = SaveManager.GetSave(0)!;
        
        //Server thread.
        new Thread(new ThreadStart(Server.Init)).Start();
        
        Client.Init();
    }

    public static void ForceStaticConstructor(){
        //When this gets called the runtime has to call .cctor so yeah.
        //This is mostly intended for the degenerates who want to use AnthillProject as a library.
    }
}