using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotBreak : MonoBehaviour
{
    public GameObject pot;
    public AudioSource breakSound;

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "WindIsTrue")
        {
            breakSound.Play();
            pot.GetComponent<Grow>().hp=0;
        }
    }
}
