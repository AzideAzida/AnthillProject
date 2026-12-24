using System.Numerics;
using AnthillProject.Core.Items.Containers;
using AnthillProject.Core.Providing;

namespace AnthillProject.Core.Entities;

public readonly struct EntityProviderArgs : IInstanceProviderArgs{
    public readonly Vector2 Position, Velocity;
    public readonly byte[] Arbitrary;
    public readonly IItemContainer Inventory;
    public EntityProviderArgs(): this(new Vector2()){}
    public EntityProviderArgs(Vector2 position): this(position, new Vector2()){}
    public EntityProviderArgs(Vector2 position, Vector2 velocity): this(position, velocity, []){}
    public EntityProviderArgs(Vector2 position, Vector2 velocity, byte[] arbitrary): this(position, velocity, arbitrary, new ItemContainer(15)){}
    public EntityProviderArgs(Vector2 position, Vector2 velocity, byte[] arbitrary, IItemContainer inventory){
        Position = position;
        Velocity = velocity;
        Arbitrary = arbitrary;
        Inventory = inventory;
    }
    public byte[] GetArbitraryData() => Arbitrary;
}