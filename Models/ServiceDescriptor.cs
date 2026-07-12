using Dependecy_Injection.Enums;

namespace Dependecy_Injection.Models;

public class ServiceDescriptor(
    Type serviceType,
    Type implementationType,
    ServiceLifetime lifeTime
)
{
    public Type ServiceType { get; set; } = serviceType;
    public Type ImplementationType { get; set; } = implementationType;
    public ServiceLifetime Lifetime { get; set; } = lifeTime;
}