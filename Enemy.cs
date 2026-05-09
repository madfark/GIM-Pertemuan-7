
using UnityEngine;

public class Enemy : Character
{

    public void Attack(Player player)
    {
        int damage = Random.Range(15, 24);
        Debug.Log("Player Menyerang :" + damage);
        player.TerkenaSerangan(damage);
    }

}
