using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonController : MonoBehaviour
{
    private SpriteRenderer SR;          // 引用当前物体的SpriteRenderer组件

    public Sprite defaultImage;         // 默认状态下显示的图片
    public Sprite pressedImage;         // 按下时显示的图片

    public KeyCode keyToPress;          // 关联的键盘按键（例如 KeyCode.A, KeyCode.D 等）

    void Start()
    {
        SR = GetComponent<SpriteRenderer>();  // 获取自身挂载的SpriteRenderer组件
    }

    void Update()
    {
        // 当按键被按下的那一帧
        if (Input.GetKeyDown(keyToPress))
        {
            SR.sprite = pressedImage;      // 切换为按下图片
        }
        // 当按键被松开的哪一帧
        if (Input.GetKeyUp(keyToPress))
        {
            SR.sprite = defaultImage;      // 恢复默认图片
        }
    }
}