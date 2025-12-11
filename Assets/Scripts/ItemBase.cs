using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemBase : MonoBehaviour
{
    public string itemName;
    public Sprite icon;
    public int number;
    public mold itemMold;
    public Player player;
    public enum mold
    {
        seed,
        fruit,
        tools
    }
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
    }
    public virtual void UseItem()
    {

    }
}
