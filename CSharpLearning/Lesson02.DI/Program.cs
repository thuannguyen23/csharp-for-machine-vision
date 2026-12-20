using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddSingleton<SingletonMarker>();
services.AddScoped<ScopedMarker>();
services.AddTransient<TransientMarker>();

using var provider = services.BuildServiceProvider(
    new ServiceProviderOptions
    {
        ValidateScopes = true
    }
);

using var scope1 = provider.CreateScope();
using var scope2 = provider.CreateScope();

Test<SingletonMarker>();
Test<ScopedMarker>();
Test<TransientMarker>();

void Test<T>() where T : notnull
{
    var a = scope1.ServiceProvider.GetRequiredService<T>();
    var b = scope1.ServiceProvider.GetRequiredService<T>();
    var c = scope2.ServiceProvider.GetRequiredService<T>();

    Console.WriteLine(typeof(T).Name);
    Console.WriteLine($"Same scope: {ReferenceEquals(a, b)}");
    Console.WriteLine($"Different scopes: {ReferenceEquals(a, c)}");
    Console.WriteLine();
}

public sealed class SingletonMarker { }
public sealed class ScopedMarker { }
public sealed class TransientMarker { }