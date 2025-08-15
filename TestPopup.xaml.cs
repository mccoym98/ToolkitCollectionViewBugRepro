using CommunityToolkit.Maui.Views;
using System.Collections.ObjectModel;

namespace ToolkitCollectionViewBugRepro;

public partial class TestPopup : Popup
{
    public ObservableCollection<string> Items { get; } = new()
    {
        "3/4\" – 1100",
        "1\" – 150",
        "1 1/2\" – 24",
        "1 3/4\" – 15.5",
        "2\" – 8",
        "2 1/2\" – 2",
        "3\" – 0.8",
        "3 1/2\" – 0.34",
        "4\" – 0.2",
        "4 1/2\" – 0.1",
        "5\" – 0.08",
        "6\" – 0.05"
    };

    public TestPopup()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection?.FirstOrDefault();
        System.Diagnostics.Debug.WriteLine($"Selected: {selected ?? "<null>"}");

        // Clear selection so tapping the same row again is possible
        if (sender is CollectionView cv)
            cv.SelectedItem = null;

        this.CloseAsync();
    }

    private void Close_Clicked(object sender, EventArgs e) => this.CloseAsync();
}
