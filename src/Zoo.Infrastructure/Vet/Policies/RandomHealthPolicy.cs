using Zoo.Domain.Animals;
using Zoo.Domain.Vet;

namespace Zoo.Infrastructure.Vet.Policies;

/// <summary>Randomly accepts ~75% of animals (configurable via probability).</summary>
public sealed class RandomHealthPolicy : IHealthCheckPolicy
{
    private readonly Random _random;
    private readonly double _acceptProbability;
    public RandomHealthPolicy(double acceptProbability = 0.75, int? seed = null)
    {
        if (acceptProbability < 0 || acceptProbability > 1) throw new ArgumentOutOfRangeException(nameof(acceptProbability));
        _acceptProbability = acceptProbability;
        _random = seed.HasValue ? new Random(seed.Value) : new Random();
    }
    public bool IsHealthy(Animal animal) => _random.NextDouble() < _acceptProbability;
}
