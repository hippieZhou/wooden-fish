// Copyright (c) hippieZhou. All rights reserved.

using System;
using System.Collections.Generic;
using System.Text;

namespace WoodenFishApp.Core.DataAccess.Entities;

public abstract class BaseEntry
{
    public virtual Guid Id { get; init; }
    public virtual DateTimeOffset CreatedAt { get; init; }
}
