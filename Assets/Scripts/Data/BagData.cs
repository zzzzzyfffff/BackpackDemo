using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BagData
{
    private readonly List<ItemData> allItems =
        new List<ItemData>();

    private readonly Dictionary<ItemType, List<int>>
        categoryIndices =
            new Dictionary<ItemType, List<int>>();

    public List<ItemData> AllItems => allItems;

    public List<int> GetIndices(ItemType type)
    {
        return categoryIndices[type];
    }

    public void Init()
    {
        allItems.Clear();
        categoryIndices.Clear();

        List<ItemConfig> configList =
            JsonMgr.Instance.LoadData<List<ItemConfig>>(
                "allItems");

        Debug.Log($"读取到 {configList.Count} 条道具配置");

        foreach (ItemConfig config in configList)
        {
            ItemData itemData =
                ItemDataConverter.Convert(config);

            if (itemData == null)
            {
                continue;
            }

            allItems.Add(itemData);

            if (!categoryIndices.ContainsKey(itemData.Type))
            {
                categoryIndices[itemData.Type] =
                    new List<int>();
            }

            categoryIndices[itemData.Type].Add(
                allItems.Count - 1);
        }
    }
}