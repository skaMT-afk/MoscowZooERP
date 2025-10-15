global using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Zoo.Domain.Animals;
using Zoo.Domain.Core;
using Zoo.Domain.Vet;
using Zoo.Infrastructure.DI;


namespace Zoo.Tests;

public class FakePolicy : IHealthCheckPolicy
{
    public bool IsHealthy(Zoo.Domain.Animals.Animal animal) => animal is not Tiger; // reject tigers
}

public class ZooTests
{
    [Fact]
    public void Accepts_Healthy_Animal()
    {
        var sp = new ServiceCollection().AddZoo(_ => new FakePolicy()).BuildServiceProvider();
        var zoo = sp.GetRequiredService<IZoo>();
        var rabbit = new Rabbit("Bunny", 1, 2, 8);

        var ok = zoo.TryAddAnimal(rabbit);

        Assert.True(ok);
        Assert.Single(zoo.Animals);
        Assert.Equal(1, zoo.InventoryItems().Count);
    }

    [Fact]
    public void Rejects_Unhealthy_Animal()
    {
        var sp = new ServiceCollection().AddZoo(_ => new FakePolicy()).BuildServiceProvider();
        var zoo = sp.GetRequiredService<IZoo>();
        var tiger = new Tiger("Shere Khan", 2, 10);

        var ok = zoo.TryAddAnimal(tiger);

        Assert.False(ok);
        Assert.Empty(zoo.Animals);
        Assert.Empty(zoo.InventoryItems());
    }

    [Fact]
    public void Calculates_Total_Food()
    {
        var sp = new ServiceCollection().AddZoo(_ => new FakePolicy()).BuildServiceProvider();
        var zoo = sp.GetRequiredService<IZoo>();
        Assert.True(zoo.TryAddAnimal(new Rabbit("R1", 1, 2, 6)));
        Assert.True(zoo.TryAddAnimal(new Monkey("M1", 2, 3, 7)));

        Assert.Equal(5, zoo.TotalDailyFoodKg());
    }

    [Fact]
    public void Filters_Petting_Zoo_Candidates()
    {
        var sp = new ServiceCollection().AddZoo(_ => new FakePolicy()).BuildServiceProvider();
        var zoo = sp.GetRequiredService<IZoo>();
        zoo.TryAddAnimal(new Rabbit("Kind", 1, 1, 9));
        zoo.TryAddAnimal(new Rabbit("Neutral", 2, 1, 5));
        zoo.TryAddAnimal(new Monkey("AlsoKind", 3, 2, 6));

        var list = zoo.PettingZooCandidates().Select(a => a.Name).OrderBy(n => n).ToArray();

        Assert.Equal(new[] { "AlsoKind", "Kind" }, list);
    }

    [Fact]
    public void DI_Resolves_Zoo_And_Dependencies()
    {
        var sp = new ServiceCollection().AddZoo(_ => new FakePolicy()).BuildServiceProvider();
        var zoo = sp.GetService<IZoo>();
        var clinic = sp.GetService<IVetClinic>();

        Assert.NotNull(zoo);
        Assert.NotNull(clinic);
    }
}
