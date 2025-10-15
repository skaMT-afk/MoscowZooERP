using Zoo.Domain.Animals;

namespace Zoo.Domain.Vet;

public sealed class VetClinic : IVetClinic
{
    private readonly IHealthCheckPolicy _policy;
    public VetClinic(IHealthCheckPolicy policy) => _policy = policy;

    public bool Accept(Animal animal) => _policy.IsHealthy(animal);
}
