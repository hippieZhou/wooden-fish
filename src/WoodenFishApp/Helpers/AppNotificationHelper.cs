// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace WoodenFishApp.Helpers;

public static class AppNotificationHelper
{
    public static void ShowNotification(string title, string content)
    {
        var notification = new AppNotificationBuilder()
                    .AddText(title)
                    .AddText(content)
                    .BuildNotification();

        AppNotificationManager.Default.Show(notification);
    }
}
