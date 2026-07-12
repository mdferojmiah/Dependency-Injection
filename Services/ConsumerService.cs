using Dependecy_Injection.Interfaces;

namespace Dependecy_Injection.Services;

public class ConsumerService : IConsumerService
{
    private readonly IRandomService _randomService;
    private int _random;
    public ConsumerService(IRandomService randomService)
    {
        _randomService = randomService;    
        _random = new Random().Next();
    }
    public void Print()
    {
        Console.WriteLine(_randomService.GetRandom() + $" Cosumed with integer: {_random}");
    }
}