using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private void Start()
    {
        Player pemain = new Player();
        pemain.hp = 100;

        Enemy musuh = new Enemy();
        musuh.hp = 60;

        Player pemain2 = new Player();
        pemain.name = "jojon";
        pemain.hp = 2000;
    }
}
