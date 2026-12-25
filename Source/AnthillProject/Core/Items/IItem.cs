using AnthillProject.Core.Client.Texturing;
using AnthillProject.Core.Entities;
using AnthillProject.Core.Interfaces;
using AnthillProject.Core.Items.Containers;
using AnthillProject.Core.Providing;

namespace AnthillProject.Core.Items;
public interface IItem : IProvidable, IParented<IItemContainer?>, IInitializable, ITextured{
    int Amount{get; set;}
    int MaxStackSize{get;}
    void OnUseBy(IEntity entity);

    //This should also check the arbitrary data.
    bool IsSameKindAs(IItem item);
    bool IsEmpty();
}