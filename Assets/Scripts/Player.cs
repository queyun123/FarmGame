using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;

public class Player : MonoBehaviour
{
    public float speed;
    private Animator ani;
    public playerState state=playerState.idle;
    public angle playerangle = angle.front;
    
    public GameObject tool1;
    public GameObject tool2;
    public GameObject tool3;
    public GameObject tool4;
    public GameObject tool5;
    
    public int selectTool;
    public GameObject selectObject;
    public ToolUI toolUI;
    public GameObject Get_UI;
    public Transform itemList_transform;
    public Transform tool_transform;
    public int Money=100;
    public enum playerState
    {
        idle,
        walk,
        farm
    }
    public enum angle
    {
        front,
        back,
        side
    }

    // Start is called before the first frame update
    void Start()
    {
        ani = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float hmove = Input.GetAxis("Horizontal");
        float vmove = Input.GetAxis("Vertical");
        Vector2 move= new Vector2(hmove, vmove).normalized*speed;
        GetComponent<Rigidbody2D>().velocity = move;
        if (hmove != 0) // 玩家处于横向移动（侧边朝向）
        {
            if (playerangle != angle.side)
            {
                playerangle = angle.side;
                ani.SetTrigger("side");
            }
            // 横向朝向切换（左右翻转）
            transform.localScale = hmove > 0 ? new Vector3(1, 1, 1) : new Vector3(-1, 1, 1);
        }
        else // 垂直朝向
        {
            if (vmove > 0) // 背部朝向
            {
                if (playerangle != angle.back)
                {
                    playerangle = angle.back;
                    ani.SetTrigger("back");
                }
            }

            if (vmove < 0) // 正面朝向
            {
                if (playerangle != angle.front)
                {
                    playerangle = angle.front;
                    ani.SetTrigger("front"); // 修正原代码的触发器错误
                }
            }
        }
        if (GetComponent<Rigidbody2D>().velocity == new Vector2(0, 0)) {
            if (state != playerState.idle)
            {
                ani.SetBool("iswalk", false);
                state = playerState.idle;
            }
        }
        else
        {
            if (state == playerState.idle)
            {
                ani.SetBool("iswalk", true);
                state = playerState.walk;
            }
        }
       
        
       
    }
    private void Update() {
        if (Input.GetMouseButtonDown(0))
        {
            selectObject = null;
            if (EventSystem.current.IsPointerOverGameObject())
            {
                // 如果点击在 UI 上，不执行工具使用
                return;
            }
            switch (selectTool)
            {
                case 1:
                    if (tool1 != null)
                    {
                        selectObject = tool1;
                    }
                    break;
                case 2:
                    if (tool2 != null)
                    {
                        selectObject = tool2;
                    }
                    break;
                case 3:
                    if (tool3 != null)
                    {
                        selectObject = tool3;
                    }
                    break;
                case 4:
                    if (tool4 != null)
                    {
                        selectObject = tool4;
                    }
                    break;
                case 5:
                    if (tool5 != null)
                    {
                        selectObject = tool5;
                    }
                    break;
            }
            if (selectObject != null)
            {
                selectObject.GetComponent<ItemBase>().UseItem();
            }

        }
    }
   
}
