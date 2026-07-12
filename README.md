# Dependency Injection

A minimal, from-scratch implementation of a Dependency Injection (DI) container in C#, built to mirror the core behavior of `Microsoft.Extensions.DependencyInjection` — service registration, resolution via reflection, and `Transient`, `Singleton`, and `Scoped` lifetimes.

## Why

This project exists to peel back the "magic" of `IServiceCollection` / `IServiceProvider` and understand how a DI container actually works under the hood: descriptor registration, constructor-based resolution, and lifetime management.

## Project Structure

```
Dependency-Injection/
├── Program.cs
├── Enums/
│   └── ServiceLifetime.cs
├── Interfaces/
│   ├── IConsumerService.cs
│   └── IRandomService.cs
├── Models/
│   └── ServiceDescriptor.cs
└── Services/
    ├── ConsumerService.cs
    ├── RandomService.cs
    ├── ServiceCollection.cs
    └── ServiceProvider.cs
```

## Core Concepts

### `ServiceDescriptor`
A record of a single registration: which interface (`ServiceType`) maps to which concrete class (`ImplementationType`), and under which `ServiceLifetime`.

### `ServiceCollection`
The registration API. Supports:

```csharp
services.AddTransient<IRandomService, RandomService>();
services.AddSingleton<IRandomService, RandomService>();
services.AddScoped<IConsumerService, ConsumerService>();
```

Each call creates a `ServiceDescriptor` and stores it in an internal list. Calling `BuildServiceProvider()` hands that list off to a new `ServiceProvider`.

### `ServiceProvider`
The resolution engine. Given a requested type, it:
1. Looks up the matching `ServiceDescriptor`.
2. Resolves it according to its `Lifetime` (see below).
3. Builds instances via reflection — inspecting the implementation's constructor and recursively resolving each parameter.

### Lifetimes

| Lifetime    | Behavior                                                                 |
|-------------|---------------------------------------------------------------------------|
| `Transient` | A brand-new instance is created **every time** the service is requested. |
| `Singleton` | One instance is created **once** and reused for the lifetime of the app (shared across all scopes). |
| `Scoped`    | One instance is created **per scope** — shared within that scope, but different across scopes. |

Internally, `Singleton` and `Scoped` use the same caching logic (check a dictionary, create-and-store if missing) — the difference is *which* dictionary they use and how long that dictionary lives:

- `_singletonInstances` is created once on the root provider and passed by reference into every scope → one shared cache for the whole app.
- `_scopedInstances` is a fresh dictionary on every `ServiceProvider` instance (including each one returned by `CreateScope()`) → an isolated cache per scope.

### Scopes

```csharp
var rootProvider = services.BuildServiceProvider();

using var scope = rootProvider.CreateScope();
var consumer = scope.GetRequiredService<IConsumerService>();
```

`CreateScope()` returns a new `ServiceProvider` that shares the descriptor list and singleton cache with its parent, but starts with an empty scoped cache of its own.

## Usage

```csharp
var services = new ServiceCollection();
services.AddSingleton<IRandomService, RandomService>();
services.AddTransient<IConsumerService, ConsumerService>();

var serviceProvider = services.BuildServiceProvider();

var consumer1 = serviceProvider.GetRequiredService<IConsumerService>();
var consumer2 = serviceProvider.GetRequiredService<IConsumerService>();

consumer1.Print();
consumer2.Print();
```

## Running

```bash
dotnet run
```

## Known Limitations / Ideas for Extension

- **Not thread-safe** — the singleton/scoped caches use plain `Dictionary<Type, object>`; concurrent resolution could race. A `ConcurrentDictionary` or locking would fix this.
- **No captive dependency validation** — nothing currently stops a `Singleton` from depending on a `Scoped` service, which would silently capture that scoped instance forever (a classic DI bug real containers guard against).
- **No disposal chain for singletons** — scoped instances can be cleaned up via `Dispose()` on the scope, but the root provider doesn't yet have symmetric handling for disposing singleton instances at app shutdown.
- **Single constructor only** — `CreateInstance` always uses the *first* public constructor found; there's no logic for choosing the "best" constructor among overloads.