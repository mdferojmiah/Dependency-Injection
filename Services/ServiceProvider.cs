using Dependecy_Injection.Enums;
using Dependecy_Injection.Models;

namespace Dependecy_Injection.Services;

public class ServiceProvider
{
    private readonly IReadOnlyList<ServiceDescriptor> _serviceDescriptors;
    private readonly Dictionary<Type, object> _singletonInstance;

    public ServiceProvider(IReadOnlyList<ServiceDescriptor> serviceDescriptors)
    {
        _serviceDescriptors = serviceDescriptors;
        _singletonInstance = new Dictionary<Type, object>();
    }

    public T GetRequiredService<T>()
    {
        return (T)GetService(typeof(T));
    }

    private object GetService(Type serviceType)
    {
        var serviceDescriptor = _serviceDescriptors.FirstOrDefault(x => x.ServiceType == serviceType)
                                ?? throw new Exception($"{serviceType.Name} is not Registered.");
        
        return serviceDescriptor.Lifetime switch
        {
            ServiceLifetime.Transient => CreateInstance(serviceDescriptor.ImplementationType),
            ServiceLifetime.Singleton => CreateOrGetObject(_singletonInstance, serviceDescriptor),
            _ => throw new NotImplementedException("Invalid Lifetime")
        };
    }

    private object CreateOrGetObject(Dictionary<Type, object> cache, ServiceDescriptor serviceDescriptor)
    {
        if(cache.TryGetValue(serviceDescriptor.ServiceType, out var existing))
        {
            return existing;
        }
        var instance = CreateInstance(serviceDescriptor.ImplementationType);
        cache[serviceDescriptor.ServiceType] = instance;
        return instance;
    }

    private object CreateInstance(Type implementationType)
    {
        var constructors = implementationType.GetConstructors();
        var firstConstructor = constructors.FirstOrDefault()
                        ?? throw new Exception($"No public constructor found");
        var parameters = firstConstructor.GetParameters().ToArray();
        var parameterImplementations = parameters.Select(x => GetService(x.ParameterType)).ToArray();

        if(parameters.Length > 0) return Activator.CreateInstance(implementationType, parameterImplementations)!;

        return Activator.CreateInstance(implementationType)!;
    }
}