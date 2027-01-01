namespace BluOsNadRemote.App.Views;

public partial class BrowsePage : BaseContentPage
{
    [Dependency(nameof(BindingContext))]
    internal BrowseViewModel ViewModel => (BrowseViewModel)BindingContext;    

    partial void PreConstruct() => InitializeComponent();

    //Handle device backbutton
    protected override bool OnBackButtonPressed()
    {
        if (ViewModel.HasParent && ViewModel.GoBackCommand.CanExecute(null))
        {
            ViewModel.GoBackCommand.Execute(null);

            return true;
        }

        return base.OnBackButtonPressed();
    }
}
