using AnthillProject.Core.Providing;

namespace AnthillProject.Core.Items.Containers;
public interface IItemContainer : IProvidable{
    void SetItem(int index, IItem item);
    IItem GetItem(int index);
    
    //How many slots are in total.
    int Size{get;}

    IEnumerable<IItem> Items{get;}

    //Should go through all the slots and adding as much as possible to every slot of the same kind.
    //After which it should do the same, but replacing empty slots instead.
    //It should return the amount that it was unable to add (if any), due to, for example, a full container.
    //It SHOULD NOT MUTATE the input item, NOR ITS AMOUNT.
    int AddItem(IItem item);
}