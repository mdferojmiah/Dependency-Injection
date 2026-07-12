using System.Security.Cryptography;
using System.Xml.Serialization;
using Dependecy_Injection.Enums;
using Dependecy_Injection.Models;

namespace Dependecy_Injection.Services;

public class ServiceCollection
{
    private readonly List<ServiceDescriptor> _serviceDescriptors;

    public ServiceCollection()
    {
        _serviceDescriptors = new List<ServiceDescriptor>();
    }

    public void AddTransient<TServiceType, TImplementationType>()
    {
        var serviceDescriptor = new ServiceDescriptor(
            typeof(TServiceType),
            typeof(TImplementationType),
            ServiceLifetime.Transient
        );
        _serviceDescriptors.Add(serviceDescriptor);
    }

    public void AddSingleton<TServiceType, TImplementationType>()
    {
        var serviceDescriptor = new ServiceDescriptor(
            typeof(TServiceType),
            typeof(TImplementationType),
            ServiceLifetime.Singleton
        );
        _serviceDescriptors.Add(serviceDescriptor);
    }

    public void AddScoped<TServiceType, TImplementationType>()
    {
        var serviceDescriptor = new ServiceDescriptor(
            typeof(TServiceType),
            typeof(TImplementationType),
            ServiceLifetime.Scoped
        );
        _serviceDescriptors.Add(serviceDescriptor);
    }

    public ServiceProvider BuildServiceProvider()
    {
        return new ServiceProvider(_serviceDescriptors.AsReadOnly());
    }
}