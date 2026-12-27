namespace Core.Services
{
    public interface IFactoriesRepository
    {
        bool TryGet<T>(out IFactory<T> result);
    }
}