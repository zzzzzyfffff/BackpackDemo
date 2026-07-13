using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class ItemViewPool : MonoBehaviour
{
    [Header("对象池配置")]
    [SerializeField] private ItemView itemViewPrefab;
    [SerializeField] private Transform itemViewParent;

    private Queue<ItemView> availableViews=new Queue<ItemView>();

    private void Awake()
    {
        availableViews = new Queue<ItemView>();
    }

    public ItemView Get()
    {
        ItemView view;

        if (availableViews.Count > 0)
        {
            view = availableViews.Dequeue();
        }
        else
        {
            view = Instantiate(
                itemViewPrefab,
                itemViewParent);
        }

        view.transform.SetParent(itemViewParent, false);
        view.gameObject.SetActive(true);

        return view;
    }

    public void Release(ItemView view)
    {
        if (view == null)
        {
            return;
        }

        view.Clear();
        view.gameObject.SetActive(false);

        availableViews.Enqueue(view);
    }
}