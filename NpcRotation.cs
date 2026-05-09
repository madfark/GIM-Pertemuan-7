using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcRotation : MonoBehaviour
{

    public Transform target;

    public float speed;

    

    void Update()
    {
        Vector2 arah = target.position - transform.position;
        float angel = Mathf.Atan2(arah.y, arah.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angel + 90);

        //vector untuk arah gerak
        Vector2 direction = new Vector2(0,-1);
        //translate untuk gerakannya
        transform.Translate(direction * speed * Time.deltaTime);

    }
}
