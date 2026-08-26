// Copyright (c) hippieZhou. All rights reserved.

using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml.Markup;

namespace WoodenFishApp.Extensions;

/// <summary>
/// Localized text extension. 
/// Title="{ext:Resource ResourceKey=CivitaiDownload}"
/// </summary>
[MarkupExtensionReturnType(ReturnType = typeof(string))]
public sealed class ResourceExtension : MarkupExtension
{
    /// <summary>
    /// Resource key.
    /// </summary>
    public string Key { get; set; }

    protected override object ProvideValue() => Key.GetLocalized();
}

