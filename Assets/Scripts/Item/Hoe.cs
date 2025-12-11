using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hoe : ItemBase
{
    public GameObject farm_land;
    public LayerMask land;


    public override void UseItem()
    {
        Player playerScript = player.GetComponent<Player>();
        if (playerScript == null) return;
        float x = Mathf.Round(player.transform.position.x / 0.16f) * 0.16f;
        float y = Mathf.Round(player.transform.position.y / 0.16f) * 0.16f;

        switch (playerScript.playerangle)
        {
            case Player.angle.side:
                
                if (player.transform.localScale.x > 0)
                {
                    x += 0.16f; 
                }
                else if (player.transform.localScale.x < 0)
                {
                    x -= 0.16f; 
                }
                break;

            case Player.angle.front:
                
                y -= 0.16f; 
                break;

            case Player.angle.back:
                
                y += 0.16f; 
                break;
        }

        Vector2 landPosition = new Vector2(x, y);
        Collider2D existingLand = Physics2D.OverlapCircle(landPosition, 0.08f, land);

        if (existingLand == null) // 只有没有土地时才创建
        {
            player.GetComponent<Animator>().SetTrigger("farm");
            Instantiate(farm_land, landPosition, Quaternion.Euler(0, 0, 0));
            Debug.Log("创建田地");
        }
        else
        {
            
            Debug.Log("这里已经有土地了！");
        }
    }
}
