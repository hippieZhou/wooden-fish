// Copyright (c) hippieZhou. All rights reserved.

using System;
using System.Collections.Generic;
using System.Text;

namespace WoodenFishApp.Core.DataAccess.Entities;

public class AppSettingEntity
{
    public string Key { get; set; } = string.Empty;

    public string? Value { get; set; }
}
