// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.WinUI;
using Microsoft.UI.Dispatching;

namespace WoodenFishApp.Services.Impl;

public class Dispatcher(DispatcherQueue dispatcherQueue) : IDispatcher
{
    public async Task EnqueueAsync(Action callback, DispatcherQueuePriority priority = DispatcherQueuePriority.Normal)
    {
        await dispatcherQueue.EnqueueAsync(callback, priority);
    }

    public bool TryEnqueue(DispatcherQueueHandler callback, DispatcherQueuePriority priority = DispatcherQueuePriority.Normal)
    {
        return dispatcherQueue.TryEnqueue(priority, callback);
    }
}
