using Zoo.Domain.Animals;
using Zoo.Domain.Vet;

namespace Zoo.Infrastructure.Vet.Policies;

/// <summary>Accepts every animal (useful for demos).</summary>
public sealed class AlwaysHealthyPolicy : IHealthCheckPolicy
{
    public bool IsHealthy(Animal animal) => true;
}
