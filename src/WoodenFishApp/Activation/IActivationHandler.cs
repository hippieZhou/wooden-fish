// Copyright (c) hippieZhou. All rights reserved.

namespace WoodenFishApp.Activation;

public interface IActivationHandler
{
    bool CanHandle(object args);

    Task HandleAsync(object args);
}
