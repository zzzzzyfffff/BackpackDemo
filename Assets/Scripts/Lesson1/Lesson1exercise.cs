using System.Collections.Generic;
using System.IO;
using UnityEngine;
[System.Serializable]
public class Item
{
    public int id;
    public int num;
    public Item(int id,int num){
        this.id=id;
        this.num=num;
    }
}
public class PlayerInfo
{
    public string name;
    public int atk;
    public int def;
    public float moveSpeed;
    public double roundSpeed;
    public Item weapon;
    public List<int> listInt;
    public List<Item> itemList;
    [SerializeField]
    public Dictionary<int ,Item> itemDic;
    [SerializeField]
    public Dictionary<string ,Item> itemDic2;
    private int privateI=1;
    protected int protectedI=2;
}
public class Lesson1exercise : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SaveData(PlayerInfo info,string name)
    {
        string str=JsonUtility.ToJson(info);
        File.WriteAllText(Application.persistentDataPath+"/"+name+".json",str);
    }
    public T LoadData<T>(string name)
    {
        string str=File.ReadAllText(Application.persistentDataPath+"/"+name+".json");
        T t=JsonUtility.FromJson<T>(str);
        return t;
    }
}
