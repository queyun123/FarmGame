using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Store : MonoBehaviour
{
    public Player player;
    public TextMeshProUGUI player_money_text;//玩家金币的文本
    public GameObject wheatseed;
    public GameObject eggplantseed;

    void Update()
    {
        player_money_text.text = player.Money.ToString();
    }

    public void Click_close_store()//点击关闭商店
    {
        gameObject.SetActive(false);
    }
    public void Click_buy_wheat_seed (){
        buy(20, wheatseed);
    }
    public void Click_buy_Eggplant_seed()
    {
        buy(30, eggplantseed);
    }
    public void buy(int price,GameObject related_goods)
    {
        if (price <= player.Money)
        {
            player.Money -= price;
            
        bool playerhavethisseed = false;
        GameObject playerselfseed = null;
        foreach (Transform item in player.itemList_transform)
        {
            if (item.GetComponent<ItemBase>().itemName == related_goods.GetComponent<ItemBase>().itemName)
            {
                    playerhavethisseed = true;
                    playerselfseed = item.gameObject;
            }
        }
        if (playerhavethisseed)
        {
                playerselfseed.GetComponent<ItemBase>().number += 5;
        }
        else
        {
            GameObject newFruit = Instantiate(related_goods, player.itemList_transform);
            newFruit.GetComponent<ItemBase>().number = 5;
        }
        
    
}
    }
}
