using Dependecy_Injection.Interfaces;

namespace Dependecy_Injection.Services;

public class RandomService : IRandomService
{
    private int _random;
    public RandomService()
    {
        _random = new Random().Next();
    }

    public string GetRandom()
    {
        return $"Random Service with integer: {_random}";
    }
}