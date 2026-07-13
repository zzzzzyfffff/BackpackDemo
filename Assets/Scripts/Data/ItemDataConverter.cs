using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 工具类,用于将Json数据转换为ItemData
/// </summary> <summary>
/// 
/// </summary>
public static class ItemDataConverter
{

    public static ItemData Convert(ItemConfig config)
    {
        
        if (!System.Enum.TryParse(
                config.type,
                true,
                out ItemType itemType))
        {
            Debug.LogError(
                $"道具 {config.id} 的类型配置错误：{config.type}");

            return null;
        }

        return new ItemData
        {
            Id = config.id,
            Name = config.name,
            Type = itemType,
            Icon = Resources.Load<Sprite>("Icon/"+itemType+"/" + config.icon)
        };
    }
}