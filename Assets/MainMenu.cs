using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public Gradient menuColors; //gaaaay
    float rainbow = 0;
    float floaty = 0;

    public RawImage bubbleBorder, bubbleBG1, bubbleBG2;

    public RectTransform splashTextTrans, titleTrans, optionsTrans;
    public TMP_Text splashText;
    public string[] randomBullshitGo;

    void Start()
    {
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
    }

    public void Play() { }
    public void ToggleSettings(bool on) { GameManager.instance.ToggleSettings(on); }
    public void Exit() { Application.Quit(); }
    public void Credits() { }
}
