using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grow : MonoBehaviour
{
    public static Grow singletonGrow;
    public Tree tree;

    private void Awake()
    {
        singletonGrow = this;
        InvokeRepeating("Check", 0.1f, 1f);
    }

    public int water = 50;
    public int sun = 50;
    public int temputer = 50;
    public int hp = 100;
    private int controllerNeed;
    public float level;
    public float grow;
    int time = 100;

    private void Check()
    {

        if (water >= 40 && water <= 60 && sun >= 40 && sun <= 60 && temputer >= 40 && temputer <= 60)
        {
            level++;

            if(hp >= 100)
            {
                hp++;
            }
        }
        else hp--;

        if(level >= 30)
        {
        }

        if (level >= 60)
        {
        }

        if (level >= 90)
        {
        }

        if (level >= 120)
        {
        }

        if (level >= 180)
        {
        }
    }

    public void SunEffect()
    {
       if(Window.singletonWindow.isActive == false)
       {
            sun--;
       }
       else
       {
            sun++;
       }

        print(sun);
    }

}
