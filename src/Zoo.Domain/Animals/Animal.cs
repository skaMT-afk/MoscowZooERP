using Zoo.Domain.Abstractions;

namespace Zoo.Domain.Animals;

public abstract class Animal : IAlive, IInventory
{
    protected Animal(string name, int number, int foodKgPerDay)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required", nameof(name));
        if (number <= 0) throw new ArgumentOutOfRangeException(nameof(number));
        if (foodKgPerDay < 0) throw new ArgumentOutOfRangeException(nameof(foodKgPerDay));
        Name = name;
        Number = number;
        Food = foodKgPerDay;
    }

    public string Name { get; }
    public int Number { get; }
    public int Food { get; }

    public override string ToString() => $"{GetType().Name} {Name} (#{Number})";
}
