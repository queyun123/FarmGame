using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoreHouse : MonoBehaviour
{
    public GameObject storeUI;//…ÃµÍUI

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            storeUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            storeUI.SetActive(false);
        }
    }
}
