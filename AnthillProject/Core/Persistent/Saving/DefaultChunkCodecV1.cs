//This fucking file is like an endless nightmare.

using AnthillProject.Core.Map.Chunks;
using AnthillProject.Core.Providing;
using AnthillProject.Core.Math;
using AnthillProject.Core.Collections;
using AnthillProject.Core.Map.Tiles;
using AnthillProject.Core.Entities;
using static AnthillProject.Core.Utilities.BinaryUtils;
using System.Text;
using System.Numerics;
using AnthillProject.Core.Items;
using AnthillProject.Core.Items.Containers;

namespace AnthillProject.Core.Persistent.Saving;

public class DefaultChunkCodecV1 : IChunkCodec{
    public IChunk Decode(byte[] bytes){//TODO: Stress-test this under harsher conditions to prove it's good enough.
        int GetIntAtPosition(int i) => IntFromBytesBE([bytes[i], bytes[i + 1], bytes[i + 2], bytes[i + 3]]);
        ushort GetUShortAtPosition(int i) => UShortFromBytesBE([bytes[i], bytes[i + 1]]);
        float GetFloatAtPosition(int i) => FloatFromBytesBE([bytes[i], bytes[i + 1]]);
        long GetLongAtPosition(int i) => LongFromBytesBE([bytes[i], bytes[i + 1]]);
        Vector2 GetVector2AtPosition(int i) => new Vector2(GetFloatAtPosition(i), GetFloatAtPosition(i + 4));

        int pos = 8;
        byte[][] GetPallete(){
            var Forming = new List<byte[]>();
            var TotalFinalPos = GetIntAtPosition(pos) + pos + 4;
            pos += 4;
            //Console.WriteLine($"{pos}: {TotalFinalPos}");
            while(pos < TotalFinalPos){
                var EntryFinalPos = GetUShortAtPosition(pos) + pos + 2;
                var EntryForming = new List<byte>();
                for(pos += 2; pos < EntryFinalPos; pos++){
                    //Console.WriteLine(pos);
                    EntryForming.Add(bytes[pos]);
                }
                Forming.Add(EntryForming.ToArray());
            }
            return Forming.ToArray();
        }
        var ChunkSizeX = GetIntAtPosition(0);
        var ChunkSizeY = GetIntAtPosition(4);

        var chunk = new Chunk(
            ChunkSizeX,
            ChunkSizeY
        );

        T[,] GetMapRegion<T>(IList<T> pallete){
            var matrix = new T[ChunkSizeX, ChunkSizeY];
            //Console.WriteLine($":{pallete.Count}");
            IEnumerator<CompressedList<T>.Entry> Enumerator(){
                var FinalPos = GetIntAtPosition(pos) + pos + 4;
                //Console.WriteLine($"Final: {FinalPos} Current: {pos}");
                for(pos += 4; pos < FinalPos; pos += 4){
                    //Console.WriteLine(GetUShortAtPosition(pos));
                    yield return new CompressedList<T>.Entry(
                        pallete[GetUShortAtPosition(pos + 2)],
                        GetUShortAtPosition(pos)
                    );
                }
            }
            var count = 0;
            var compressed = new CompressedList<T>(Enumerator());
            //Console.WriteLine($"Compressed count: {compressed.Count}");
            //foreach(var i in compressed)
            //    Console.WriteLine($"{i.Size}, {i.Val}");

            var Decompressed = compressed.Decompress();
            //Console.WriteLine($"Decompressed count: {Decompressed.Count}");
            for(int x = 0; x < ChunkSizeX; x++)
                for(int y = 0; y < ChunkSizeY; y++){
                    //Console.WriteLine(count);
                    matrix[x, y] = Decompressed[count]!;
                    count++;
                }
            return matrix;
        }
        List<IInstanceProvider<T>> GetInstanceProviderPallete<T>() where T : IProvidable{
            var ProviderPallete = new List<IInstanceProvider<T>>();
            foreach(var i in GetPallete())
                ProviderPallete.Add(Program.Instance.InstanceProviderManager.GetInstanceProvider<T>(Encoding.ASCII.GetString(i)));
            return ProviderPallete;
        }

        var TileProviderPallete = GetInstanceProviderPallete<ITile>();
        var EntityProviderPallete = GetInstanceProviderPallete<IEntity>();
        var ItemProviderPallete = GetInstanceProviderPallete<IItem>();
        var ContainerProviderPallete = GetInstanceProviderPallete<IItemContainer>();

        var DataPallete = GetPallete();

        var TileProviders = GetMapRegion(TileProviderPallete);
        var TileData = GetMapRegion(DataPallete);

        for(int x = 0; x < ChunkSizeX; x++)
            for(int y = 0; y < ChunkSizeY; y++)
                chunk.SetTile(
                    new Coordinates(x, y),
                    TileProviders[x, y].ProvideInstance(new TileProviderArgs(TileData[x, y]))
                );
        
        var EntityRegionSize = GetIntAtPosition(pos);
        pos += 4;
        while(pos < EntityRegionSize){
            //Entity information.
            var entitypos = GetVector2AtPosition(pos);
            pos += 8;

            var vel = GetVector2AtPosition(pos);
            pos += 8;

            var eprov = EntityProviderPallete[GetUShortAtPosition(pos)];
            pos += 2;

            var edata = DataPallete[GetUShortAtPosition(pos)];
            pos += 2;

            //Container information.
            var cprov = ContainerProviderPallete[GetUShortAtPosition(pos)];
            pos += 2;

            var cdata = DataPallete[GetUShortAtPosition(pos)];
            pos += 2;
            const int ItemEntrySize = 10;
            IEnumerator<long> ItemEntriesEnumerator(){
                //Item region length.
                var regionEnd = GetIntAtPosition(pos) * ItemEntrySize + pos + 4;
                pos += 4;
                while(pos < regionEnd){
                    var len = GetUShortAtPosition(pos);
                    pos += 2;

                    var val = GetLongAtPosition(pos);
                    pos += 8;

                    for(int i = 0; i < len; i++)
                        yield return val;
                }
            }

            
            var ItemsEncoded = new CompressedList<long>(ItemEntriesEnumerator()).Decompress();
            var Items = new IItem[ItemsEncoded.Count];
            for(int i = 0; i < Items.Length; i++){
                var ibytes = GetBytesBE(ItemsEncoded[i]);

                Items[i] = ItemProviderPallete[UShortFromBytesBE([ibytes[0], ibytes[1]])].ProvideInstance(new ItemProviderArgs(
                    IntFromBytesBE([ibytes[4], ibytes[5], ibytes[6], ibytes[7]]),
                    DataPallete[UShortFromBytesBE([ibytes[2], ibytes[3]])]
                ));
                
                pos += ItemEntrySize;
            }

            chunk.SummonEntity(eprov.ProvideInstance(new EntityProviderArgs(
                entitypos,
                vel,
                edata,
                cprov.ProvideInstance(new ItemContainerProviderArgs(
                    Items,
                    cdata
                ))
            )));
        }

        return chunk;
    }

