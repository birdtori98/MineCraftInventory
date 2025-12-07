using UnityEngine;
using UnityEngine.EventSystems;

public class Inventory : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    const int inventoryNum = 52;

    public static ObjectStack[] objArray = new ObjectStack[inventoryNum];//インベントリ全体の管理

    private int idx = 0;//自身のインベントリ番号

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        idx = transform.GetSiblingIndex();
        objArray[idx] = gameObject.GetComponent<ObjectStack>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Cursor.targetIdx = idx;//カーソルの対象を指定
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Cursor.targetIdx = -1;
    }
}
