using UnityEngine;
using System.Collections.Generic;
using System.IO;
using LitJson;
 public class Student2
    {
        public int age;
        public string name;
        public Student2(int age,string name)
        {
            this.age=age;
            this.name=name;
        }
    }
    public class Zhang2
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
        public List<Student2> s2s;
       [SerializeField]
        private int privateI=1;
        
        protected int protectedI=2;
    }
public class Lesson2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
        //序列化
       string jsonStr= LitJson.JsonMapper.ToJson(t);
       File.WriteAllText(Application.persistentDataPath+"/Zhang.json",jsonStr);
       print(Application.persistentDataPath);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
