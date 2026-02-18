using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class hungerstat : MonoBehaviour
{
    public List<animal> activeAnimals = new List<animal>();
    public Transform slotsContainer;
    public GameObject hudSlotPrefab;

    // Щоб BuildScreenUI міг підписатися на події
    public System.Action<int> OnSlotClickedEvent;

    private List<stat> spawnedSlots = new List<stat>();

    void Start() 
    {
        RefreshHUD();
    }
    public void RefreshHUD()//PlayerController player
    {
        activeAnimals.Clear();
        animal[] allGameObjects = GameObject.FindObjectsOfType<animal>();


        foreach (animal unit in allGameObjects)
        {
           activeAnimals.Add(unit);
        }
        foreach (Transform child in slotsContainer) Destroy(child.gameObject);
        spawnedSlots.Clear();

        for (int i = 0; i < activeAnimals.Count; i++)
        {
            CreateSlot(i);
        }
        // 1. Очищення
    }

    void CreateSlot(int index)
    {
        GameObject newObj = Instantiate(hudSlotPrefab, slotsContainer);
        newObj.transform.localScale = Vector3.one;
        newObj.transform.localPosition = Vector3.zero;

        stat script = newObj.GetComponent<stat>();
        script.track = activeAnimals[index];
        spawnedSlots.Add(script);
    }
}
