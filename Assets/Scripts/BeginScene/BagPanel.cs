using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BagPanel : BasePanel<BagPanel>
{
   

   [SerializeField] private Button btnClose;
   [SerializeField] private Toggle togAll;
   [SerializeField] private Toggle togEquip;
   [SerializeField] private Toggle togGoods;
      [SerializeField]  private ItemViewPool itemViewPool;
    private BagData bagData;
    

    private List<ItemView> activeViews;

    public void ShowAll()
    {
        // 回收当前格子
        for(int i = 0; i < activeViews.Count; i++)
        {
            itemViewPool.Release(activeViews[i]);
        }
        activeViews.Clear();
        // 遍历 bagData.AllItems
        for(int i = 0; i < bagData.AllItems.Count; i++)
        {
            var itemData = bagData.AllItems[i];
            // 从对象池取出格子并绑定数据
            var itemView = itemViewPool.Get();
            itemView.Bind(itemData);
            activeViews.Add(itemView);
        }
        
    }

    public void ShowCategory(ItemType type)
    {
        // 回收当前格子
        for(int i = 0; i < activeViews.Count; i++)
        {
            itemViewPool.Release(activeViews[i]);
        }
        activeViews.Clear();
        // 获取分类索引
        var indices = bagData.GetIndices(type);
        // 根据索引取得 ItemData
        for(int i = 0; i < indices.Count; i++)
        {
            var index = indices[i];
            var itemData = bagData.AllItems[index];
            // 从对象池取得 ItemView 并绑定
            var itemView = itemViewPool.Get();
            itemView.Bind(itemData);
            activeViews.Add(itemView);
        }
        
    }
    public override void Init()
    {
        btnClose.onClick.AddListener(() =>
        {
            HideMe();
        });
        togAll.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                ShowAll();
            }
        });
        togEquip.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                ShowCategory(ItemType.Equipment);
            }
        });
        togGoods.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                ShowCategory(ItemType.Goods);
            }
        });

       //初始化背包数据
       bagData = new BagData();
       bagData.Init();
       
         activeViews = new List<ItemView>();
        ShowAll();

    }
    public override void HideMe()
    {
        //清空数据
         for(int i = 0; i < activeViews.Count; i++)
        {
            itemViewPool.Release(activeViews[i]);
        }
        activeViews.Clear();
        base.HideMe();

    }
    public override void ShowMe()
    {
        base.ShowMe();
        ShowAll();
    }
}
