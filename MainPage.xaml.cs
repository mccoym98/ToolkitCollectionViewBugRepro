using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;

namespace ToolkitCollectionViewBugRepro;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OpenPopup_Clicked(object sender, EventArgs e)
    {
        var popup = new TestPopup();
        await this.ShowPopupAsync(popup);
    }
}

