// Copyright (c) hippieZhou. All rights reserved.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace WoodenFishApp.Helpers;

public partial class EnumToIntConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return value is Enum enumValue ? System.Convert.ToInt32(enumValue) : 0;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        if (value is int intValue && targetType.IsEnum)
        {
            return Enum.ToObject(targetType, intValue);
        }

        // 兼容 ComboBox 有时传回的情况
        if (value is int index && parameter is Type enumType && enumType.IsEnum)
        {
            return Enum.ToObject(enumType, index);
        }

        // 返回枚举的默认值
        return Enum.ToObject(targetType, 0);
    }
}
