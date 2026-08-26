// Copyright (c) hippieZhou. All rights reserved.

using System.ComponentModel;
using Windows.Foundation.Metadata;

namespace WoodenFishApp.Enums;

public class AppLanguageDescriptionAttribute : DescriptionAttribute
{
    public AppLanguageDescriptionAttribute(string description, string code) :
        base(description) => Code = code;

    public string Code { get; }
}

public enum AppLanguage
{
    [AppLanguageDescription("跟随系统", "")]
    Default,
    [AppLanguageDescription("简体中文", "zh-Hans-CN")]
    Zh_CN,
    [AppLanguageDescription("繁體中文", "zh-Hant-TW")]
    Zh_TW,
    [AppLanguageDescription("English", "en-US")]
    En_US
}
