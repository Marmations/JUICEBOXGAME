using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public Gradient menuColors; //gaaaay
    float rainbow = 0;
    float floaty = 0;

    public RawImage bubbleBorder, bubbleBG1, bubbleBG2;

    public RectTransform splashTextTrans, titleTrans, optionsTrans, creditsContent;
    public TMP_Text splashText;
    public string[] randomBullshitGo;

    public CanvasGroup mainGroup, runGroup, creditsGroup;

    float creditsProg;
    bool rollCredits;   //fuck yeah, no coroutine

    void Start()
    {
        GameManager.instance.ToggleGroup(mainGroup, true);
        GameManager.instance.ToggleGroup(runGroup, false);
        GameManager.instance.ToggleGroup(creditsGroup, false);

        splashText.text = randomBullshitGo[Random.Range(0, randomBullshitGo.Length)];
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
            creditsProg += Time.deltaTime * (Input.GetMouseButton(0) ? 8 : 4);
            creditsContent.anchoredPosition = new Vector3(0, 0, 0);
        }
    }                           

    public void Play() 
    {
        GameManager.instance.ToggleGroup(mainGroup, false);
        GameManager.instance.ToggleGroup(runGroup, true);

        //slide juice down!
    }
    public void ToggleSettings(bool on) { GameManager.instance.ToggleSettings(on); }
    public void Exit() 
    {
        float wait = 0;
        GameManager.instance.transition.SetBool("Loading", true);
        while (wait < 1f) { wait += Time.deltaTime; }
        Application.Quit();
    }
    public void Credits() 
    {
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
}
