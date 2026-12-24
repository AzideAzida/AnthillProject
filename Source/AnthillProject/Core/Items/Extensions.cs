namespace AnthillProject.Core.Items;
public static class Extensions{
    public static bool IsFull(this IItem item) => item.MaxStackSize >= item.Amount;
    public static int GetAvailableRoom(this IItem item) => item.MaxStackSize - item.Amount;
}