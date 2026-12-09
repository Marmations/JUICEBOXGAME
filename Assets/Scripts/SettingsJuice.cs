using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class SettingsJuice : MonoBehaviour, ISelectHandler, IPointerEnterHandler, IPointerExitHandler
{
    Image img => GetComponent<Image>();
    AudioSource slurp => GetComponent<AudioSource>();
    public bool hovered;

    public float realFill;
    float leftoverSlurp = 0;

    public UnityEvent<float> valChanged;

    public void OnPointerEnter(PointerEventData eventData) { hovered = true; }
    public void OnPointerExit(PointerEventData eventData) { hovered = false; }
    public void OnSelect(BaseEventData eventData) { }

    void Update()
    {
        if (hovered)
        {
            realFill += (Input.mouseScrollDelta.y * 9) * Time.unscaledDeltaTime;
            realFill = Mathf.Clamp(realFill, 0f, 1f);
            if (Input.mouseScrollDelta.y != 0) valChanged.Invoke(realFill);

            if (Mathf.Abs(Input.mouseScrollDelta.y) >= .1f && !slurp.isPlaying) slurp.Play();
            if (Mathf.Abs(Input.mouseScrollDelta.y) >= .1f) leftoverSlurp = 0;
            if ((img.fillAmount == 0 || img.fillAmount == 1) || leftoverSlurp > .2f) slurp.Stop();

            leftoverSlurp += Time.unscaledDeltaTime;
        }
        else
        {
            if (slurp.isPlaying) { slurp.Stop(); }
        }

        img.fillAmount = Mathf.Lerp(img.fillAmount, realFill, Time.unscaledDeltaTime * 4);   //lerping for a fucking game jam I'M SO GOING TO MISS THIS DEADLINE
    }
}
