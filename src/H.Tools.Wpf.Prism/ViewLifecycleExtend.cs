using System.Runtime.CompilerServices;
using System.Windows;

namespace H.Tools.Wpf.Prism;

public interface IViewLoadedAware
{
    void OnViewLoaded(bool isFirstTime);
}

public interface IViewUnloadedAware
{
    void OnViewUnloaded(bool isFirstTime);
}

public static class ViewLifecycleExtend
{
    private static readonly ConditionalWeakTable<object, LoadedState> _state = [];

    private sealed class LoadedState
    {
        public bool HasLoaded;
        public bool HasUnloaded;
    }

    public static void RegisterViewLifecycle(this IContainerRegistry containerRegistry)
    {
        var container = containerRegistry.GetContainer();
        container.RegisterInitializer<FrameworkElement>((element, c) =>
        {
            element.ManualRegisterViewLifecycle();
        });
    }

    public static void ManualRegisterViewLifecycle(this FrameworkElement element)
    {
        if (ViewModelLocator.GetAutoWireViewModel(element) != true)
            return;

        element.Loaded -= OnLoaded;
        element.Unloaded -= OnUnloaded;
        element.Loaded += OnLoaded;
        element.Unloaded += OnUnloaded;
    }

    private static void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement element)
            return;
        if (element.DataContext is not IViewLoadedAware aware)
            return;

        var state = _state.GetOrCreateValue(element.DataContext);
        bool isFirstTime = !state.HasLoaded;
        state.HasLoaded = true;
        state.HasUnloaded = false;

        aware.OnViewLoaded(isFirstTime);
    }

    private static void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement element)
            return;
        if (element.DataContext is not IViewUnloadedAware aware)
            return;

        var state = _state.GetOrCreateValue(element.DataContext);
        bool isFirstTime = !state.HasUnloaded;
        state.HasUnloaded = true;
        state.HasLoaded = false;

        aware.OnViewUnloaded(isFirstTime);
    }
}
