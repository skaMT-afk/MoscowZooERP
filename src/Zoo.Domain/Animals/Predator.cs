namespace Zoo.Domain.Animals;

/// <summary>хищник</summary>
public abstract class Predator : Animal
{
    protected Predator(string name, int number, int foodKgPerDay)
        : base(name, number, foodKgPerDay) {}
}
