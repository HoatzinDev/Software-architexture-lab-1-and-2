using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PetShop : MonoBehaviour
{
    public Transform player;
    //public GameObject container;
    //public List<animal> availablePets;
    public GameObject offerPrefab;
    public Transform offerContainer;
    public hungerstat hudManager;
    public GameObject CloseButton;
    public GameObject OpenButton;
    //private void Start()
    //{
    //    int i = 0;
    //    foreach (animal item in availablePets) 
    //    {
    //        CreateSlot(availablePets[i], i);
    //        i++;
    //    }
    //}
    //void CreateSlot(animal item, int index)
    //{
    //    //GameObject newObj = Instantiate(offerPrefab, offerContainer);
    //    //newObj.transform.localScale = Vector3.one;
    //    //newObj.transform.localPosition = Vector3.zero;
    //    //newObj.transform.SetParent(offerContainer);

    //    //ShopItem script = newObj.GetComponent<ShopItem>();

    //    //script.buyButton.onClick.AddListener => this.Purchase(item));
    //    //Button btn = newObj.GetComponent<Button>();
    //    //TextMeshProUGUI txt = newObj.GetComponentInChildren<TextMeshProUGUI>();
    //    ////item.buyButton.onClick.AddListener => this.Purchase(item);
    //    //if (txt) txt.text = item.name;
    //    //btn.onClick.AddListener(() => this.Purchase(item));
    //    GameObject newSlot = Instantiate(offerPrefab, offerContainer);

    //    // Знаходимо компоненти в префабі слота
    //    TMP_InputField nameInput = newSlot.GetComponentInChildren<TMP_InputField>();
    //    Button buyButton = newSlot.GetComponentInChildren<Button>();
    //    TextMeshProUGUI buttonText = buyButton.GetComponentInChildren<TextMeshProUGUI>();

    //    // Налаштовуємо початкові значення
    //    if (nameInput) nameInput.text = itemData.defaultName;
    //    if (buttonText) buttonText.text = "Buy " + itemData.petPrefab.name; // Наприклад "Buy Dog"

    //    // --- ВАЖЛИВО: Додаємо слухач на кнопку ---
    //    // Ми використовуємо лямбда-вираз `() =>`, щоб передати параметри у функцію Purchase.
    //    // Ми передаємо: 1) Префаб тварини, 2) Текст, який зараз введений в InputField цього слота
    //    buyButton.onClick.AddListener(() => this.Purchase(itemData.petPrefab, nameInput.text));
    //}
    private void Update()

    {
        if (Vector3.Distance(player.position, transform.position) < 3.0f&& !offerContainer.gameObject.activeSelf) 
        {
            OpenButton.SetActive(true);
            CloseButton.SetActive(false);
        }

        else if(Vector3.Distance(player.position, transform.position) > 4.0f)
        {
            CloseShop();
            OpenButton.SetActive(false);
        }
    }
    public void OpenShop() { offerContainer.gameObject.SetActive(true); OpenButton.SetActive(false); CloseButton.SetActive(true); }
    public void CloseShop() { offerContainer.gameObject.SetActive(false); OpenButton.SetActive(true); CloseButton.SetActive(false); }
    public void Purchase(ShopItem item) 
    {
        GameObject tmp = Instantiate(item.pet.gameObject, new Vector3(2.8f,0f,-3.5f), transform.rotation);
        tmp.transform.name = item.name;
        print($"Bought {item.name}");
        if (hudManager != null) hudManager.RefreshHUD();
        else FindObjectOfType<hungerstat>().RefreshHUD();
    }
    //[System.Serializable]
    //public class ShopItem 
    //{
    //    public string name;
    //    public Sprite icon;
    //    public Button buyButton;
    //    public animal pet;
    //}
}
