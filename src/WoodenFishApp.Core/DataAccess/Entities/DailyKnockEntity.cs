// Copyright (c) hippieZhou. All rights reserved.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WoodenFishApp.Core.DataAccess.Entities;

public class DailyKnockEntity : BaseEntry
{
    public DateOnly Date { get; set; }

    public int Count { get; set; }
}
