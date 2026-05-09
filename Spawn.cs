using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{

    [Header("Object Spawn Setting")]
    public GameObject enemy;

    [Header("Spawn Setting")]
    public float spawndelay = 2f;
    // jarak waktu sebelum pemanggilan pertama
    public float spawninterval = 3f;
    public Transform player;

    private void Start()
    {
        //1. function, 2.delay, 3. interval pemanggilan
        InvokeRepeating(nameof(Spawner), spawndelay, spawninterval );
    }

        void Spawner()
    {
        //Object player
        
        Vector2 spawnPosisi = new Vector2(player.position.x+10, player.position.y+10);
        Instantiate(enemy, spawnPosisi, Quaternion.identity);

        //1. object 2. posisi 3.rotasi 
    }

}
