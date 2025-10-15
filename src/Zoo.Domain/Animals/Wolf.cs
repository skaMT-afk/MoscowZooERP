namespace Zoo.Domain.Animals;
/// <summary>
/// волк
/// </summary>
public sealed class Wolf : Predator
{
    public Wolf(string name, int number, int foodKgPerDay)
        : base(name, number, foodKgPerDay) {}
}
