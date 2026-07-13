using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MainPanel : BasePanel<MainPanel>
{
    public Button btnRole;

    public override void Init()
    {
        btnRole.onClick.AddListener(() =>
        {
            BagPanel.Instance.ShowMe();
        });
    }
}
