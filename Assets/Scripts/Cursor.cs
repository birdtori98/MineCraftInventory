using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using System.Collections.Generic;

public class Cursor : MonoBehaviour
{
    public static int targetIdx = -1;

    private List<ObjectStack> _objList = new List<ObjectStack>();
    private ObjectStack _cursorStack;
    private ObjectStack _targetStack;
    private ObjectData _originalObj;

    private bool _leftHolding = false;
    private bool _rightHolding = false;
    private int _originalNum = 0;
    private int _touchCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _cursorStack = gameObject.GetComponent<ObjectStack>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Input.mousePosition;

        if (targetIdx == -1)
            return;
        else
            _targetStack = Inventory.objArray[targetIdx];

        //左クリック長押し
        if (Input.GetMouseButtonDown(0) && !_cursorStack.IsEmpty() && _targetStack.IsEmpty())
        {
            _leftHolding = true;
            //分割するオブジェクトを保存
            _originalObj = _cursorStack.obj;
            _originalNum = _cursorStack.num;
        }
        if (Input.GetMouseButton(0) && _leftHolding && _targetStack.IsEmpty())
        {
            _objList.Add(_targetStack);
            var l = DivideInt(_originalNum, _objList.Count); //数を均等に割り振る
            for (int i = 0; i < l.Count; i++)
            {
                var stack = _objList[i];
                stack.obj = _originalObj;
                stack.num = l[i];

                stack.UpdateView();
            }
            _cursorStack.num = 0;
            _cursorStack.UpdateView();
        }

        //左クリック
        if (Input.GetMouseButtonUp(0))
        {
            if (_leftHolding)
            {
                //長押し終了
                _leftHolding = false;
                _objList.Clear();
            }
            else
            {
                //同じオブジェクトなら吸収
                if (_cursorStack.obj == _targetStack.obj)
                {
                    _targetStack.num += _cursorStack.num;
                    _cursorStack.num = 0;
                }
                //違うオブジェクトならスワップ
                else
                {
                    (_cursorStack.obj, _targetStack.obj) = (_targetStack.obj, _cursorStack.obj);
                    (_cursorStack.num, _targetStack.num) = (_targetStack.num, _cursorStack.num);
                }
            }

            //ダブルクリック判定
            _touchCount++;
            Invoke("DoubleClick", 0.3f);
        }

        //右クリック長押し
        if (Input.GetMouseButton(1) && (!_cursorStack.IsEmpty()) && (_targetStack.IsEmpty()))
        {
            _targetStack.obj = _cursorStack.obj;
            _targetStack.num = 1;
            _cursorStack.num -= 1;
            _rightHolding = true;
        }
        if (Input.GetMouseButtonUp(1))
        {
            if (!_rightHolding)
            {
                if (_cursorStack.IsEmpty())
                {
                    _cursorStack.obj = _targetStack.obj;
                    _cursorStack.num = (int)(_targetStack.num + 1) / 2;
                    _targetStack.num -= _cursorStack.num;
                }
                else if (_cursorStack.obj == _targetStack.obj)
                {
                    _targetStack.num += 1;
                    _cursorStack.num -= 1;
                }
            }
            _rightHolding = false;
        }

        //viewの更新
        _cursorStack.UpdateView();
        _targetStack.UpdateView();
    }

    //ダブルクリック処理
    void DoubleClick()
    {
        if (_touchCount != 2 || _cursorStack.obj == ObjectStack.emptyObj)
        {
            _touchCount = 0;
            return;
        }
        else
        {
            _touchCount = 0;
        }

        foreach (ObjectStack invStack in Inventory.objArray)
        {
            //カーソルに吸収
            if (invStack.obj == _cursorStack.obj)
            {
                _cursorStack.num += invStack.num;
                invStack.num = 0;
                invStack.UpdateView();
            }
        }
        _cursorStack.UpdateView();
    }

    //整数をdivisor個に分ける
    List<int> DivideInt(int dividend, int divisor)
    {
        int q = dividend / divisor;
        int r = dividend % divisor;

        List<int> result = Enumerable.Range(0, divisor).Select(x => q + (x < r ? 1 : 0)).ToList();

        return result;
    }
}
