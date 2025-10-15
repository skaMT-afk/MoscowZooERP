using Zoo.Domain.Animals;

namespace Zoo.Domain.Vet;

public interface IVetClinic
{
    /// <summary>Возвращает true, если животное здорово и может быть принято в зоопарк.</summary>
    bool Accept(Animal animal);
}
