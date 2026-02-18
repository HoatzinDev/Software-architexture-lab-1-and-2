using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Poop : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Broom") { Destroy(transform.gameObject);
            Destroy(collision.gameObject); }
    }
}
