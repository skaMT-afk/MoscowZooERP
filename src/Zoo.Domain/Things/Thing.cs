using Zoo.Domain.Abstractions;

namespace Zoo.Domain.Things;

public abstract class Thing : IInventory
{
    protected Thing(string name, int number)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required", nameof(name));
        if (number <= 0) throw new ArgumentOutOfRangeException(nameof(number));
        Name = name;
        Number = number;
    }

    public string Name { get; }
    public int Number { get; }

    public override string ToString() => $"{GetType().Name} {Name} (#{Number})";
}
