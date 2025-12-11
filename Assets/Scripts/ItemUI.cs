using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ItemUI : MonoBehaviour
{
    public GameObject item;
    public bool isPackUI;
    public Player player;
    public mainUI mainUI;
    public ToolUI toolUI;
   

    //Unity 消息10个引用
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
        mainUI = GameObject.Find("mainUI").GetComponent<mainUI>();
        toolUI = mainUI.transform.Find("toolUI").GetComponent<ToolUI>();
    }


public void Click_this()
    {
        if (isPackUI == false)
        {
            player.selectTool = transform.GetSiblingIndex()+1;
            Debug.Log("点击选择了工具: " + (item != null ? item.name : "null"));
        }
    }
    public void BeginDrag()
    {
        mainUI.itemimage.gameObject.SetActive(true);
        mainUI.itemimage.GetComponent<Image>().sprite=item.GetComponent<ItemBase>().icon;
        mainUI.dragItem = item;
    }
    public void OnDrag()
    {

    }
    public void OverDrag()
    {
        mainUI.itemimage.gameObject.SetActive(false);
        if (mainUI.targetItemUI != null && mainUI.targetItemUI != this)
        {
            if (mainUI.targetItemUI.GetComponent<ItemUI>().isPackUI)
            {
                if (isPackUI)
                {
                    
                }
                else
                {
                    int index = transform.GetSiblingIndex();
                    switch (index)
                    {
                        case 0:
                            player.tool1 = null;
                            break;
                        case 1:
                            player.tool2 = null;
                            break;
                        case 2:
                            player.tool3 = null;
                            break;
                        case 3:
                            player.tool4 = null;
                            break;
                        case 4:
                            player.tool5 = null;
                            break;
                    }
                    mainUI.GetItemToPack(item);
                    item = null;
                }
            }
            else
            {
                if (isPackUI)
                {
                    item.transform.SetParent(player.tool_transform);
                    int index = mainUI.targetItemUI.transform.GetSiblingIndex();
                    mainUI.GetItemToTool(item, index, false, 0);
                }
                else
                {
                    int index = mainUI.targetItemUI.transform.GetSiblingIndex();
                    int index2 = transform.GetSiblingIndex();
                    mainUI.GetItemToTool(item, index, true, index2);
                }

            }
            mainUI.RefreshPack();
            toolUI.Refresh();
        }
    }
    public void PointEnter()
    {
        mainUI.targetItemUI = gameObject;
    }
    public void PointExit()
    {
        mainUI.targetItemUI = null;
    }
}
