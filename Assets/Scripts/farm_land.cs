using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class farm_land : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(NoTrigger());
    }

    // Unity 消息 | 0 个引用
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("land"))
        {
            Destroy(gameObject);
        }
    }

    // 1 个引用
    public IEnumerator NoTrigger()//取消触发器
    {
        yield return new WaitForSeconds(0.3f);
        GetComponent<BoxCollider2D>().isTrigger = false;
        gameObject.tag = "land";
        GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
    }
}
