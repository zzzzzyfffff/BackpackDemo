using UnityEngine;
using LitJson;
using System.IO;
public enum JsonType
{
    JsonUtlity,
    LitJson,
}
public class JsonMgr 
{
   private static JsonMgr instance=new JsonMgr();
   public  static JsonMgr Instance=>instance;
   private JsonMgr()
    {
        
    }
   public void SaveData(object data,string fileName, JsonType type=JsonType.LitJson)
    {
        string path=Application.persistentDataPath+"/"+fileName+".json";
        string str="";
        switch (type)
        {
            case JsonType.LitJson:
             str=LitJson.JsonMapper.ToJson(data);
            File.WriteAllText(path,str);
            break;
            case JsonType.JsonUtlity:
             str=JsonUtility.ToJson(data);
              File.WriteAllText(path,str);
            break;
        }
        
    }
    public T LoadData<T>(string fileName,JsonType type=JsonType.LitJson) where T:new()
    {
         string path=Application.streamingAssetsPath+"/"+fileName+".json";
        if (!File.Exists(path))
        {
            path=Application.persistentDataPath+"/"+fileName+".json";
        }
        if (!File.Exists(path))
        {
            return new T();
        }
        T data=default(T);
        string str="";
        switch (type)
        {
            case JsonType.LitJson:
             str=File.ReadAllText(path);
            data=LitJson.JsonMapper.ToObject<T>(str);
            break;
            case JsonType.JsonUtlity:
            str=File.ReadAllText(path);
            data=JsonUtility.FromJson<T>(str);
            break;
        }

        
        return data;
    }
}
