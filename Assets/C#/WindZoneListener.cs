using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindZoneListener : MonoBehaviour
{
    private void OnEnable()
    {
        //GameManager.OnWindZoneEnter += HandleWindZoneEnter;
    }

    private void OnDisable()
    {
        //GameManager.OnWindZoneEnter -= HandleWindZoneEnter;
    }

    private void HandleWindZoneEnter(GameObject obj)
    {
        Debug.Log($"{obj.name} entered the wind zone!");
    }
}
