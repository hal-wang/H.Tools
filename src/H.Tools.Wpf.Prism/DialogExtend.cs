namespace H.Tools.Wpf.Prism;

public static class DialogExtend
{
    private static async Task<IDialogResult> ShowInternalAsync(Action<Action<IDialogResult>> fn)
    {
        IDialogResult dialogResult = null!;
        var are = new AutoResetEvent(false);
        var task = Task.Run(() =>
        {
            are.WaitOne();
        });

        void Callback(IDialogResult r)
        {
            dialogResult = r;
            are.Set();
            are.Dispose();
        }
        fn(Callback);

        await task;
        return dialogResult;
    }

    public static async Task<IDialogResult> ShowAsync(this IDialogService dialogService, string name, IDialogParameters parameters, string windowName)
    {
        return await ShowInternalAsync((cb) => dialogService.Show(name, parameters, cb, windowName));
    }

    public static async Task<IDialogResult> ShowAsync(this IDialogService dialogService, string name, IDialogParameters parameters)
    {
        return await ShowInternalAsync((cb) => dialogService.Show(name, parameters, cb));
    }

    public static async Task<IDialogResult> ShowAsync(this IDialogService dialogService, string name, string windowName)
    {
        return await ShowInternalAsync((cb) => dialogService.Show(name, new DialogParameters(), cb, windowName));
    }

    public static async Task<IDialogResult> ShowAsync(this IDialogService dialogService, string name)
    {
        return await ShowInternalAsync((cb) => dialogService.Show(name, cb));
    }
}
