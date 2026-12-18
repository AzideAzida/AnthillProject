using AnthillProject.Core.Collections;

namespace AnthillProject.Core.Items.Containers;

public class ItemContainer : IItemContainer{
    public int Size{get;}
    private readonly IItem[] AllItems;
    public IEnumerable<IItem> Items => new EnumerableWrapper<IItem>(AllItems);

    public int AddItem(IItem input){
        if(input.IsEmpty()) return 0;

        var unadded = input.Amount;

        //Adding item to all other items of the same kind inside of the container.
        foreach(var i in AllItems){
            if(i.IsEmpty() || i.IsFull() || !i.IsSameKindAs(input))
                continue;

            var room = i.GetAvailableRoom();
            i.Amount = int.Clamp(i.Amount + unadded, 0, i.MaxStackSize);
            unadded -= room;

            if(unadded <= 0)
                return 0;
        }

        var provider = Program.Instance.InstanceProviderManager.GetInstanceProvider<IItem>(input.GetProviderIdentifier());
        //Adding item to all empty slots in the container.
        //There exist 2 separate loops so that items of the same kind get priority over empty ones.
        for(int i = 0; i < input.MaxStackSize; i++){
            if(!AllItems[i].IsEmpty())
                continue;
                
            AllItems[i] = provider.ProvideInstance(
                new ItemProviderArgs(
                    int.Clamp(unadded, 0, input.MaxStackSize),
                    input.GetArbitraryData()
                )
            );
            unadded -= input.MaxStackSize;

            if(unadded <= 0)
                return 0;
        }

        return unadded;
    }

    public IItem GetItem(int index) =>
        AllItems[index];

    public void SetItem(int index, IItem item) =>
        AllItems[index] = item;
    public ItemContainer(int size){
        Size = size;
        AllItems = new IItem[size];
        for(int i = 0; i < size; i++){
            AllItems[i] = new EmptyItem();
        }
    }
    public ItemContainer(ItemContainerProviderArgs args){
        AllItems = args.Items;
        Size = AllItems.Length;
    }

    public virtual byte[] GetArbitraryData() => [];
    public string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
    static ItemContainer() => PrID = typeof(
           ItemContainer).FullName!;
}