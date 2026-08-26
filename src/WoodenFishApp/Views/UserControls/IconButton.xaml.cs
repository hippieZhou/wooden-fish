using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml.Controls;
using System.Windows.Input;

namespace WoodenFishApp.Views.UserControls;

public sealed partial class IconButton : UserControl
{
    public IconButton()
    {
        InitializeComponent();
    }

    [GeneratedDependencyProperty]
    public partial ICommand? Command { get; set; }

    [GeneratedDependencyProperty]
    public partial string? Glyph { get; set; }

    [GeneratedDependencyProperty]
    public partial string? Text { get; set; }
}
