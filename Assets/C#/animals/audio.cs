using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class audio : MonoBehaviour
{
    public AudioSource chewingSound;
    public AudioSource deathSound;
    public AudioSource happySound;
    public AudioSource moveSound;
    public AudioSource PoopSound;
    public AudioSource KickSound;
    animal track;
    private void Awake()
    {
        track = GetComponent<animal>();
        track.EatEvent += Eat;
        track.PoopEvent += Poop;
        track.KickEvent += Kcik;
    }
    private void Update()
    {
        if (track.distance > 0.5f)

            if (moveSound != null && !moveSound.isPlaying) moveSound.Play();
        
        else

            if (moveSound != null && moveSound.isPlaying) moveSound.Stop();

    }
    void Eat() { chewingSound.Play(); }
    void Poop() { PoopSound.Play(); }
    void Kcik() { KickSound.Play(); }
}
