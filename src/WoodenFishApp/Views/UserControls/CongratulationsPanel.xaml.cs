// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.WinUI;
using CommunityToolkit.WinUI.Animations;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using WoodenFishApp.ViewModels;
namespace WoodenFishApp.Views.UserControls;

public sealed partial class CongratulationsPanel : UserControl
{
    private readonly Random _random = new();

    public CongratulationsPanel()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnLoaded;

        CelebrationRoot.DoubleTapped += async (s, e) =>
        {
            OnUnLoaded(s, e);
            OnLoaded(s, e);
            e.Handled = true;
        };
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        var tasks = new List<Task>
        {
            CardAnimation.StartAsync(ContentCard),
            IconAnimation.StartAsync(CongratulationsIcon),
            TitleAnimation.StartAsync(TitleText),
            CountAnimation.StartAsync(CountText)
        };

        await Task.WhenAll(tasks);
        await PlayParticlesAsync();
    }

    private async void OnUnLoaded(object sender, RoutedEventArgs e)
    {
        // 卡片退场
        await CardExitAnimation.StartAsync(ContentCard);

        // 清理粒子
        ClearParticles();
    }


    [GeneratedDependencyProperty]
    public partial CongratulationsViewModel? ViewModel { get; set; }

    private async Task PlayParticlesAsync()
    {
        if (ParticleCanvas.ActualWidth <= 0 || ParticleCanvas.ActualHeight <= 0)
        {
            return;
        }

        var centerX = ParticleCanvas.ActualWidth / 2;
        var centerY = ParticleCanvas.ActualHeight / 2;

        var tasks = new List<Task>();

        for (var i = 0; i < 36; i++)
        {
            tasks.Add(CreateParticleAsync(centerX, centerY));
        }

        await Task.WhenAll(tasks);
    }

    private async Task CreateParticleAsync(double centerX, double centerY)
    {
        var particle = CreateParticle();

        ParticleCanvas.Children.Add(particle);

        var startX = centerX + _random.NextDouble() * 80 - 40;
        var startY = centerY + _random.NextDouble() * 80 - 40;

        Canvas.SetLeft(particle, startX);

        Canvas.SetTop(particle, startY);

        var angle = _random.NextDouble() * Math.PI * 2;

        var distance = 100 + _random.NextDouble() * 240;

        var offsetX = Math.Cos(angle) * distance;

        var offsetY = Math.Sin(angle) * distance;

        var duration = 650 + _random.Next(400);

        await AnimateParticleAsync(particle, offsetX, offsetY, duration);

        ParticleCanvas.Children.Remove(particle);
    }

    private UIElement CreateParticle()
    {
        if (_random.NextDouble() > 0.72)
        {
            return new TextBlock
            {
                Text = "✦",
                FontSize = _random.Next(12, 22),
                Foreground = new SolidColorBrush(ColorHelper.FromArgb(255, 214, 175, 91))
            };
        }

        double size = _random.Next(4, 9);

        return new Ellipse
        {
            Width = size,
            Height = size,
            Fill = new SolidColorBrush(ColorHelper.FromArgb(255, 214, 175, 91))
        };
    }

    private static async Task AnimateParticleAsync(UIElement particle, double offsetX, double offsetY, int duration)
    {
        var animation = new AnimationSet
        {
            IsSequential = true
        };

        animation.Add(new OpacityAnimation
        {
            From = 0,
            To = 1,
            Duration = TimeSpan.FromMilliseconds(80)
        });

        animation.Add(new TranslationAnimation
        {
            From = "0,0,0",
            To = $"{offsetX},{offsetY},0",
            Duration = TimeSpan.FromMilliseconds(duration),
            EasingMode = EasingMode.EaseOut,
            EasingType = EasingType.Cubic
        });

        animation.Add(new OpacityAnimation
        {
            From = 1,
            To = 0,
            Duration = TimeSpan.FromMilliseconds(250)
        });

        await animation.StartAsync(particle);
    }

    private void ClearParticles()
    {
        ParticleCanvas.Children.Clear();
    }
}
