using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindZone : MonoBehaviour
{
    public static WindZone singletonWindZone;

    public float windForce;
    public float windArea;
    public bool isActive = false;

    private void Awake()
    {
        singletonWindZone = this;
        transform.localScale = Vector3.one * windArea;
    }

    private void OnTriggerStay(Collider other)
    {
        var hitOBJ = other.gameObject;
        if (hitOBJ.tag == "WindIsTrue" && isActive)
        {
            var rb = hitOBJ.GetComponent<Rigidbody>();
            if (rb != null)
            {
                var dir = transform.up;
                rb.AddForce(dir * windForce);
            }
        }
    }
}
