using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemView : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private Button itemButton;
    [SerializeField] private Text itemName;

    private ItemData currentItem;

    private void Awake()
    {
        itemButton.onClick.AddListener(OnItemClicked);
    }

    public void Bind(ItemData item)
    {
        currentItem = item;

        itemIcon.sprite = item.Icon;
        itemIcon.enabled = item.Icon != null;
        itemName.text = item.Name;
        
    }

    public void Clear()
    {
        currentItem = null;

        itemIcon.sprite = null;
        itemIcon.enabled = false;
        itemName.text = string.Empty;
        
    }

    private void OnItemClicked()
    {
        if (currentItem == null)
        {
            return;
        }

        Debug.Log(
            $"道具ID：{currentItem.Id}，道具名称：{currentItem.Name}");
    }

    private void OnDestroy()
    {
        itemButton.onClick.RemoveListener(OnItemClicked);
    }
}