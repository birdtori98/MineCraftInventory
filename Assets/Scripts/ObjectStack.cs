using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class ObjectStack : MonoBehaviour
{
    public static ObjectData emptyObj;//Emptyを参照出来るように保存
    static bool initialized = false;

    public Image objIcon;
    public TextMeshProUGUI tmpText;
    public ObjectData obj;
    public int num=0;

    
    void Awake(){
        if(!initialized) {
            emptyObj = Resources.Load<ObjectData>("ObjectData/Empty");
            initialized = true;
        }
        this.UpdateView();
    }

    //Emptyかどうかを返す
    public bool IsEmpty(){
        return (obj == emptyObj);
    }

    //スタックの見た目を更新
    public void UpdateView()
    {
        
        if(num > 0) {
            tmpText.text = $"{num}";
        }
        else{
            obj = emptyObj;
            tmpText.text = "";
        }
        objIcon.sprite = obj.icon;
    }
}
