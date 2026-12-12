using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    public static PlayerHUD instance { get; private set; }

    public TMP_Text squarshCountdown, scoreText, scoreChange, shopQuotaText, shopQuotaMaxText, shopQuotaChange;
    public Image squarshBar, favorBar, shopBar, activeBar, activeIcon;
    public GameObject quotaFroot;
    public Transform quotaFrootList;
    RectTransform scoreChangeTransform, shopQuotaChangeTransform;
    public Color favorColor, squarshColor, squarshConfirmColor, shopColor;
    public Button pauseButton;

    float lerpScore = 0;

    public AnimationCurve outCurve;
    public AnimationCurve inCurve;

    public CanvasGroup pauseMenu;
    
    private void Start()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        //DontDestroyOnLoad(gameObject);

        scoreChangeTransform = scoreChange.GetComponent<RectTransform>();
        shopQuotaChangeTransform = shopQuotaChange.GetComponent<RectTransform>();

        for (int i = 0; i < RunManager.instance.pool.flavors.Length; i++)
        {
            GameObject newFroot = Instantiate(quotaFroot, quotaFrootList);
            newFroot.GetComponent<Image>().sprite = RunManager.instance.pool.flavors[i].headSprite;
            newFroot.SetActive(false);
        }

        RunManager.instance.scoreUpdated.AddListener((brah) => 
        {
            squarshBar.color = Color.white;

            if (brah > 0) { scoreChange.color = Color.green; scoreChange.text = "+" + brah.ToString(); }
            else { scoreChange.color = Color.red; scoreChange.text = brah.ToString(); }

            scoreChangeTransform.anchoredPosition = new Vector3(3.7f, -5.5f, 0);
            scoreChange.GetComponent<CanvasGroup>().alpha = 1;
            StartCoroutine(FadeText(true, scoreChange.GetComponent<CanvasGroup>(), 1f));
        });

        RunManager.instance.quotaComplete.AddListener(() =>
        {
            favorBar.color = Color.white;
        });

        RunManager.instance.shopQuotaUpdated.AddListener((brah) =>
        {
            shopBar.color = Color.white;

            shopQuotaText.text = RunManager.instance.shopQuota.ToString();
            shopQuotaMaxText.text = RunManager.instance.shopQuotaMax.ToString();
            shopQuotaChange.text = "+" + brah.ToString();

            shopQuotaChangeTransform.anchoredPosition = new Vector3(-25, -38, 0);
            shopQuotaChange.GetComponent<CanvasGroup>().alpha = 1;
            StartCoroutine(FadeText(true, shopQuotaChange.GetComponent<CanvasGroup>(), 1f));
        });
    }

    void Update()
    {
        squarshCountdown.text = RunManager.instance.squarshTime.ToString("0.0");
        squarshBar.fillAmount = RunManager.instance.squarshRatio();

        float lerpSpeed = 5;

        favorBar.fillAmount = Mathf.Lerp(favorBar.fillAmount, RunManager.instance.favor / 100, Time.deltaTime * lerpSpeed);
        lerpScore = Mathf.Lerp(lerpScore, RunManager.instance.score, Time.deltaTime * lerpSpeed);
        scoreText.text = Mathf.RoundToInt(lerpScore).ToString();

        shopBar.fillAmount = Mathf.Lerp(shopBar.fillAmount, RunManager.instance.shopQuota / RunManager.instance.shopQuotaMax, Time.deltaTime * lerpSpeed);

        if (RunManager.instance?.state == RunManager.GameState.PLAYING)
        {
            favorBar.color = Color.Lerp(favorBar.color, favorColor, Time.deltaTime * lerpSpeed);
            squarshBar.color = Color.Lerp(squarshBar.color, RunManager.instance.VerifyQuota(TheBox.instance.batchInt()) ? squarshConfirmColor : squarshColor, Time.deltaTime * lerpSpeed);
            scoreChangeTransform.anchoredPosition = Vector3.Lerp(scoreChangeTransform.anchoredPosition, new Vector3(230, -5.5f, 0), Time.deltaTime * lerpSpeed);
            shopQuotaChangeTransform.anchoredPosition = Vector3.Lerp(shopQuotaChangeTransform.anchoredPosition, new Vector3(-25, -5, 0), Time.deltaTime * lerpSpeed);
        }

        pauseButton.interactable = (RunManager.instance?.state == RunManager.GameState.PLAYING);

        activeIcon.gameObject.SetActive(RunManager.instance.active);
        if (RunManager.instance.active)
        {
            activeBar.fillAmount = (RunManager.instance.activeCooldown / RunManager.instance.active.cooldown); //okay well that's stupid
            activeIcon.sprite = RunManager.instance.active.icon;
        }
        else
        {
            activeBar.fillAmount = 0;
            activeIcon.sprite = null;
        }
    }

    public void PopulateQuotaList()
    {
        List<int> quota = RunManager.instance.quota;

        for (int i = 0; i < RunManager.instance.pool.flavors.Length; i++)
        {
            List<int> friends = quota.FindAll(q => q == i);  //find all the items in this here quota list that equal i... idk this is the first time I've used this fuckin method lmao
            List<int> ourFriends = TheBox.instance.batchInt().FindAll(q => q == i);

            int howManyLeft = Mathf.Clamp(friends.Count - ourFriends.Count, 0, 69);

            quotaFrootList.GetChild(i).gameObject.SetActive(quota.Contains(i));
            quotaFrootList.GetChild(i).GetChild(1).GetComponent<TMP_Text>().text = $"x{howManyLeft}";
        }
    }

    IEnumerator FadeText(bool away, CanvasGroup victim, float delay = 0)
    {
        yield return new WaitForSeconds(delay);

        float el = 0;

        while (el < 1)
        {
            el += Time.deltaTime;
            victim.alpha = Mathf.Lerp(1, 0, el);
            yield return null; //i got no clue what this shit does but I think its like a delay of sorts???? for like every frame????? game dev theory
        }

        yield break;
    }

    public void Pause(bool on)
    {
        AudioSource PauseTheme = pauseMenu.GetComponent<AudioSource>();

        if (Time.timeScale == 0 && on) { return; } //don't even try pausing smartass
        GameManager.instance.ToggleGroup(pauseMenu, on);
        if (on)
        {
            MusicManager.PauseMusic();
            PauseTheme.Play();
            Time.timeScale = 0;
        }
        else
        {
            MusicManager.UnpauseMusic();
            PauseTheme.Stop();
            Time.timeScale = 1;
        }
    }
    public void OpenSettings(bool on) { GameManager.instance.ToggleSettings(on); }
    public void GoBackPleeeeeease() { GameManager.instance.SceneSwitch("MainMenu"); }
}
