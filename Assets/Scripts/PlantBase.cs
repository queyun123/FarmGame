using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantBase : MonoBehaviour
{
    public GameObject fruit;
    public int stage;
    public Sprite stage2;
    public Sprite stage3;
    public Sprite stage4;
    public int FruitNumber;
    public Player player;
    public float timer=1;
    public float timekey=0;


    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
    }
    void Update()
    {
        timekey += Time.deltaTime;
        if (timekey >= timer)
        {
           timekey = 0;
                ChangeStage();
            
        }
    }
    public void GetFruit()
    {
        bool playerhavethisfruit = false;
        GameObject playerselffruit = null;
        foreach (Transform item in player.itemList_transform)
        {
            if (item.GetComponent<ItemBase>().itemName == fruit.GetComponent<ItemBase>().itemName)
            {
                playerhavethisfruit = true;
                playerselffruit = item.gameObject;
            }
        }
        if (playerhavethisfruit)
        {
            playerselffruit.GetComponent<ItemBase>().number += FruitNumber;
        }
        else
        {
            GameObject newFruit = Instantiate(fruit, player.itemList_transform);
            newFruit.GetComponent<ItemBase>().number = FruitNumber;
        }
        GameObject.Destroy(gameObject);
    }
    public void ChangeStage()//ÇÐ»»Éú³¤×´Ì¬
    {
        switch (stage)
        {
            case 1:
                stage = 2;
                GetComponent<SpriteRenderer>().sprite = stage2;
                break;
            case 2:
                stage = 3;
                GetComponent<SpriteRenderer>().sprite = stage3;
                break;
            case 3:
                stage = 4;
                GetComponent<SpriteRenderer>().sprite = stage4;
                break;
            case 4:
                break;
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && stage == 4)
        {
            player.Get_UI.SetActive(true);
            player.Get_UI.transform.position = transform.position + new Vector3(0, -0.2f, 0);
            player.Get_UI.GetComponent<GetUI>().plant = gameObject;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && stage == 4)
        {
            player.Get_UI.SetActive(false);
        }
    }
}
