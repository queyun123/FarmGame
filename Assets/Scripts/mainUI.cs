using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class mainUI : MonoBehaviour
{
    public GameObject pack; //背包
    public GameObject pack_item;//背包项目预制体
    public Transform pack_content;//背包项目容器
    public Player player;//玩家
    public Transform itemimage;
    public GameObject dragItem;
    public GameObject targetItemUI;
    public List<GameObject> selectUIList;
    void Start()
    {
        pack.SetActive(false);
    }
    private void Update()
    {
        if (itemimage.gameObject.activeSelf)
        {
            itemimage.position = Input.mousePosition;
        }
    }
    public void Click_OpenPack()//打开背包
    {
        pack.SetActive(true);
        RefreshPack();
    }

    public void Click_ClosePack()//关闭背包
    {
        pack.SetActive(false);
    }
    public void RefreshPack()//刷新背包
    {
        if (pack_content.childCount > 0)
        {
            foreach (Transform item in pack_content)
            {
                Destroy(item.gameObject);
            }
        }

        if (player.itemList_transform.childCount > 0)
        {
            foreach (Transform itemObject in player.itemList_transform)
            {
                GameObject newItem = Instantiate(pack_item, pack_content);
                ItemUI iUi = newItem.GetComponent<ItemUI>();
                iUi.item = itemObject.gameObject;
                ItemBase iBase = itemObject.GetComponent<ItemBase>();
                newItem.transform.GetChild(0).GetComponent<Image>().sprite = iBase.icon;
                newItem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = iBase.itemName;
                newItem.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = iBase.number.ToString();
            }
        }


    }
    public void GetItemToPack(GameObject item)
    {
        bool playerhavethisitem = false;
        GameObject playerselfitem = null;
        foreach (Transform i in player.itemList_transform)
        {
            if (i.GetComponent<ItemBase>().itemName == item.GetComponent<ItemBase>().itemName)
            {
                playerhavethisitem = true;
                playerselfitem = i.gameObject;
            }
        }
        if (playerhavethisitem)
        {
            playerselfitem.GetComponent<ItemBase>().number += item.GetComponent<ItemBase>().number;
            if (item.activeSelf)
            {
                Destroy(item);
            }
        }
        else
        {
            if (item.activeSelf)
            {
                item.transform.SetParent(player.itemList_transform);
            }
            else
            {
                GameObject newFruit = Instantiate(item, player.itemList_transform);
            }

        }

    }
    public void GetItemToTool(GameObject item, int index, bool alsoTool, int oldIndex)
    {
        bool toolUIsNull = true;
        GameObject playerselftool = null;
        switch (index)

        {
            case 0:
                if (player.tool1 != null)
                {
                    toolUIsNull = false;
                    playerselftool = player.tool1;
                }

                break;
            case 1:
                if (player.tool2 != null)
                {
                    toolUIsNull = false;
                    playerselftool = player.tool2;
                }
                break;
            case 2:
                if (player.tool3 != null)
                {
                    toolUIsNull = false;
                    playerselftool = player.tool3;
                }
                break;
            case 3:
                if (player.tool4 != null)
                {
                    toolUIsNull = false;
                    playerselftool = player.tool4;
                }
                break;
            case 4:
                if (player.tool5 != null)
                {
                    toolUIsNull = false;
                    playerselftool = player.tool5;
                }
                break;
        }
        if (toolUIsNull) {
            if (alsoTool)
            {
                switch (index)

                {
                    case 0:
                        player.tool1 = item;
                        break;
                    case 1:
                        player.tool2 = item;
                        break;
                    case 2:
                        player.tool3 = item;
                        break;
                    case 3:
                        player.tool4 = item;
                        break;
                    case 4:
                        player.tool5 = item;
                        break;
                }
                switch (oldIndex)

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
            }
            else
            {
                item.transform.SetParent(player.tool_transform);
                switch (index)

                {
                    case 0:
                        player.tool1 = item;
                        break;
                    case 1:
                        player.tool2 = item;
                        break;
                    case 2:
                        player.tool3 = item;
                        break;
                    case 3:
                        player.tool4 = item;
                        break;
                    case 4:
                        player.tool5 = item;
                        break;
                }
            }
        }
        else
        {
            if (playerselftool.GetComponent<ItemBase>().itemName == item.GetComponent<ItemBase>().itemName) { //判断拖拽的两个物品是否名称一样
                playerselftool.GetComponent<ItemBase>().number += item.GetComponent<ItemBase>().number;
            }
            else
            {
                if (alsoTool)
                {
                    GameObject mobject = null;
                    switch (index)

                    {
                        case 0:
                            mobject = player.tool1;
                            break;
                        case 1:
                            mobject = player.tool2;
                            break; ;
                        case 2:
                            mobject = player.tool3;
                            break;
                        case 3:
                            mobject = player.tool4;
                            break;
                        case 4:
                            mobject = player.tool5;
                            break;
                    }//获取原本快捷栏物体
                    switch (index)

                    {
                        case 0:
                            player.tool1 = item;
                            break;
                        case 1:
                            player.tool2 = item;
                            break;
                        case 2:
                            player.tool3 = item;
                            break;
                        case 3:
                            player.tool4 = item;
                            break;
                        case 4:
                            player.tool5 = item;
                            break;
                    }//设置新物品到快捷栏
                    switch (oldIndex)

                    {
                        case 0:
                            player.tool1 = mobject;
                            break;
                        case 1:
                            player.tool2 = mobject;
                            break;
                        case 2:
                            player.tool3 = mobject;
                            break;
                        case 3:
                            player.tool4 = mobject;
                            break;
                        case 4:
                            player.tool5 = mobject;
                            break;
                    }//设置替换物品到被拖拽快捷栏
                }
                else
                {
                    GameObject mobject = null;
                    item.transform.SetParent(player.tool_transform);
                    switch (index)

                    {
                        case 0:
                            mobject = player.tool1;
                            break;
                        case 1:
                            mobject = player.tool2;
                            break; ;
                        case 2:
                            mobject = player.tool3;
                            break;
                        case 3:
                            mobject = player.tool4;
                            break;
                        case 4:
                            mobject = player.tool5;
                            break;
                    }//获取原本快捷栏物体
                    mobject.transform.SetParent(player.itemList_transform);
                    switch (index)

                    {
                        case 0:
                            player.tool1 = item;
                            break;
                        case 1:
                            player.tool2 = item;
                            break;
                        case 2:
                            player.tool3 = item;
                            break;
                        case 3:
                            player.tool4 = item;
                            break;
                        case 4:
                            player.tool5 = item;
                            break;
                    }//设置新物品到快捷栏
                    GetItemToPack(mobject);
                }
            }

        }
    }
}
    /*public void ShowSelectUI(int index)//显示选中的工具栏UI
    {
        foreach (GameObject s in selectUIList) //遍历选中UI列表，全部隐藏
        {
            s.SetActive(false);
        }
        selectUIList[index].SetActive(true);//激活选中的UI
    }
}*/
