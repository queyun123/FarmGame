using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetUI : MonoBehaviour
{
    public GameObject plant;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            get_plant();
        }
    }

    public void click_this()
    {
        get_plant();
    }

    public void get_plant()
    {
        plant.GetComponent<PlantBase>().GetFruit();
        gameObject.SetActive(false);
    }
}
