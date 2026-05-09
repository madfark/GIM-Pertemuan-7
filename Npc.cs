using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Npc : MonoBehaviour
{
    public Transform target;
    public float speed = 3f;
    public float stopDistance = 1.5f;
    public float rotateOffset = 90f;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("Target belum di-assign!");
        }
    }

    void Update()
    {
        if (target == null) return;

        // Hitung arah ke player
        Vector2 direction = target.position - transform.position;
        float distance = direction.magnitude;

        // 🔄 Rotasi menghadap player
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + rotateOffset);

        // 🏃 Gerak ke player (kalau belum dekat)
        if (distance > stopDistance)
        {
            Vector2 move = direction.normalized;
            transform.Translate(move * speed * Time.deltaTime, Space.World);
        }
    }
}