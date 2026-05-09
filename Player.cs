
using UnityEngine;

public class Player : Character
{
   public void Attack(Enemy enemy)
    {
        int damage = Random.Range(15, 24);
        Debug.Log("Player Menyerang :" + damage);
        enemy.TerkenaSerangan(damage);
    }

}
