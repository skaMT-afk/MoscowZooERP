namespace Zoo.Domain.Abstractions;

public interface IInventory
{
    /// <summary>Inventory number</summary>
    int Number { get; }
    string Name { get; }
}
