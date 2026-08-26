// Copyright (c) hippieZhou. All rights reserved.

namespace WoodenFishApp.Services;

public interface IActivationService
{
    Task ActivateAsync(object activationArgs);
}
