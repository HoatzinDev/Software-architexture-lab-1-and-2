using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager singletonGameManager;

    float minTime = 30f;
    float maxTime = 60f;
    float time;


    void Awake()
    {
        singletonGameManager = this;
        time = Random.Range(minTime, maxTime);
        StartCoroutine(WindTimer());
    }

    private IEnumerator WindTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(time);
            Wind();
        }
    }
    void Wind()
    {
        time = Random.Range(minTime / 3, maxTime / 3);
        WindZone.singletonWindZone.isActive = true;
        
    }

}