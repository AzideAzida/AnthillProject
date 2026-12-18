namespace AnthillProject.Core.Items.Containers;

//A container that will always contain a single item.
public class SingleItemContainer : IItemContainer{
    private IItem Item;

    public int Size => 1;

    public IEnumerable<IItem> Items => [Item];

    public IItem GetItem(int index){
        if(index != 0)
            throw new IndexOutOfRangeException();
        return Item;
    }

    public void SetItem(int index, IItem item){
        if(index != 0)
            throw new IndexOutOfRangeException();
        Item = item;
    }

    public int AddItem(IItem input){
        if(input.IsEmpty())
            return 0;

        if(Item.IsEmpty()){
            Item = Program.Instance.InstanceProviderManager.ProvideInstance<IItem>(
                input.GetProviderIdentifier(),
                new ItemProviderArgs(
                    int.Clamp(input.Amount, 0, input.MaxStackSize),
                    input.GetArbitraryData()
                )
            );
            return int.Clamp(input.Amount - input.MaxStackSize, 0, input.MaxStackSize);
        }

        var room = Item.GetAvailableRoom();
        Item.Amount = int.Clamp(Item.Amount + input.Amount, 0, Item.MaxStackSize);
        return int.Clamp(input.Amount - room, 0, int.MaxValue);
    }

    public SingleItemContainer(): this(new EmptyItem()){}
    public SingleItemContainer(ItemContainerProviderArgs args): this(args.Items[0]){}
    public SingleItemContainer(IItem item){
        Item = item;
    }

    public virtual byte[] GetArbitraryData() => [];
    public string GetProviderIdentifier() => PrID;
    private readonly static string PrID;
    static SingleItemContainer() => PrID = typeof(
           SingleItemContainer).FullName!;
}