using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class stat : MonoBehaviour
{
    public animal track;
    public Image HungerBar;
    public GameObject RedX;
    public TextMeshProUGUI namePlate;
    public Button kick;
    public Image trackIcon;

    private void Start()
    {
        namePlate.text = track.name;
        kick.onClick.AddListener(GetKicked);
        trackIcon.sprite = track.icon;
    }
    public void GetKicked()
    {
        track.GetKicked();
        kick.gameObject.SetActive(false);
    }
    void Update()
    {
        if (track == null) return;
        namePlate.text = track.name;
        if (HungerBar) HungerBar.fillAmount = (float)track.timesEatenToday / 5.0f;
        if (track.timesEatenToday <= 0) RedX.SetActive(true); else RedX.SetActive(false);
    }
}
