using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class RunManager : MonoBehaviour
{
    public static RunManager instance { get; private set; }

    public GameState state;

    public GameObject FrootHolder;
    public FrootPool pool;
    public Transform stage;
    public CanvasGroup countdown;
    public CanvasGroup gameover;

    public Sprite[] countdownNumber;
    public Sprite[] countdownHooch;

    [TextArea] public string[] deaths;

    public GunBlast blast;

    public int level;
    //{
        //return Mathf.RoundToInt(Mathf.Floor(score / 100)); //stage for every 100 score
    //}

    public float squarshTime;
    public float squarshMaxTime;
    public float squarshRatio() { return squarshTime / squarshMaxTime; }

    int r_score;
    public int score
    {
        get { return r_score; }

        set
        {
            var goal = Mathf.Clamp(value, 0, 99999999);

            if (r_score != goal)
            {
                var daDiff = value - r_score;

                r_score = goal;
                scoreUpdated?.Invoke(daDiff);
            }
        }
    }

    float r_favor;
    public float favor
    {
        get { return r_favor; }

        set
        {
            var goal = Mathf.Clamp(value, 0, 100);   //none of that negative shit

            if (r_favor != goal)
            {
                r_favor = goal;
                //favorUpdated?.Invoke();
            }
        }
    }
    public List<int> quota = new List<int>();    //very original
    float favorPressure;

    int r_shopQuota;
    public int shopQuota
    {
        get { return r_shopQuota; }

        set
        {
            var goal = Mathf.Clamp(value, 0, shopQuotaMax); 

            if (r_shopQuota != goal)
            {
                var daDiff = value - r_shopQuota;

                r_shopQuota = goal;
                if (daDiff > 0) shopQuotaUpdated?.Invoke(daDiff);
            }
        }
    }
    public int shopQuotaMax;

    public List<ItemData> passives = new List<ItemData>();
    public ItemData active;
    public float activeCooldown;
    public List<string> passivesNAMES()
    {
        List<string> real = new List<string>();
        foreach(ItemData pas in passives) { real.Add(pas.ID); }
        return real;
    }

    public AudioSource source => GetComponent<AudioSource>();
    public AudioClip[] squarshSFX;
    public AudioClip preSquarshSFX;

    public UnityEvent quotaComplete;
    public UnityEvent<int> scoreUpdated;
    public UnityEvent<int> shopQuotaUpdated;

    public float pegSpeed;
    public float stemSpeed;

    public Ratshot ratFriend;

    public List<FrootHolder> holders = new List<FrootHolder>();

    void GenerateQuota()
    {
        quota.Clear();

        for(int s = 0; s < pool.flavors.Length; s++)
        {
            if (s <= level) { for (int i = 0; i < Random.Range(0, 4); i++) { quota.Add(s); } } 
        }
        if (quota.Count == 0) { quota.Add(0); }
    }

    public bool VerifyQuota(List<int> result)
    {
        bool veriFlag = true;

        for (int i = 0; i < pool.flavors.Length; i++) //for every fruit in the god damn game
        {
            List<int> quotaThis = quota.FindAll(q => q == i);
            List<int> resultThis = result.FindAll(r => r == i);

            int diff = resultThis.Count - quotaThis.Count;
            if (diff < 0) { veriFlag = false; }     
        }

        return veriFlag;
    }

    int GetBonus(List<int> result)
    {
        if (quota.Count >= result.Count) return 0;
        return result.Count - quota.Count;
    }

    List<Froot> GetBonusFroots(List<Froot> result)
    {
        List<Froot> winners = new List<Froot>();

        for (int i = 0; i < pool.flavors.Length; i++) //for every fruit in the god damn game
        {
            List<int> quotaThis = quota.FindAll(q => q == i);
            List<Froot> resultThis = result.FindAll(
            delegate (Froot fr)
                {
                    return fr.data.ID == i;
                }
            );

            for (int c = 0; c < quotaThis.Count; c++)
            {
                if (quotaThis[c] == resultThis[c].data.ID) { resultThis.RemoveAt(c); } 
            }

            foreach(Froot winner in resultThis) winners.Add(winner);
        }

        //Debug.Log(verdict);
        return winners;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        //DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        StartGame();
    }

    void StartGame()
    {
        Time.timeScale = 1;

        state = GameState.INTRO;
        StartCoroutine(spawnHolders());
        SpawnPegs();

        squarshTime = 20;
        squarshMaxTime = squarshTime;
        favor = 100;
        shopQuota = 0;
        shopQuotaMax = 10;

        pegSpeed = 1;
        stemSpeed = 1;

        StartCoroutine(Intro());
    }

    public void NewRound()
    {
        Time.timeScale = 1;
        level++;

        state = GameState.INTRO;

        squarshTime = 20;
        squarshMaxTime = squarshTime;
        favor = 100;
        shopQuota = 0;
        shopQuotaMax = shopQuotaMax + 2;

        if (active) activeCooldown = active.cooldown;

        StartCoroutine(Intro());
    }

    void Update()
    {
        //Vector2 playa = CameraManager.instance.cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y));
        //RaycastHit2D hit = Physics2D.Raycast(playa, -Vector2.up, .1f);
        if (state == GameState.PLAYING)
        {
            if (active)
            {
                if (Input.GetMouseButtonDown(1) && activeCooldown >= active.cooldown)
                {
                    UseActive();
                }
            }
        }
    }

    void FixedUpdate()
    {
        if (state == GameState.PLAYING)
        {
            squarshTime -= Time.deltaTime * 1;
            if (active)
            {
                activeCooldown += Time.deltaTime * 1;
                activeCooldown = Mathf.Clamp(activeCooldown, 0, active.cooldown);
            }

            favorPressure += Time.deltaTime * .004f;

            if (quota.Count <= 0)
            {
                squarshTime = 0;
            }

            if (squarshTime <= 0)
            {
                StartCoroutine(SQUARSH());
            }

            if (favor <= 0)
            {
                state = GameState.INTRO;
                StartCoroutine(Mortis());
            }
            else
            {
                favor -= (GameManager.instance.difficulty().favorDrain * favorPressure) * Time.deltaTime; 
            }
        }
    }

    private IEnumerator Intro()
    {
        RectTransform num = countdown.transform.GetChild(0).GetComponent<RectTransform>();
        RectTransform hooch = countdown.transform.GetChild(1).GetComponent<RectTransform>();
        RectTransform panel = countdown.GetComponent<RectTransform>();

        num.gameObject.SetActive(false);
        hooch.gameObject.SetActive(false);

        float fadeIn = 0;
        float beat = .7f;
        while (fadeIn < 1f) 
        {
            fadeIn += Time.unscaledDeltaTime;
            countdown.alpha = fadeIn;

            yield return null;
        }
        countdown.alpha = 1;

        yield return new WaitForSecondsRealtime(beat);

        MusicManager.PlayMusic("StageTheme");
        //num.gameObject.SetActive(true);
        //hooch.gameObject.SetActive(true);
        Vector3 hoochSpot = hooch.anchoredPosition;

        beat = .35f;
        for (int i = 0; i < 4; i++)
        {
            num.anchoredPosition = new Vector3(0, -15, 0);
            hooch.anchoredPosition = (hoochSpot + new Vector3(0, -15, 0));
            panel.localScale *= 1.05f;

            num.GetComponent<Image>().sprite = countdownNumber[i];
            hooch.GetComponent<Image>().sprite = ((i == 3) ? countdownHooch[1] : countdownHooch[0]);

            fadeIn = 0;
            while (fadeIn < beat)
            {
                fadeIn += Time.unscaledDeltaTime;
                float flow = PlayerHUD.instance.outCurve.Evaluate(Mathf.Clamp01(fadeIn / beat));

                num.anchoredPosition = Vector3.Lerp(num.anchoredPosition, Vector3.zero, flow);
                hooch.anchoredPosition = Vector3.Lerp(hooch.anchoredPosition, hoochSpot, flow);
                //panel.localScale = Vector3.Lerp(panel.localScale, Vector3.one, flow);

                yield return null;
            }
        }

        state = GameState.PLAYING;
        favorPressure = 1;

        GenerateQuota();
        PlayerHUD.instance.PopulateQuotaList(); //display our quota!

        fadeIn = 0;
        beat = .2f;
        while (fadeIn < beat)
        {
            fadeIn += Time.unscaledDeltaTime;
            countdown.alpha = Mathf.Lerp(1, 0, fadeIn / beat);

            yield return null;
        }
        GameManager.instance.ToggleGroup(countdown, false);
    }

    private IEnumerator SQUARSH()
    {
        Time.timeScale = 0;

        foreach (Froot thingy in TheBox.instance.batch)
        {
            source.PlayOneShot(preSquarshSFX);
            source.pitch += .1f;

            thingy.PreSquarshMe();
            yield return new WaitForSecondsRealtime(.069f);
        }

        List<int> batchInt = TheBox.instance.batchInt();
        if (VerifyQuota(batchInt))
        {
            favor += (quota.Count * 4) + (GetBonus(batchInt) * 2);
            score += (quota.Count * 2) + GetBonus(batchInt) * 6;

            shopQuota += GetBonus(batchInt);
            if (GetBonus(batchInt) > 0)
            {
                
            }
        }
        else
        {
            favor -= (quota.Count * 2);
            score -= (quota.Count * 3);
        }

        quotaComplete.Invoke();
        foreach (Froot thingy in TheBox.instance.batch)
        {
            thingy.SquarshMe();
        }

        source.pitch = 1;
        if (TheBox.instance.batch.Count > 0) source.PlayOneShot(squarshSFX[Random.Range(0, squarshSFX.Length)]);
        TheBox.instance.batch.Clear();
        Time.timeScale = 1;

        if (shopQuota == shopQuotaMax)
        {
            state = GameState.SHOPPING;
            ShopManager.instance.BeginShop();
            yield break;
        }

        GenerateQuota();
        PlayerHUD.instance.PopulateQuotaList();

        squarshTime = (quota.Count * 6) * GameManager.instance.difficulty().quotaTimeMult;
        squarshMaxTime = squarshTime;
    }

    private IEnumerator spawnHolders()
    {
        int bruh = 0;
        while (bruh < 10)
        {
            GameObject newHolder = Instantiate(FrootHolder);
            newHolder.transform.position = new Vector3(10, 2.5f, 0);
            holders.Add(newHolder.GetComponent<FrootHolder>());
            bruh++;

            yield return new WaitForSeconds(1f);
        }
        yield break;
    }

    IEnumerator Mortis()
    {
        Time.timeScale = 0;

        CanvasGroup text = gameover.transform.GetChild(0).GetComponent<CanvasGroup>();
        gameover.transform.GetChild(0).GetChild(1).GetChild(0).GetComponent<TMP_Text>().text = deaths[Random.Range(0, deaths.Length)];
        gameover.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().text = $"SCORE: {score}";
        GameManager.instance.ToggleGroup(gameover, true);
        MusicManager.PlayMusic("GameOver", false);

        yield return new WaitForSecondsRealtime(3f);

        float el = 0;
        while (el < 1)
        {
            el += Time.unscaledDeltaTime;
            text.alpha = (el);
            yield return null;
        }

        yield return new WaitUntil(() => (Input.GetMouseButton(0)));

        GameManager.instance.SceneSwitch("MainMenu");
    }

    void UseActive()
    {
        switch (active.ID) 
        {
            case "CRUSH":
                squarshTime = 0;
                break;
            case "DUPLICATE":
                blast.ApplyThing(active.ID);
                break;
            case "CRANK":
                blast.ApplyThing(active.ID);
                break;
            case "PAY2WIN":
                if (quota.Count <= 1) { return; }
                favor -= 6.7f;
                quota.RemoveAt(Random.Range(0, quota.Count));
                PlayerHUD.instance.PopulateQuotaList();
                break;
            case "HARVEST":
                foreach(FrootHolder RELEASE in holders)
                {
                    RELEASE.RerollFroot();
                }
                break;
            default:
                break;
        }
        activeCooldown = 0;
    }

    public void ProcessPassive(ItemData passive)
    {
        if (passives.Contains(passive) && !passive.stackable) return;
        if (!passives.Contains(passive)) passives.Add(passive);

        switch (passive.ID)
        {
            case "FASTPEGS":
                pegSpeed += .2f;
                break;
            case "FASTFRUIT":
                stemSpeed += .2f;
                break;
            case "RATSHOT":
                ratFriend.gameObject.SetActive(true);
                break;
            default:
                break;
        }
    }

    private void SpawnPegs()    //we're just gonna consider y-level 1 to be the "top" of the stage
    {
        float gapBetweenPegz = 1.735f;
        float gapBetweenLayers = 1f;

        for (int l = 0; l < 7; l++) // layers...
        {
            for (int r = 0; r < 10; r++) // ...and rows!
            {
                GameObject peg = pool.getPeg(stage);
                float shift = ((l % 2) == 0) ? 0 : gapBetweenPegz / 2;
                peg.transform.position = new Vector3(-7.4f + (gapBetweenPegz * r + shift), 1 - (l * gapBetweenLayers), 0);
                peg.GetComponent<Peg>().RandomToggle();
            }
        }
    }

    public enum GameState
    {
        INTRO,
        PLAYING,
        SHOPPING,
        DONE
    }
}
