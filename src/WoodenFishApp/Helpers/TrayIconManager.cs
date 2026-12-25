// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.WinUI;
using DesktopFlyouts;
using Microsoft.UI.Dispatching;
using Windows.ApplicationModel;
using WoodenFishApp.Views;

namespace WoodenFishApp.Helpers;

internal sealed partial class TrayIconManager : IDisposable
{
    private static readonly Lazy<TrayIconManager> _default = new(() => new TrayIconManager());
    internal static TrayIconManager Default => _default.Value;

    internal SystemTrayIcon? SystemTrayIcon { get; private set; }
    internal DesktopFlyout? DesktopFlyout { get; private set; }
    internal DispatcherQueue _dispatcherQueue { get; private set; }

    private bool _disposed;

    private TrayIconManager()
    {
        DesktopFlyout = new TrayFlyout();

        SystemTrayIcon = new SystemTrayIcon(
            Path.Combine(Package.Current.InstalledLocation.Path, "Assets\\WindowIcon.ico"),
            "AppDisplayName".GetLocalized(),
            new("28DE460A-8BD6-4539-A406-5F685584FD4A"));
        SystemTrayIcon.LeftClicked += SystemTrayIcon_LeftClicked;

        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
    }

    internal void RequestShow()
    {
        _dispatcherQueue.TryEnqueue(() =>
        {
            SystemTrayIcon.IsVisible = true;
            SystemTrayIcon.Show();
        });
    }

    internal void RequestHide()
    {
        _dispatcherQueue.TryEnqueue(() =>
        {
            SystemTrayIcon.IsVisible = false;
            SystemTrayIcon.Destroy();
        });
    }

    private void ToggleFlyout()
    {
        if (DesktopFlyout is null)
            return;

        if (DesktopFlyout.TransitionState is not DesktopFlyoutTransitionState.Closed)
        {
            DesktopFlyout.Hide();
        }
        else
        {
            if (SystemTrayIcon is not null &&
                DesktopFlyout.TryShow(DesktopFlyoutPosition.ForTrayIcon(SystemTrayIcon)))
            {
                return;
            }

            DesktopFlyout.Show(DesktopFlyoutPosition.InWorkArea(
                DesktopFlyoutWorkAreaPosition.BottomRight,
                DesktopFlyoutMonitorSelection.Cursor,
                DesktopFlyoutPopupDirection.Vertical));
        }
    }

    private void SystemTrayIcon_LeftClicked(object? sender, MouseEventReceivedEventArgs e)
    {
        ToggleFlyout();
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        SystemTrayIcon?.LeftClicked -= SystemTrayIcon_LeftClicked;
        SystemTrayIcon?.Dispose();
        DesktopFlyout?.Dispose();

        SystemTrayIcon = null;
        DesktopFlyout = null;
    }
}
