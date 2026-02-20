using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class flyer : animal
{

    //public float wonderCooldown = 2;
    private bool wonder = false;
    private float baseSpeed;
    //private bool isSlowed = false;
    void Start()
    {
        base.Start();
        baseSpeed = speed;
        GetComponent<Rigidbody>().useGravity = false;
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
        if ((timesincelastEat <= (dayLength * 24) / 8) && !isSlowed)//&&speed==baseSpeed
        {
            speed /= 3;
            isSlowed = true;
            print($"{name} eat {timesEatenToday} times today, so can  fly");
            PickNewTarget();//flight
            GetComponent<Rigidbody>().useGravity = true;
        }
        else if ((timesincelastEat > (dayLength * 24) / 8) && isSlowed)
        {
            speed = baseSpeed;
            isSlowed = false;
            
                GetComponent<Rigidbody>().useGravity = false;
                print($"{name} can fly again");

        }
    }
    void PickNewTarget()
    {
        if (!avile) return;
        GameObject nearestFood = null;
        if (timesEatenToday < 5 && timesincelastEat <= dayLength / 5)//найближча їжа .tag==foodtag)
        {
            nearestFood = FindNearestFood();
        }

        if (nearestFood != null)
        {
            destanation = nearestFood.transform.position;
            print($"{name} found food at {destanation}");
        }
        else
        {
            destanation = new Vector3(
                transform.position.x + Random.Range(-seekRadius, seekRadius),
                transform.position.y,
                transform.position.z + Random.Range(-seekRadius, seekRadius)
        );
            if (!isSlowed)
            {
                destanation.y = transform.position.y + Random.Range(0, seekRadius);
            }
            print($"{name} picked {destanation}");
        }
    }
    // Проста функція пошуку найближчої їжі

}
