using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

public class animal : MonoBehaviour
{
    public string name;
    public bool avile=true;
    [Header("food")]
    public string foodTag;
    public int timesEatenToday;
    public float timesincelastEat;
    public float seekRadius;
    public Poop poopprefab;
    [Header("movement")]
    public bool CanFly = false;
    public float speed;
    public float wonderCooldown=2;
    private Vector3 destanation;
    private bool wonder = false;
    private float baseSpeed;
    private bool isSlowed = false;
    //happy
    [Header("audio")]
    public AudioSource chewingSound;
    public AudioSource deathSound;
    public AudioSource happySound;
    public AudioSource moveSound;
    public AudioSource PoopSound;
    private Animator animator;
    private float dayLength;
    float timer;
    public Sprite icon;
    private void Start()
    {
        dayLength = 1/GameObject.Find("Directional Light").GetComponent<ConstantForce>().torque.x;
        animator = GetComponent<Animator>();
        baseSpeed = speed;
        PickNewTarget();
        Invoke(nameof(ResetTime), dayLength);
        timesincelastEat= dayLength * 24 / 2;
        if (CanFly)
        {
            GetComponent<Rigidbody>().useGravity = false;
        }
        }
    public void die() 
    {
        avile = false;
        speed = 0;
        transform.rotation = new Quaternion(-90,transform.rotation.y,transform.rotation.z,0);
        deathSound.Play();
        print($"{name} starved to death");
        this.enabled = false;
    }
    private void OnCollisionEnter(Collision other)
    { if (other.transform.tag == foodTag) Eat(other.gameObject); }
    public void Eat(GameObject food) 
    {
        timesEatenToday++;
        timesincelastEat = 0;
        Destroy(food);
        animator.SetTrigger("eat");
        chewingSound.Play();
        Invoke(nameof(ResetTime), dayLength);
        print($"{name} eat {food.tag}");
        Invoke(nameof(Poop), dayLength/2f);
    }
    private void ResetTime() {timesEatenToday--;}
    private void Update()
    {
        if (!avile) return;
        if (timesEatenToday <= 0 && timesincelastEat > dayLength) { die();return; }
        if ((timesincelastEat <= (dayLength * 24) / 8) && !isSlowed)//&&speed==baseSpeed
        {
            speed /= 3;
            isSlowed = true;
            print($"{name} eat {timesEatenToday} times today, so can no longer run nor fly");
            PickNewTarget();//flight
            GetComponent<Rigidbody>().useGravity = true;
        }
        else if ((timesincelastEat > (dayLength * 24) / 8) && isSlowed)
        {
            speed = baseSpeed;
            isSlowed = false;
            if (CanFly) 
            {
                GetComponent<Rigidbody>().useGravity = false;
                print($"{name} can fly again");

            }
            else print($"{name} can run again");
        }

        timer += Time.deltaTime;

        float distance = Vector3.Distance(transform.position, destanation);
            if (timer > ((distance*1.2f)/speed))//якщо довго не може дійти до цілі
        {
                PickNewTarget();
                timer = 0;
            }

        transform.position = Vector3.MoveTowards(transform.position, destanation, speed * Time.deltaTime);
        if (distance > 0.1f)
        {
            Vector3 lookPos = destanation - transform.position;
            lookPos.y = 0; // horizontal only
            if (lookPos != Vector3.zero) transform.rotation = Quaternion.LookRotation(lookPos);
        }

        if (distance > 0.5f)
        {
            if (moveSound != null && !moveSound.isPlaying) moveSound.Play();
        }
        else
        {
            if (moveSound != null && moveSound.isPlaying) moveSound.Stop();
        }
        if (distance <2)
        {
            Invoke(nameof(PickNewTarget),wonderCooldown);
            timer = 0;
        }
    }


    public void GetKicked() 
    {
        //перемістити на вулицю вимкнути кнопку
        transform.position = GameObject.Find("StreeSpawnPoint").transform.position;
        PickNewTarget();
    }

    void PickNewTarget()
    {
        if (!avile) return;
        GameObject nearestFood = null;
        if (timesEatenToday < 5&& timesincelastEat<=dayLength/5)//найближча їжа .tag==foodtag)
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
            if (CanFly && !isSlowed)
            {
                destanation.y = transform.position.y + Random.Range(0, seekRadius);
            }
            print($"{name} picked {destanation}");
        }
    }
    // Проста функція пошуку найближчої їжі
    GameObject FindNearestFood()
    {
        GameObject[] foods = GameObject.FindGameObjectsWithTag(foodTag);
        GameObject closest = null;
        float minDistance = Mathf.Infinity;
        Vector3 position = transform.position;

        foreach (GameObject food in foods)
        {
            float diff = (food.transform.position - position).sqrMagnitude;
            if (diff < minDistance)
            {
                closest = food;
                minDistance = diff;
            }
        }
        print($"{name} goes for food {closest}");
        return closest;
    }
    void Poop() 
    {
        GameObject tmp = Instantiate(poopprefab.gameObject, transform.position, transform.rotation);
        PoopSound.Play();
    }
}
