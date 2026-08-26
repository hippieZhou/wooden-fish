// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.WinUI;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System.Windows.Input;

namespace WoodenFishApp.Views.UserControls;

public sealed partial class FishPanel : UserControl
{
    public FishPanel()
    {
        InitializeComponent();
    }

    [GeneratedDependencyProperty(DefaultValue = "功德 +1")]
    public partial string? MeritText { get; set; }

    [GeneratedDependencyProperty(DefaultValue = 60D)]
    public partial double MeritVerticalOffset { get; set; }

    [GeneratedDependencyProperty]
    public partial ICommand? KnockCommand { get; set; }

    public void ShowMeritAnimation()
    {
        var text = CreateMeritText(MeritText);

        MeritCanvas.Children.Add(text);

        PositionMeritText(text);

        // 只启动一次
        _ = PlayMeritAnimationAsync(text);
    }

    private static TextBlock CreateMeritText(string meritText)
    {
        var text = new TextBlock
        {
            Text = meritText,
            FontSize = 24,
            FontWeight = FontWeights.SemiBold,
            Foreground = new SolidColorBrush(ColorHelper.FromArgb(255, 191, 145, 64)),
            IsHitTestVisible = false
        };
        VisualExtensions.SetNormalizedCenterPoint(text, "0.5,0.5");

        return text;
    }

    /// <summary>
    /// 设置功德文字初始位置。
    /// </summary>
    private void PositionMeritText(TextBlock text)
    {
        /*
         * 先计算 TextBlock 实际尺寸。
         */
        text.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));

        var textWidth = text.DesiredSize.Width;

        var textHeight = text.DesiredSize.Height;

        /*
         * MeritCanvas 的中心 X。
         */
        var centerX = MeritCanvas.ActualWidth / 2;

        /*
         * 木鱼顶部。
         *
         * 当前木鱼：
         *
         * Width  = 320
         * Height = 320
         *
         * 并且位于 Grid 中央。
         */
        var fishTop = (MeritCanvas.ActualHeight - 320) / 2;

        /*
         * 让「功德 +1」
         * 水平居中于木鱼。
         */
        var x = centerX - (textWidth / 2);

        /*
         * 放在木鱼正上方。
         */
        var y = fishTop - textHeight + MeritVerticalOffset;

        Canvas.SetLeft(text, x);

        Canvas.SetTop(text, y);
    }


    /// <summary>
    /// 播放功德动画。
    /// </summary>
    private async Task PlayMeritAnimationAsync(TextBlock text)
    {
        try
        {
            /*
             * StartAsync 会等待动画执行完成。
             */
            await MeritAnimation.StartAsync(text);
        }
        finally
        {
            /*
             * 动画结束以后删除 TextBlock。
             */
            MeritCanvas.Children.Remove(text);
        }
    }
}
