using Zoo.Domain.Abstractions;
using Zoo.Domain.Animals;
using Zoo.Domain.Vet;

namespace Zoo.Domain.Core;

public interface IZoo
{
    bool TryAddAnimal(Animal animal);
    IReadOnlyCollection<Animal> Animals { get; }
    int TotalDailyFoodKg();
    IEnumerable<Herbivore> PettingZooCandidates();
    IReadOnlyCollection<IInventory> InventoryItems();
    void AddInventory(IInventory inventory);
}

public sealed class Zoo : IZoo
{
    private readonly IVetClinic _vetClinic;
    private readonly List<Animal> _animals = new();
    private readonly List<IInventory> _inventory = new();

    public Zoo(IVetClinic vetClinic)
    {
        _vetClinic = vetClinic;
    }

    public IReadOnlyCollection<Animal> Animals => _animals.AsReadOnly();

    public bool TryAddAnimal(Animal animal)
    {
        if (animal is null) throw new ArgumentNullException(nameof(animal));
        if (_vetClinic.Accept(animal))
        {
            _animals.Add(animal);
            _inventory.Add(animal); // animals are inventoried too
            return true;
        }
        return false;
    }

    public int TotalDailyFoodKg() => _animals.Sum(a => a.Food);

    public IEnumerable<Herbivore> PettingZooCandidates() =>
        _animals.OfType<Herbivore>().Where(h => h.Kindness > 5);

    public IReadOnlyCollection<IInventory> InventoryItems() => _inventory.AsReadOnly();

    public void AddInventory(IInventory inventory)
    {
        if (inventory is null) throw new ArgumentNullException(nameof(inventory));
        _inventory.Add(inventory);
    }
}
