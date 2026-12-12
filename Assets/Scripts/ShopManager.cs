using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public static ShopManager instance { get; private set; }

    CanvasGroup group => GetComponent<CanvasGroup>();
    public RectTransform realShop;

    AudioSource source => GetComponent<AudioSource>();
    public AudioClip bell;
    public AudioClip chaching;

    public ShopItem[] items;
    public List<ItemData> itemPool = new List<ItemData>();

    [TextArea] public string[] hoochQuotesEnter;
    [TextArea] public string[] hoochQuotesExit;
    public Image hooch;
    public Sprite[] hoochSprites;
    public TMP_Text hoochSpeech;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public void BeginShop()
    {
        MusicManager.StopMusic();
        GetComponent<Image>().enabled = true;
        source.PlayOneShot(bell);
        GameManager.instance.ToggleGroup(group, true);

        StartCoroutine(SlideOnIn());
        RerollShop();
    }

    void RerollShop()
    {
        List<ItemData> currentPool = itemPool;

        foreach (ShopItem pos in items)
        {
            if (currentPool.Count == 0) { GameManager.instance.ToggleGroup(pos.GetComponent<CanvasGroup>(), false); }
            else
            {
                GameManager.instance.ToggleGroup(pos.GetComponent<CanvasGroup>(), true);
                int luckyWinner = Random.Range(0, currentPool.Count);
                pos.Init(currentPool[luckyWinner]);
                if (!currentPool[luckyWinner].stackable) currentPool.RemoveAt(luckyWinner);
                pos.GetComponent<Button>().interactable = true;
            }
        }
    }

    void Start()
    {
        GameManager.instance.ToggleGroup(group, false);

        foreach (ShopItem pos in items)
        {
            pos.GetComponent<Button>().onClick.AddListener(() =>
            {
                 if (pos.data.cooldown != 0) { RunManager.instance.active = pos.data; }
                 else { RunManager.instance.ProcessPassive(pos.data); }

                source.PlayOneShot(chaching);
                StartCoroutine(SlideOnOut());
            });
        }
    }

    IEnumerator SlideOnIn()
    {
        hooch.sprite = hoochSprites[0];
        hoochSpeech.text = "";

        yield return new WaitForSecondsRealtime(1f);

        float el = 0;
        float duration = 1f;

        Vector3 start = new Vector3(0, -454, 0);

        while (el < duration)
        {
            el += Time.unscaledDeltaTime;
            float t = PlayerHUD.instance.inCurve.Evaluate(el / duration);
            realShop.anchoredPosition = Vector3.Lerp(start, Vector3.zero, t);
            yield return null;
        }

        MusicManager.PlayMusic("Shop");
        hoochSpeech.text = hoochQuotesEnter[Random.Range(0, hoochQuotesEnter.Length)];

        el = 0;
        duration = .8f;
        while (el < duration)
        {
            el += Time.unscaledDeltaTime;
            float t = PlayerHUD.instance.outCurve.Evaluate(el / duration);
            realShop.localScale = Vector3.Lerp(new Vector3(1.05f, 1.05f, 1.05f), Vector3.one, t);
            yield return null;
        }

        foreach (Froot thingy in TheBox.instance.batch)
        {
            thingy.SquarshMe(false, true);
        }
    }

    IEnumerator SlideOnOut()
    {
        GetComponent<Image>().enabled = false;
        hooch.sprite = hoochSprites[1];
        hoochSpeech.text = hoochQuotesExit[Random.Range(0, hoochQuotesExit.Length)];

        hooch.sprite = hoochSprites[1];
        MusicManager.StopMusic();
        foreach (ShopItem pos in items)
        {
            pos.GetComponent<Button>().interactable = false;
        }

        float el = 0;
        float duration = .8f;
        while (el < duration)
        {
            el += Time.unscaledDeltaTime;
            float t = PlayerHUD.instance.outCurve.Evaluate(el / duration);
            realShop.localScale = Vector3.Lerp(new Vector3(1.05f, 1.05f, 1.05f), Vector3.one, t);
            hooch.GetComponent<RectTransform>().anchoredPosition = Vector3.Lerp(new Vector3(-236, -133, 0), new Vector3(-236, -143, 0), t);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(1.2f);

        el = 0;
        duration = 1f;

        Vector3 goal = new Vector3(0, -454, 0);

        while (el < duration)
        {
            el += Time.unscaledDeltaTime;
            float t = PlayerHUD.instance.inCurve.Evaluate(el / duration);
            realShop.anchoredPosition = Vector3.Lerp(Vector3.zero, goal, t);
            yield return null;
        }

        GameManager.instance.ToggleGroup(group, false);
        RunManager.instance.NewRound();
    }
}
