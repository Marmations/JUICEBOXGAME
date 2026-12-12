using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItem : MonoBehaviour
{
    public TMP_Text name, desc, cooldown;
    public Image icon;

    public ItemData data;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void Init(ItemData newData)
    {
        data = newData;

        name.text = data.displayName;
        desc.text = data.desc;
        icon.sprite = data.icon;
        cooldown.gameObject.SetActive(data.cooldown != 0);
        cooldown.text = $"Active Item. \n\n ({data.cooldown.ToString("0.0")}s)"; 
    }
}
