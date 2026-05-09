using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcScale : MonoBehaviour
{
    public Transform taget;
    public int hp = 100;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            hp -= 25;
            if (hp<30)
            {
                transform.localScale = new Vector3(5, 5, 1);
            }
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            hp += 25;
            if (hp > 30)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
        }



    }
}
