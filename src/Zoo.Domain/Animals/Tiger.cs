namespace Zoo.Domain.Animals;
/// <summary>
/// тигр
/// </summary>
public sealed class Tiger : Predator
{
    public Tiger(string name, int number, int foodKgPerDay)
        : base(name, number, foodKgPerDay) {}
}