    public byte[] Encode(IChunk chunk){
        var ChunkSizeX = chunk.GetSizeX();
        var ChunkSizeY = chunk.GetSizeY();

        var current = new List<byte>();
        var temp1 = new List<byte>();
        void ProcessTemp(List<byte> bytes){
            //Marker to be able to tell how long this region is.
            current.AddRange(GetBytesBE(bytes.Count));

            current.AddRange(bytes);
            bytes.Clear();
        }
        
        current.AddRange(GetBytesBE(ChunkSizeX));
        current.AddRange(GetBytesBE(ChunkSizeY));

        var TileProviderPallete = new Dictionary<string, ushort>();
        var EntityProviderPallete = new Dictionary<string, ushort>();
        var ContainerProviderPallete = new Dictionary<string, ushort>();
        var ItemProviderPallete = new Dictionary<string, ushort>();
        
        var DataPallete = new Dictionary<byte[], ushort>();

        var TileProviders = new List<string>();
        var TileArbitraryDatas = new List<byte[]>();

        DataPallete.Add([], 0);

        void RegisterProvidable(Dictionary<string, ushort> dict, IProvidable providable){
            var data = providable.GetArbitraryData();
            var id = providable.GetProviderIdentifier();
            if(!dict.ContainsKey(id))
                dict.Add(id, (ushort)dict.Count);
            if(!DataPallete.ContainsKey(data))
                DataPallete.Add(data, (ushort)DataPallete.Count);
        }

        void WriteProviderPallete(Dictionary<string, ushort> dict){
            foreach(var i in dict){
                var idEncoded = Encoding.ASCII.GetBytes(i.Key);
                temp1.AddRange(GetBytesBE((ushort)idEncoded.Length));
                temp1.AddRange(idEncoded);
            }
            ProcessTemp(temp1);
        }

        void CompressAndWriteAsPalleteEntryFromStrings(List<string> data){
            foreach(var i in new CompressedList<string>(data).GetEntries()){
                if(i.Val == null) continue;
                temp1.AddRange(GetBytesBE((ushort)i.Size));
                temp1.AddRange(GetBytesBE(TileProviderPallete[i.Val]));
            }
            ProcessTemp(temp1);
        }

        void CompressAndWriteAsPalleteEntryFromArrays(List<byte[]> data){
            foreach(var i in new CompressedList<byte[]>(TileArbitraryDatas).GetEntries()){
                if(i.Val == null) continue;
                temp1.AddRange(GetBytesBE((ushort)i.Size));
                temp1.AddRange(GetBytesBE(DataPallete[i.Val]));
            }
            ProcessTemp(temp1);
        }

        //Creating the provider pallete and arbitrary data pallete for tiles, as well as all data associated with tiles.
        for(int x = 0; x < ChunkSizeX; x++)
            for(int y = 0; y < ChunkSizeY; y++){
                var tile = chunk.GetTile(new Coordinates(x, y));
                TileProviders.Add(tile.GetProviderIdentifier());
                TileArbitraryDatas.Add(tile.GetArbitraryData());
                RegisterProvidable(TileProviderPallete, tile);
            }
        

        var entities = chunk.LoadedEntities;

        //Adding to the provider pallete and arbitrary data pallete for entities,
        //as well as their inventories.
        foreach(var i in entities){
            var data = i.GetArbitraryData();
            var id = i.GetProviderIdentifier();
            RegisterProvidable(EntityProviderPallete, i);
    
            var inventory = i.Inventory;
            if(inventory == null)
                continue;

            RegisterProvidable(ContainerProviderPallete, inventory);
            
            foreach(var item in inventory.Items)
                RegisterProvidable(ItemProviderPallete, item);
            
        }

        WriteProviderPallete(     TileProviderPallete);
        WriteProviderPallete(   EntityProviderPallete);
        WriteProviderPallete(     ItemProviderPallete);
        WriteProviderPallete(ContainerProviderPallete);

        //Writing the arbitrary data pallete.
        foreach(var i in DataPallete){
            temp1.AddRange(GetBytesBE((ushort)i.Key.Length));
            temp1.AddRange(i.Key);
        }
        ProcessTemp(temp1);

        CompressAndWriteAsPalleteEntryFromStrings(TileProviders);
        CompressAndWriteAsPalleteEntryFromArrays(TileArbitraryDatas);

        //Writing all entities, as well as their inventories.
        foreach(var i in entities){
            //Position.
            temp1.AddRange(GetBytesBE(i.Position.X));
            temp1.AddRange(GetBytesBE(i.Position.Y));

            //Velocity.
            temp1.AddRange(GetBytesBE(i.Velocity.X));
            temp1.AddRange(GetBytesBE(i.Velocity.Y));

            //Provider and arbitrary data. Both are pallete entries.
            temp1.AddRange(GetBytesBE(EntityProviderPallete[i.GetProviderIdentifier()]));
            temp1.AddRange(GetBytesBE(DataPallete[i.GetArbitraryData()]));

            //Inventory.
            var inventory = i.Inventory;
            if(inventory != null){
                temp1.AddRange(GetBytesBE(ContainerProviderPallete[inventory.GetProviderIdentifier()]));
                temp1.AddRange(GetBytesBE(DataPallete[inventory.GetArbitraryData()]));
                IEnumerator<long> ItemEnumerator(){
                    foreach(var item in inventory.Items)
                        yield return LongFromBytesBE([
                            ..GetBytesBE(ItemProviderPallete[item.GetProviderIdentifier()]),
                            ..GetBytesBE(DataPallete[item.GetArbitraryData()]),
                            ..GetBytesBE(item.Amount)
                        ]);
                }

                var items = new CompressedList<long>(ItemEnumerator());
                temp1.AddRange(GetBytesBE(items.Count));
                foreach(var entry in items){
                    temp1.AddRange(GetBytesBE((ushort)entry.Size));
                    temp1.AddRange(GetBytesBE(entry.Val));
                }
            }
        }
        ProcessTemp(temp1);
        
        return current.ToArray();
    }
    public byte[] GetArbitraryData() => [];

    //When this codec becomes obsolete (And it will, it's just a matter of time) please remember to implement GetProviderIdentifier to the same as here, irregardless of the type's full name.
    public string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
    static DefaultChunkCodecV1() => PrID = typeof(
           DefaultChunkCodecV1).FullName!;
}