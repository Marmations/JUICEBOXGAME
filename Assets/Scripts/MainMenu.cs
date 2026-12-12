using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
public class MainMenu : MonoBehaviour
{
    public Gradient menuColors; //gaaaay
    float rainbow = 0;
    float floaty = 0;

    public RawImage bubbleBorder, bubbleBG1, bubbleBG2;

    public RectTransform splashTextTrans, titleTrans, optionsTrans, creditsContent, juicehead;
    public TMP_Text splashText;
    public string[] randomBullshitGo;

    public CanvasGroup mainGroup, runGroup, creditsGroup, introGroup;

    float creditsProg;
    bool rollCredits;   //fuck yeah, no coroutine

    public Sprite[] juiceheadSprites;

    void Start()
    {
        Time.timeScale = 1;

        GameManager.instance.ToggleGroup(mainGroup, GameManager.instance.warningShown);
        GameManager.instance.ToggleGroup(runGroup, false);
        GameManager.instance.ToggleGroup(creditsGroup, false);
        GameManager.instance.ToggleGroup(introGroup, !GameManager.instance.warningShown);

        splashText.text = randomBullshitGo[Random.Range(0, randomBullshitGo.Length)];

        if (!GameManager.instance.warningShown) { StartCoroutine(IntroWarning()); }
        MusicManager.PlayMusic("Title");
    }

    void FixedUpdate()
    {
        rainbow += Time.deltaTime;
        floaty += Time.unscaledDeltaTime;
        if (rainbow > 15) rainbow = 0;
        Color obey = menuColors.Evaluate(rainbow / 15f);
        bubbleBorder.color = obey;
        bubbleBG1.color = obey;
        //bubbleBG2.color = obey;

        Vector3 splashPos = new Vector3(0, (Mathf.Sin(floaty * 6) * 2) - 52, 0);
        splashTextTrans.anchoredPosition = splashPos;

        titleTrans.anchoredPosition += new Vector2(0, Mathf.Sin(floaty) / 6);
        optionsTrans.anchoredPosition += new Vector2(0, Mathf.Sin(floaty) / 7);

        if (rollCredits)
        {
            creditsProg += Time.deltaTime * (Input.GetMouseButton(0) ? 135 : 50);  //magic
            creditsContent.anchoredPosition = new Vector3(0, -479 + creditsProg, 0);
        }

        juicehead.anchoredPosition = Vector3.Lerp(juicehead.anchoredPosition, new Vector3(-240, 14 + (Mathf.Sin(floaty) * 20), 0), Time.deltaTime * 5);

        if (GameManager.instance.chosenDifficulty == 2)
        {
            int which = (Mathf.RoundToInt(Time.unscaledTime * 16) % 2) + 2;
            juicehead.GetComponent<Image>().sprite = juiceheadSprites[which];
        }
    }           
    
    public void LiveJuiceheadReaction(int what)
    {
        juicehead.GetComponent<Image>().sprite = juiceheadSprites[what];
        juicehead.anchoredPosition += new Vector2(16, 0);
    }

    public void Play() 
    {
        GameManager.instance.ToggleGroup(mainGroup, false);
        GameManager.instance.ToggleGroup(runGroup, true);

        juicehead.anchoredPosition += new Vector2(0, 400);
    }
    public void StartRun()
    {
        GameManager.instance.SceneSwitch("Game");
    }
    public void ToggleSettings(bool on) { GameManager.instance.ToggleSettings(on); }
    public void Exit() 
    {
        StartCoroutine(SongAndDance());
    }
    public void Credits() 
    {
        creditsContent.anchoredPosition = new Vector3(0, -479, 0);
        GameManager.instance.ToggleGroup(mainGroup, false);
        GameManager.instance.ToggleGroup(creditsGroup, true);

        creditsProg = 0;
        rollCredits = true;
    }

    public void BackToMainMenu()
    {
        GameManager.instance.ToggleGroup(mainGroup, true);
        GameManager.instance.ToggleGroup(runGroup, false);
        GameManager.instance.ToggleGroup(creditsGroup, false);

        rollCredits = false;
    }

    IEnumerator SongAndDance()
    {
        float wait = 0;
        GameManager.instance.transition.Play("Goodbye");
        while (wait < 1f) 
        {
            wait += Time.deltaTime;
            MusicManager.Instance.SetMuffle(Mathf.RoundToInt(Mathf.Lerp(22000, 0, wait)));

            yield return null;
        }
        Application.Quit();
    }

    IEnumerator IntroWarning()
    {
        bool skipped = false;
        GameManager.instance.warningShown = true;

        float elap = 0;
        float durayray = .7f;
        while (elap < durayray && !skipped)
        {
            elap += Time.deltaTime;
            introGroup.transform.GetChild(0).GetComponent<CanvasGroup>().alpha = Mathf.Lerp(0, 1, elap / durayray);

            if (Input.GetMouseButton(0))
            {
                skipped = true;
            }
            yield return null;
        }

        yield return new WaitUntil(() => (Input.GetMouseButton(0) || skipped));

        elap = 0;
        durayray = .3f;
        while (elap < durayray)
        {
            elap += Time.deltaTime;
            introGroup.alpha = Mathf.Lerp(1, 0, elap / durayray);
            yield return null;
        }

        GameManager.instance.ToggleGroup(introGroup, false);

        mainGroup.interactable = true;
        mainGroup.blocksRaycasts = true;
        elap = 0;
        durayray = .3f;
        while (elap < durayray)
        {
            elap += Time.deltaTime;
            mainGroup.alpha = Mathf.Lerp(0, 1, elap / durayray);
            yield return null;
        }
        mainGroup.alpha = 1;
    }
}
