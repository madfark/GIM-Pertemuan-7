using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState { Patrol, Chase }

    [Header("Referensi")]
    public Transform player;

    [Header("Speed")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;

    [Header("Detection")]
    public float chaseRange = 5f;
    //public float patrolTime = 5f;
    public float patrolchange = 4f;

    private Rigidbody2D rb;
    //private Vector2 direction;
    //private float patroli;
    //private EnemyState currentinput;
    private Vector2 move;
    private float patroltime;
    private EnemyState currentstate;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //currentinput = EnemyState.Patrol;
        currentstate = EnemyState.Patrol;
        Chooserandom();
    }

    private void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        //switch (currentinput)
        //{
            //case EnemyState.Patrol:
               // Patrol(jarak);
                //break;

            //case EnemyState.Chase:
                //Chase(jarak);
                //break;
        //}

        switch (currentstate)
        {
            case EnemyState.Patrol:
                Patrol(distance);
                break;

            case EnemyState.Chase:
                Chase(distance);
                break;
        }

        RotatetoMovement();
    }

    private void FixedUpdate()
    {

        //float speed = currentinput == EnemyState.Patrol ? patrolSpeed : chaseSpeed;
        float speed = currentstate == EnemyState.Patrol ? patrolSpeed : chaseSpeed;

        //rb.velocity = direction * speed;
        rb.velocity = move * speed;
    }

    void Chooserandom()
    {
        float x = Random.Range(-1f, 1f);
        float y = Random.Range(-1f, 1f);

        //direction = new Vector2(x,y).normalized;
        move = new Vector2(x, y).normalized;
    }

    //void Patrol(float distance)
    void Patrol(float jarak)
    {
        //patroli += Time.deltaTime;
        patroltime += Time.deltaTime;
        //if (patroli >= patrolTime)
        if (patroltime >= patrolchange)
        {
            Chooserandom();
            //patroli = 0f;
            patroltime = 0;
        }

        //if (distance <= chaseRange)
        if (jarak <= chaseRange)
        {
            //currentinput = EnemyState.Chase;
            currentstate = EnemyState.Chase;
        }
    }

    //void Chase(float distance)
    void Chase(float jarak)
    {
        //direction = (player.position - transform.position).normalized;
        move = (player.position - transform.position).normalized;

        //if (distance > chaseRange)
        if (jarak >= chaseRange)
        {
            //currentinput = EnemyState.Patrol;
            currentstate = EnemyState.Patrol;
            Chooserandom();
        }
    }

    void RotatetoMovement()
    {
        //if (direction != Vector2.zero)
        if (move != Vector2.zero)
        {
            //float target = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            float angel = Mathf.Atan2(move.y, move.x) * Mathf.Rad2Deg;

            //target += 90f;
            angel += 90f;
            //Quaternion targetRotate = Quaternion.Euler(0, 0, target);
            transform.rotation = Quaternion.RotateTowards
            (
            //transform.rotation = Quaternion.RotateTowards
            //( transform.rotation, targetRotate, 250f);
                transform.rotation, 
                Quaternion.Euler(0, 0, angel),
                250f * Time.deltaTime
            );
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //if (currentinput == EnemyState.Patrol)
        if (currentstate == EnemyState.Patrol)
        {
            Chooserandom();
        }
    }
}
