// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.UI.Dispatching;

namespace WoodenFishApp.Services;

public interface IDispatcher
{
    Task EnqueueAsync(Action callback, DispatcherQueuePriority priority = DispatcherQueuePriority.Normal);
    bool TryEnqueue(DispatcherQueueHandler callback, DispatcherQueuePriority priority = DispatcherQueuePriority.Normal);
}
