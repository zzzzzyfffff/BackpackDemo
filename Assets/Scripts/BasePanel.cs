using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BasePanel<T> : MonoBehaviour where T:MonoBehaviour
{

    private static T instance;
    public static T Instance=>instance;
    
    void Awake(){
       instance= this as T;
    }
    void Start()
    {
        Init();
        //隐藏自己
        HideMe();
    }
public abstract void Init();

public virtual void ShowMe()
    {
        gameObject.SetActive(true); 
    }

    public virtual void HideMe()
    {
        gameObject.SetActive(false);
    }
    
}
