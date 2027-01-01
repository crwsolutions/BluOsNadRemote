namespace BluOsNadRemote.App.Views;

public class BaseContentPage : ContentPage
{
    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        var viewmodel = BindingContext as BaseRefreshViewModel;

        if (viewmodel?.IsBusy == false)
        {
            Debug.WriteLine("protected override void OnNavigatedTo");
            viewmodel.IsBusy = true;
        }

        base.OnNavigatedTo(args);
    }

    protected override async void OnDisappearing()
    {
        if (BindingContext is IDisposable disposable)
        {
            Debug.WriteLine("protected override void OnDisappearing: Dispose()");
            disposable.Dispose();
        }

        if (BindingContext is IAsyncDisposable asyncDisposable)
        {
            Debug.WriteLine("protected override void OnDisappearing: DisposeAsync()");
            await asyncDisposable.DisposeAsync();
        }

        base.OnDisappearing();
    }
}
