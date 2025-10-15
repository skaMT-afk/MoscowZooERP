namespace Zoo.Domain.Animals;
/// <summary>
/// монки
/// </summary>
public sealed class Monkey : Herbivore
{
    public Monkey(string name, int number, int foodKgPerDay, int kindness)
        : base(name, number, foodKgPerDay, kindness) {}
}
