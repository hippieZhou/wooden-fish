// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.Extensions.Options;

namespace WoodenFishApp.Options;

public class LocalSettingsOptions
{
    public string? LocalSettingsFile
    {
        get; set;
    }
}

public class LocalSettingsValidation : IValidateOptions<LocalSettingsOptions>
{
    public ValidateOptionsResult Validate(string? name, LocalSettingsOptions options)
    {
        var result = string.IsNullOrWhiteSpace(options.LocalSettingsFile);
        return result ?
            ValidateOptionsResult.Fail($"{nameof(LocalSettingsOptions)} must be provided and non-empty.") :
            ValidateOptionsResult.Success;
    }
}
