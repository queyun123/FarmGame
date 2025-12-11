using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 
using TMPro;
using Unity.VisualScripting;

public class ToolUI : MonoBehaviour
{
    public Player player;
    public Transform pack;
    public Transform Container;

    private void Start()
    {
        Refresh();
    }
    // 0个引用
    public void Refresh()
    {
        if (player.tool1 != null)
        {
            SetToolUI(0,player.tool1);
        }
        else
        {
            ClearToolUI(0);
        }
        if (player.tool2 != null)
        {
            SetToolUI(1, player.tool2);
        }
        else
        {
            ClearToolUI(1);
        }
        if (player.tool3 != null)
        {
            SetToolUI(2, player.tool3);
        }
        else
        {
            ClearToolUI(2);
        }
        if (player.tool4 != null)
        {
            SetToolUI(3, player.tool4);
        }
        else
        {
            ClearToolUI(3);
        }
        if (player.tool5 != null)
        {
            SetToolUI(4, player.tool5);
        }
        else
        {
            ClearToolUI(4);
        }
        
    }

    // 1个引用
    public void SetToolUI(int index, GameObject tool)
    {
        ItemBase t = tool.GetComponent<ItemBase>();
        Transform tUI = Container.GetChild(index);
        tUI.GetChild(0).gameObject.SetActive(true);
        tUI.GetChild(1).gameObject.SetActive(true);
        tUI.GetChild(2).gameObject.SetActive(true);
        tUI.GetChild(0).GetComponent<Image>().sprite = t.icon;
        tUI.GetChild(1).GetComponent<TextMeshProUGUI>().text = t.itemName;
        tUI.GetChild(2).GetComponent<TextMeshProUGUI>().text = t.number.ToString();
        tUI.GetComponent<ItemUI>().item = tool;
    }

    // 1个引用
    public void ClearToolUI(int index)
    {
        Transform tUI = Container.GetChild(index);
        tUI.GetChild(0).gameObject.SetActive(false);
        tUI.GetChild(1).gameObject.SetActive(false);
        tUI.GetChild(2).gameObject.SetActive(false);
    }
}


