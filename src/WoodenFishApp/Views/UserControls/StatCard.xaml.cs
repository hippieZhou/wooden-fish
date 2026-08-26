using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace WoodenFishApp.Views.UserControls;

public sealed partial class StatCard : UserControl
{
    public StatCard()
    {
        InitializeComponent();
    }

    [GeneratedDependencyProperty]
    public partial string? Glyph { get; set; }

    [GeneratedDependencyProperty]
    public partial Brush? Glyphground { get; set; }

    [GeneratedDependencyProperty]
    public partial int Count { get; set; }

    [GeneratedDependencyProperty]
    public partial string? Text { get; set; }
}
