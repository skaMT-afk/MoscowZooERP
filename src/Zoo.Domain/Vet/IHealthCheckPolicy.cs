using Zoo.Domain.Animals;

namespace Zoo.Domain.Vet;

/// <summary>ѕолитика проверки работоспособности. ќбеспечивает возможность тестировани€ и расшир€емость по принципу открыто-закрыто</summary>
public interface IHealthCheckPolicy
{
    bool IsHealthy(Animal animal);
}
