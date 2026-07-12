using Dependecy_Injection.Enums;
using Dependecy_Injection.Models;

namespace Dependecy_Injection.Services;

public class ServiceProvider: IDisposable
{
    private readonly IReadOnlyList<ServiceDescriptor> _serviceDescriptors;
    private readonly Dictionary<Type, object> _singletonInstances;
    private readonly Dictionary<Type, object> _scopedInstances = new();

    public ServiceProvider(IReadOnlyList<ServiceDescriptor> serviceDescriptors)
    {
        _serviceDescriptors = serviceDescriptors;
        _singletonInstances = new Dictionary<Type, object>();
    }
    
    private ServiceProvider(IReadOnlyList<ServiceDescriptor> serviceDescriptors, Dictionary<Type, object> singletonInstaces)
    {
        _serviceDescriptors = serviceDescriptors;
        _singletonInstances = singletonInstaces;
    }

    public ServiceProvider CreateScope()
    {
        return new ServiceProvider(_serviceDescriptors, _singletonInstances);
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
            ServiceLifetime.Singleton => CreateOrGetObject(_singletonInstances, serviceDescriptor),
            ServiceLifetime.Scoped => CreateOrGetObject(_scopedInstances, serviceDescriptor),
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

    public void Dispose()
    {
        foreach (var instance in _scopedInstances.Values)
        {
            if (instance is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
        _scopedInstances.Clear();
    }
}