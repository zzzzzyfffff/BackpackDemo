using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
[System.Serializable]
 public class Student
    {
        public int age;
        public string name;
        public Student(int age,string name)
        {
            this.age=age;
            this.name=name;
        }
    }
    public class Zhang
    {
        public string name;
        public int age;
        public bool sex;
        public float testF;
        public double testD;
        public int[] ids;
        public List<int> ids2;
        public Dictionary<int,string> dic1;
        public Dictionary<string,string> dic2;
        public Student s1;
        public List<Student> s2s;
       [SerializeField]
        private int privateI;
        [SerializeField]
        protected int protectedI;
    }
public class Lesson1 : MonoBehaviour
{
   
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //指定路径存，路径要存在
        File.WriteAllText(Application.persistentDataPath+"/Test.json","张三的学习项目");
        print(Application.persistentDataPath);
        //在指定路径读取
        string str=File.ReadAllText(Application.persistentDataPath+"/Test.json");
        print(str);

        Zhang t=new Zhang();
        t.age=18;
        t.name="张三";
        t.dic1=new Dictionary<int, string>(){{1,"122"},{2,"234"}};
        t.dic2=new Dictionary<string, string>(){{"1","122"},{"2","234"}};
        t.ids=new int[]{1,2,3,4};
        t.s1=new Student(1,"张三");
        t.s2s=new List<Student>(){new Student(2,"李四"),new Student(3,"王五")};
        t.testD=1.4;
        t.testF=2.6f;
        //序列化：将数据对象转化为字节序列（一个json格式的字符串）
       string jsonStr= JsonUtility.ToJson(t);
       File.WriteAllText(Application.persistentDataPath+"/Zhang.Json",jsonStr);
       jsonStr=File.ReadAllText(Application.persistentDataPath+"/Zhang.Json");
       Zhang z=JsonUtility.FromJson<Zhang>(jsonStr);
       int x=2;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
