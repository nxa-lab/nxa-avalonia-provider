
using Avalonia.Controls;
using Avalonia.LogicalTree;

namespace Nxa.Avalonia.Provider;

public static class ControlExtensions
{
    public static T? FetchProvidedValue<T>(this Control control)
    {
        var parent = control.GetLogicalParent();

        while (parent != null)
        {
            if (parent is ProviderHost providerHost &&
                providerHost.TryGetValue<T>(out var value))
                return value;

            parent = parent.GetLogicalParent();
        }

        throw new InvalidOperationException(
            $"No provider found for type {typeof(T).Name}");
    }

    public static T? FetchProvidedFactoryValue<T>(this Control control)
    {
        var parent = control.GetLogicalParent();

        while (parent != null)
        {
            if (parent is ProviderHost providerHost &&
                providerHost.TryGetFactoryValue<T>(out var value))
                return value;

            parent = parent.GetLogicalParent();
        }

        throw new InvalidOperationException(
            $"No provider factory found for type {typeof(T).Name}");
    }

    public static T? TryFetchProvidedValue<T>(this Control control)
    {
        var parent = control.GetLogicalParent();

        while (parent != null)
        {
            if (parent is ProviderHost providerHost &&
                providerHost.TryGetValue<T>(out var value))
                return value;

            parent = parent.GetLogicalParent();
        }

        return default;
    }

    public static T? TryFetchProvidedFactoryValue<T>(this Control control)
    {
        var parent = control.GetLogicalParent();

        while (parent != null)
        {
            if (parent is ProviderHost providerHost &&
                providerHost.TryGetFactoryValue<T>(out var value))
                return value;

            parent = parent.GetLogicalParent();
        }

        return default;
    }
}
