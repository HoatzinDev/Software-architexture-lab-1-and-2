using UnityEngine;

public class Window : MonoBehaviour
{
    public static Window singletonWindow;

    public Animator animR;
    public Animator animL;
    public bool isActive = false;
    public AudioSource open;
    public AudioSource close;
    public GameObject wind;

    private void Awake()
    {
        InvokeRepeating("Check", 0.1f, 10f);
        singletonWindow = this;
    }

    private void Check()
    {
        Grow.singletonGrow.SunEffect();
    }

    private void OnMouseDown()
    {
        isActive =! isActive;

        if (isActive)
        {
            animR.SetTrigger("Open Window R");
            animL.SetTrigger("Open Window L");
            open.Play();
        }
        else
        {
            animR.SetTrigger("Close Window R");
            animL.SetTrigger("Close Window L");
            close.Play();
            wind.GetComponent<WindZone>().windForce=0;
        }
    }
}
