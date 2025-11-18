using Microsoft.Extensions.DependencyInjection;

namespace VisualEditor.Core.DependencyInjection;

/// <summary>
/// Contract for feature modules to register their dependencies without creating tight coupling.
/// </summary>
public interface IServiceModule
{
    void ConfigureServices(IServiceCollection services);
}
