// Copyright (c) hippieZhou. All rights reserved.

namespace WoodenFishApp.Core.DataAccess.Entities;

public class DailyKnockEntity : BaseEntry
{
    public DateOnly Date { get; set; }

    public int Count { get; set; }
}
