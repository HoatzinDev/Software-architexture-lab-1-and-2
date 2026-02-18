using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
    public GameObject cleaner;
    public float throwForce;
    public GameObject[] food;
    private float dayLength;
    public void SwitchCamera(Camera newCam) 
    {
        print($"switch to{newCam}");

        transform.position = newCam.transform.position;
        transform.rotation = newCam.transform.rotation;
    }
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
        GameObject.Find("StreeSpawnPoint").transform.SetParent(null);//global
        dayLength = 1 / GameObject.Find("Directional Light").GetComponent<ConstantForce>().torque.x;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            //GameObject tmp = Instantiate(cleaner, transform.position, transform.rotation);
            //tmp.GetComponent<Rigidbody>().AddForce(transform.forward * throwforce);
            //Destroy(tmp, 3.0f);
            ThrowItem(cleaner, 3.0f);
        }
        if (Input.GetMouseButtonDown(1))
        {
            //for(int i = 0; i < food.Length; i++) 
            //{
            //GameObject tmp = Instantiate(food[i], transform.position, transform.rotation);
            //tmp.GetComponent<Rigidbody>().AddForce(transform.forward * throwforce);//мишу
            //Destroy(tmp, 50f);

            //}
            StartCoroutine(ThrowFoodQueue());
        }
    }

    IEnumerator ThrowFoodQueue()
    {
        for (int i = 0; i < food.Length; i++)
        {
            ThrowItem(food[i], dayLength*5);//food expire
            yield return new WaitForSeconds(0.2f); 
        }
    }

    void ThrowItem(GameObject itemPrefab, float destroyTime)
    {
        if (itemPrefab == null || mainCamera == null) return;
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hit, 100f)) targetPoint = hit.point;
        else  targetPoint = ray.GetPoint(50f);

        Vector3 throwDirection = (targetPoint - transform.position).normalized;
        GameObject tmp = Instantiate(itemPrefab, transform.position + transform.forward * 0.5f + Vector3.up * 0.5f, transform.rotation);
        Rigidbody rb = tmp.GetComponent<Rigidbody>();
        rb.AddForce(throwDirection * throwForce, ForceMode.Impulse);
        Destroy(tmp, destroyTime);
    }
}
