using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
/// <summary>
/// 数据配置类,保存从Json中读取的数据
/// </summary> <summary>
/// 
/// </summary>

[Serializable]
public class ItemConfig
{
    public int id;
    public string name;
    public string type;
    public string icon;
}

[Serializable]
public class ItemConfigCollection
{
    public ItemConfig[] items;
}