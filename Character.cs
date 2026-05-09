using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    public int hp;
    string nama;

    public void TerkenaSerangan(int dmg)
    {
        hp -= dmg;
        Debug.Log("Terkena Serangan : " + dmg);
        Debug.Log("Sisa darah : " + hp);
    }

    public bool IsDead()
    {
        return hp <= 0;
    } 

}
