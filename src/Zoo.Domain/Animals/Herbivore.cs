namespace Zoo.Domain.Animals;

/// <summary>травоядное</summary>
public abstract class Herbivore : Animal
{
    protected Herbivore(string name, int number, int foodKgPerDay, int kindness)
        : base(name, number, foodKgPerDay)
    {
        if (kindness < 0 || kindness > 10) throw new ArgumentOutOfRangeException(nameof(kindness));
        Kindness = kindness;
    }

    /// <summary>уровень доброты, если больше 5 то можно взаимодействовать с посетителями</summary>
    public int Kindness { get; }
}
