using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cheat : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S)) AddCash(13);
        if (Input.GetKeyDown(KeyCode.D)) AddDiamonds(13);
    }

    private void AddCash(int amount)
    {
        Game.Progress.coins.Add(amount);
    }
    private void AddDiamonds(int amount)
    {
        Game.Progress.diamonds.Add(amount);
    }
}
