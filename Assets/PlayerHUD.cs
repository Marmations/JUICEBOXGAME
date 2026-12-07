using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    public static PlayerHUD instance { get; private set; }

    public TMP_Text squarshCountdown;
    public Image squarshBar, favorBar;
    public GameObject quotaFroot;
    public Transform quotaFrootList;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        //DontDestroyOnLoad(gameObject);

        for (int i = 0; i < GameManager.instance.pool.flavors.Length; i++)
        {
            GameObject newFroot = Instantiate(quotaFroot, quotaFrootList);
            newFroot.GetComponent<Image>().sprite = GameManager.instance.pool.flavors[i].headSprite;
        }
    }

    void Update()
    {
        squarshCountdown.text = GameManager.instance.squarshTime.ToString("0.0");
        squarshBar.fillAmount = GameManager.instance.squarshRatio();

        favorBar.fillAmount = Mathf.Lerp(favorBar.fillAmount, GameManager.instance.favor / 100, Time.deltaTime * 3);
    }

    public void PopulateQuotaList(List<int> quota)
    {
        for (int i = 0; i < GameManager.instance.pool.flavors.Length; i++)
        {
            List<int> friends = quota.FindAll(q => q == i);  //find all the items in this here quota list that equal i... idk this is the first time I've used this fuckin method lmao

            quotaFrootList.GetChild(i).gameObject.SetActive(quota.Contains(i));
            quotaFrootList.GetChild(i).GetChild(0).GetComponent<TMP_Text>().text = $"x{friends.Count}";
            quotaFrootList.GetChild(i).GetChild(0).GetComponent<TMP_Text>().color = (friends.Count == 0) ? Color.green : Color.white;
        }
    }
}
