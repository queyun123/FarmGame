using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeedBase : ItemBase
{
    public GameObject plant;

    public override void UseItem()//种植种子
    {
        //1、我们需要获取种植的位置
        Vector2 pos = player.transform.position;
        Debug.Log($"尝试在位置 {pos} 种植种子");

        //2、我们需要判断当前位置是否可以种植
        Collider2D land = Physics2D.OverlapCircle(pos, 0.1f, LayerMask.GetMask("land"));

        if (land != null)//如果它存在
        {
            Debug.Log($"检测到土地: {land.name}");

            if (land.GetComponent<farm_land>())//如果它是一个耕地
            {
                Debug.Log($"找到耕地组件");

                if (land.transform.childCount == 0) //如果land里没有耕种植物
                {
                    //3、如果可以种植，我们需要在目标位置创建一个植物
                    GameObject p = Instantiate(plant, land.transform);
                    p.transform.localPosition = new Vector3(0, 0, 0);
                    Debug.Log("种植成功！");

                    //4、只有成功种植后才减少数量
                    number--;
                    if (number <= 0)
                    {
                        switch (player.selectTool)
                        {
                            case 1:
                                player.tool1 = null;
                                break;
                            case 2:
                                player.tool2 = null;
                                break;
                            case 3:
                                player.tool3 = null;
                                break;
                            case 4:
                                player.tool4 = null;
                                break;
                            case 5:
                                player.tool5 = null;
                                break;
                        }
                        Destroy(gameObject);
                    }
                    player.toolUI.Refresh();
                    return; // 成功种植，直接返回
                }
                else
                {
                    Debug.Log("土地已经有植物了");
                }
            }
            else
            {
                Debug.Log("土地没有 farm_land 组件");
            }
        }
        else
        {
            Debug.Log($"没有检测到土地，半径 0.1f");
            // 可以尝试更大的检测范围
            land = Physics2D.OverlapCircle(pos, 0.2f, LayerMask.GetMask("land"));
            if (land == null)
            {
                Debug.Log($"扩大检测范围到 0.2f 也没有检测到土地");
            }
        }

        // 如果没有成功种植，不消耗种子
        Debug.Log("种植失败，种子未被消耗");
    }
}