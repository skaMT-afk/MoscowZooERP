namespace Zoo.Domain.Animals;
/// <summary>
/// кролик
/// </summary>
public sealed class Rabbit : Herbivore
{
    public Rabbit(string name, int number, int foodKgPerDay, int kindness)
        : base(name, number, foodKgPerDay, kindness) {}
}
