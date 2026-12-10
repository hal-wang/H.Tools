namespace H.Tools.Wpf.Prism;

public interface IInitializeAware
{
    abstract void Initialize();
}

public static class InitializeAwareExtend
{
    private static readonly List<WeakReference<IInitializeAware>> _initializedList = [];
    public static void RegisterInitializeAware(this IContainerRegistry containerRegistry)
    {
        var container = containerRegistry.GetContainer();
        container.RegisterInitializer<IInitializeAware>((s, c) =>
        {
            _initializedList.RemoveAll(x => !x.TryGetTarget(out _));
            if (_initializedList.Any(x => x.TryGetTarget(out var target) && target == s))
            {
                return;
            }

            _initializedList.Add(new WeakReference<IInitializeAware>(s));
            s.Initialize();
        });
    }
}
